using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace ChristmasParty;

public enum LightPattern
{
	Steady,
	Chase,
	ColourWave,
	Twinkle,
	SlowGlow,
	Flash,
	Combination
}

/// <summary>
/// Animates the Christmas lights. Every bulb's UVs sit on one of five colour squares in the emission texture
/// (red, yellow, blue, green, orange), so each square is a group of bulbs. Each <see cref="LightSet"/> (the string lights,
/// the gates, ...) gives its pieces' bulbs a copy of their material with a small texture made here, and redraws the squares
/// in it as its pattern runs, with its own settings. Every placed piece of a set runs the same pattern in step.
/// </summary>
internal static class XmasLights
{
	private static readonly Dictionary<string, LightSet> s_sets = new Dictionary<string, LightSet>();

	/// <summary>The light set called <paramref name="name"/>, made with the given settings the first time it is asked for.</summary>
	public static LightSet Set(string name, ConfigEntry<LightPattern> pattern, ConfigEntry<float> speed, ConfigEntry<float> brightness)
	{
		if (!s_sets.TryGetValue(name, out LightSet set))
		{
			s_sets[name] = set = new LightSet(name, pattern, speed, brightness);
		}
		return set;
	}

	internal static LightSet Find(string name) => name != null && s_sets.TryGetValue(name, out LightSet set) ? set : null;

	/// <summary>Called every frame from the plugin.</summary>
	public static void Tick()
	{
		foreach (LightSet set in s_sets.Values)
		{
			set.Tick();
		}
	}
}

internal class LightSet
{
	// The five bulb colours, as in StringLights_Emission.png
	private static readonly Color[] Palette =
	{
		new Color32(255, 0, 0, 255),
		new Color32(255, 225, 89, 255),
		new Color32(0, 132, 255, 255),
		new Color32(138, 255, 0, 255),
		new Color32(255, 96, 0, 255),
	};
	private static int Groups => Palette.Length;

	// The texture is 64x64 (the 1024x1024 layout / 16) with point filtering, so each bulb only ever samples its own square.
	// Each square's texels: x from-to (exclusive), all on rows 4-10
	private const int Size = 64;
	private static readonly int[,] SquareX = { { 23, 30 }, { 31, 38 }, { 38, 45 }, { 45, 53 }, { 53, 60 } };
	private const int SquareY0 = 4, SquareY1 = 11;

	// How bright an "off" bulb still is, so it keeps a hint of its colour
	private const float OffLevel = 0.06f;
	// The texture is redrawn at most this often
	private const float Interval = 1f / 30f;
	// Seconds each pattern runs for in Combination
	private const float CombinationTime = 12f;

	// The emission texture of the bulbs' material: only materials using it are animated
	private const string BulbEmissionTexture = "StringLights_Emission";

	private static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");
	private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

	private static bool HasGraphics => SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;

	public readonly string Name;
	private readonly ConfigEntry<LightPattern> _pattern;
	private readonly ConfigEntry<float> _speed;
	private readonly ConfigEntry<float> _brightness;

	// The set's copy of each bulb material it was given (the original is left as it is, as other sets may use it too)
	private readonly Dictionary<Material, Material> _copies = new Dictionary<Material, Material>();
	private Texture2D _texture;
	private Color32[] _pixels;
	private readonly Color32[] _last = new Color32[5];
	private float _nextDraw;
	private int _active;
	private float _drawnBrightness = -1f;

	private readonly System.Random _random = new System.Random();
	private readonly bool[] _twinkleOn = new bool[5];
	private readonly float[] _twinkleNext = new float[5];

	public LightSet(string name, ConfigEntry<LightPattern> pattern, ConfigEntry<float> speed, ConfigEntry<float> brightness)
	{
		Name = name;
		_pattern = pattern;
		_speed = speed;
		_brightness = brightness;
	}

	/// <summary>Gives the bulbs on a prefab this set's animated material, and counts its placed copies so the work stops when none are around.</summary>
	public void Setup(GameObject prefab)
	{
		XmasLightsInstance instance = prefab.GetComponent<XmasLightsInstance>();
		if (!instance)
		{
			instance = prefab.AddComponent<XmasLightsInstance>();
		}
		instance.setName = Name;
		if (!HasGraphics)
		{
			return;
		}
		CreateTexture();
		foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
		{
			Material[] materials = renderer.sharedMaterials;
			bool changed = false;
			for (int i = 0; i < materials.Length; i++)
			{
				Material copy = CopyOf(materials[i]);
				if (copy != null)
				{
					materials[i] = copy;
					changed = true;
				}
			}
			if (changed)
			{
				renderer.sharedMaterials = materials;
			}
		}
		_drawnBrightness = -1f;
		Draw(force: true);
	}

	/// <summary>This set's copy of a bulb material, or null if it isn't one.</summary>
	private Material CopyOf(Material material)
	{
		// Only the bulbs' material: the one that glows from the bulb colour squares (StringLights_Emission.png). Other parts
		// can have emission of their own (the gate's material glows from its own texture), and those are left as they are.
		if (material == null || !material.HasProperty(EmissionMap))
		{
			return null;
		}
		Texture emission = material.GetTexture(EmissionMap);
		if (emission == null || emission.name != BulbEmissionTexture)
		{
			return null;
		}
		if (!_copies.TryGetValue(material, out Material copy))
		{
			copy = new Material(material) { name = material.name + " (" + Name + ")" };
			copy.SetTexture(EmissionMap, _texture);
			_copies[material] = copy;
		}
		return copy;
	}

	private void CreateTexture()
	{
		if (_texture != null)
		{
			return;
		}
		_texture = new Texture2D(Size, Size, TextureFormat.RGBA32, mipChain: false)
		{
			name = "mm_xmas_lights_emission (" + Name + ")",
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		_pixels = new Color32[Size * Size];
		for (int i = 0; i < _pixels.Length; i++)
		{
			_pixels[i] = new Color32(0, 0, 0, 255);
		}
	}

	internal void Added() => _active++;
	internal void Removed() => _active = Math.Max(0, _active - 1);

	public void Tick()
	{
		if (_texture == null || _active == 0 || Time.time < _nextDraw)
		{
			return;
		}
		_nextDraw = Time.time + Interval;
		Draw(force: false);
	}

	private void Draw(bool force)
	{
		if (_texture == null)
		{
			return;
		}

		float brightness = _brightness.Value;
		if (brightness != _drawnBrightness)
		{
			_drawnBrightness = brightness;
			foreach (Material copy in _copies.Values)
			{
				copy.SetColor(EmissionColor, Color.white * brightness);
			}
		}

		float speed = Mathf.Max(0.01f, _speed.Value);
		float t = Time.time * speed;
		LightPattern pattern = _pattern.Value;
		if (pattern == LightPattern.Combination)
		{
			int count = (int)LightPattern.Combination - 1;   // every pattern but Steady and Combination
			pattern = (LightPattern)(1 + (int)(Time.time / CombinationTime) % count);
		}

		bool changed = force;
		for (int g = 0; g < Groups; g++)
		{
			Level(pattern, g, t, speed, out int colour, out float level);
			Color c = Palette[colour] * Mathf.Lerp(OffLevel, 1f, Mathf.Clamp01(level));
			c.a = 1f;
			Color32 c32 = c;
			if (!changed && c32.r == _last[g].r && c32.g == _last[g].g && c32.b == _last[g].b)
			{
				continue;
			}
			changed = true;
			_last[g] = c32;
			for (int y = SquareY0; y < SquareY1; y++)
			{
				for (int x = SquareX[g, 0]; x < SquareX[g, 1]; x++)
				{
					_pixels[y * Size + x] = c32;
				}
			}
		}
		if (changed)
		{
			_texture.SetPixels32(_pixels);
			_texture.Apply(updateMipmaps: false);
		}
	}

	/// <summary>The colour (an index into the palette) and brightness (0-1) of bulb group <paramref name="g"/> at time <paramref name="t"/>.</summary>
	private void Level(LightPattern pattern, int g, float t, float speed, out int colour, out float level)
	{
		colour = g;
		level = 1f;
		switch (pattern)
		{
			case LightPattern.Chase:
			{
				// A bright pulse runs along the string, with a short fading tail behind it
				float head = t * 6f % Groups;
				float behind = (head - g + Groups) % Groups;
				level = behind < 1f ? 1f : Mathf.Clamp01(1f - (behind - 1f) / 1.5f);
				break;
			}
			case LightPattern.ColourWave:
				// The colours move along the string: every bulb steps through all five colours in turn
				colour = (g + (int)(t * 3f)) % Groups;
				break;
			case LightPattern.Twinkle:
				// Each group flicks on and off at random
				if (Time.time >= _twinkleNext[g])
				{
					_twinkleOn[g] = _random.NextDouble() < 0.7;
					_twinkleNext[g] = Time.time + (0.15f + (float)_random.NextDouble() * 0.6f) / speed;
				}
				level = _twinkleOn[g] ? 1f : 0f;
				break;
			case LightPattern.SlowGlow:
				// Each group slowly fades in and out, a little behind the one before it
				level = 0.5f + 0.5f * Mathf.Sin(t * 1.5f - g * (Mathf.PI * 2f / Groups));
				break;
			case LightPattern.Flash:
				// Every bulb blinks on and off together
				level = t * 2f % 1f < 0.5f ? 1f : 0f;
				break;
		}
	}
}

/// <summary>On each placed (or ghost) copy of a lights piece, so a light set is only animated while some of its pieces are loaded.</summary>
internal class XmasLightsInstance : MonoBehaviour
{
	// Which light set the piece belongs to (public so it is copied to each placed copy of the prefab)
	public string setName;

	private LightSet _set;

	private void OnEnable()
	{
		_set = XmasLights.Find(setName);
		_set?.Added();
	}

	private void OnDisable()
	{
		_set?.Removed();
		_set = null;
	}
}
