using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace ChristmasCheer;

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
/// Animates the Christmas lights. Every bulb's UVs sit on one patch of colour in its emission texture (one of five flat
/// squares, or one of the tree's four painted columns), so each patch is a group of bulbs. Each <see cref="LightSet"/> (the
/// string lights, the gates, ...) gives its pieces' bulbs a copy of their material with a texture made here, and redraws the
/// patches in it as its pattern runs, with its own settings. Every placed piece of a set runs the same pattern in step.
/// </summary>
internal static class XmasLights
{
	private static readonly Dictionary<string, LightSet> s_sets = new Dictionary<string, LightSet>();

	/// <summary>The light set called <paramref name="name"/>, made with the given settings the first time it is asked for.</summary>
	public static LightSet Set(string name, ConfigEntry<LightPattern> pattern, ConfigEntry<float> speed)
	{
		if (!s_sets.TryGetValue(name, out LightSet set))
		{
			s_sets[name] = set = new LightSet(name, pattern, speed);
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
	// How bright an "off" bulb still is, so it keeps a hint of its colour
	private const float OffLevel = 0.06f;
	// The textures are redrawn at most this often
	private const float Interval = 1f / 30f;
	// Seconds each pattern runs for in Combination
	private const float CombinationTime = 12f;
	// The most bulb groups a layout has
	private const int MaxGroups = 8;

	// The bulbs' emission textures, by layout: only materials glowing from one of these are animated
	private static readonly HashSet<string> SquareTextures = new HashSet<string>
	{
		"StringLights_Emission",
		"garland_lights_e",
	};
	private static readonly HashSet<string> ColumnTextures = new HashSet<string>
	{
		"xmas_tree_lights",
	};
	private const string SquaresKey = "(squares)";

	private static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");

	private static bool HasGraphics => SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;

	public readonly string Name;
	private readonly ConfigEntry<LightPattern> _pattern;
	private readonly ConfigEntry<float> _speed;

	// The set's copy of each bulb material it was given (the original is left as it is, as other sets may use it too)
	private readonly Dictionary<Material, Material> _copies = new Dictionary<Material, Material>();
	// The textures the set draws: one for the square layout (all its textures share it), one per column texture
	private readonly Dictionary<string, BulbTexture> _textures = new Dictionary<string, BulbTexture>();
	private float _nextDraw;
	private int _active;

	private readonly System.Random _random = new System.Random();
	private readonly bool[] _twinkleOn = new bool[MaxGroups];
	private readonly float[] _twinkleNext = new float[MaxGroups];

	public LightSet(string name, ConfigEntry<LightPattern> pattern, ConfigEntry<float> speed)
	{
		Name = name;
		_pattern = pattern;
		_speed = speed;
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
		int bulbMaterials = 0;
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
					bulbMaterials++;
				}
			}
			if (changed)
			{
				renderer.sharedMaterials = materials;
			}
		}
		if (bulbMaterials == 0)
		{
			Jotunn.Logger.LogWarning("[ChristmasCheer] " + prefab.name + " has no bulb material to animate (light set \"" + Name + "\").");
		}
		Draw(force: true);
	}

	/// <summary>This set's copy of a bulb material, or null if it isn't one.</summary>
	private Material CopyOf(Material material)
	{
		// Only the bulbs' material: one glowing from a bulb texture. Other parts can glow from textures of their own (the
		// gate's material), or have a bulb texture in their emission slot with emission off (the garland's leaves, the tree
		// and its ornaments), and those are left as they are.
		if (material == null || !material.HasProperty(EmissionMap) || !material.IsKeywordEnabled("_EMISSION"))
		{
			return null;
		}
		Texture emission = material.GetTexture(EmissionMap);
		BulbTexture texture = emission != null ? TextureFor(emission) : null;
		if (texture == null)
		{
			return null;
		}
		if (!_copies.TryGetValue(material, out Material copy))
		{
			copy = new Material(material) { name = material.name + " (" + Name + ")" };
			copy.SetTexture(EmissionMap, texture.Texture);
			_copies[material] = copy;
		}
		return copy;
	}

	// The set's texture for bulbs glowing from this emission texture, made the first time; null if it isn't a bulb texture
	private BulbTexture TextureFor(Texture emission)
	{
		bool squares = SquareTextures.Contains(emission.name);
		if (!squares && !ColumnTextures.Contains(emission.name))
		{
			return null;
		}
		string key = squares ? SquaresKey : emission.name;
		if (!_textures.TryGetValue(key, out BulbTexture texture))
		{
			try
			{
				texture = squares ? new SquareBulbTexture(Name) : new ColumnBulbTexture(Name, emission);
			}
			catch (Exception e)
			{
				Jotunn.Logger.LogWarning("[ChristmasCheer] Could not make the animated texture for " + emission.name + " (light set \"" + Name + "\"): " + e.Message);
				texture = null;   // (its bulbs are left as they are)
			}
			_textures[key] = texture;
		}
		return texture;
	}

	internal void Added() => _active++;
	internal void Removed() => _active = Math.Max(0, _active - 1);

	public void Tick()
	{
		if (_textures.Count == 0 || _active == 0 || Time.time < _nextDraw)
		{
			return;
		}
		_nextDraw = Time.time + Interval;
		Draw(force: false);
	}

	private void Draw(bool force)
	{
		float speed = Mathf.Max(0.01f, _speed.Value);
		float t = Time.time * speed;
		LightPattern pattern = _pattern.Value;
		if (pattern == LightPattern.Combination)
		{
			int count = (int)LightPattern.Combination - 1;   // every pattern but Steady and Combination
			pattern = (LightPattern)(1 + (int)(Time.time / CombinationTime) % count);
		}

		foreach (BulbTexture texture in _textures.Values)
		{
			if (texture == null)
			{
				continue;
			}
			int groups = Math.Min(texture.Groups, MaxGroups);
			bool changed = force;
			for (int g = 0; g < groups; g++)
			{
				Level(pattern, g, groups, t, speed, out int colour, out float level);
				changed |= texture.Paint(g, colour, Mathf.Lerp(OffLevel, 1f, Mathf.Clamp01(level)), force);
			}
			if (changed)
			{
				texture.Apply();
			}
		}
	}

	/// <summary>The colour (which of the layout's colours) and brightness (0-1) of bulb group <paramref name="g"/> of <paramref name="groups"/> at time <paramref name="t"/>.</summary>
	private void Level(LightPattern pattern, int g, int groups, float t, float speed, out int colour, out float level)
	{
		colour = g;
		level = 1f;
		switch (pattern)
		{
			case LightPattern.Chase:
			{
				// A bright pulse runs along the string, with a short fading tail behind it
				float head = t * 6f % groups;
				float behind = (head - g + groups) % groups;
				level = behind < 1f ? 1f : Mathf.Clamp01(1f - (behind - 1f) / 1.5f);
				break;
			}
			case LightPattern.ColourWave:
				// The colours move along the string: every bulb steps through all the colours in turn
				colour = (g + (int)(t * 3f)) % groups;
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
				level = 0.5f + 0.5f * Mathf.Sin(t * 1.5f - g * (Mathf.PI * 2f / groups));
				break;
			case LightPattern.Flash:
				// Every bulb blinks on and off together
				level = t * 2f % 1f < 0.5f ? 1f : 0f;
				break;
		}
	}
}

/// <summary>A light set's animated emission texture for one bulb layout: each group of bulbs is a patch of it, redrawn as the pattern runs.</summary>
internal abstract class BulbTexture
{
	public Texture2D Texture { get; protected set; }
	protected Color32[] Pixels;

	public abstract int Groups { get; }

	/// <summary>Draws bulb group <paramref name="g"/> in the layout's colour <paramref name="colour"/> at <paramref name="level"/> (0-1). False if nothing changed.</summary>
	public abstract bool Paint(int g, int colour, float level, bool force);

	public virtual void Apply()
	{
		Texture.SetPixels32(Pixels);
		Texture.Apply(updateMipmaps: false);
	}
}

/// <summary>
/// The string lights, gates and garland: every bulb's UVs sit on one of five flat colour squares (red, yellow, blue, green,
/// orange; see StringLights_Emission.png), so each square is a group of bulbs, drawn here in its palette colour.
/// </summary>
internal class SquareBulbTexture : BulbTexture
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

	// The texture is 64x64 (the 1024x1024 layout / 16) with point filtering, so each bulb only ever samples its own square.
	// Each square's texels: x from-to (exclusive), all on rows 4-10
	private const int Size = 64;
	private static readonly int[,] SquareX = { { 23, 30 }, { 31, 38 }, { 38, 45 }, { 45, 53 }, { 53, 60 } };
	private const int SquareY0 = 4, SquareY1 = 11;

	private readonly Color32[] _last = new Color32[5];

	public override int Groups => Palette.Length;

	public SquareBulbTexture(string setName)
	{
		Texture = new Texture2D(Size, Size, TextureFormat.RGBA32, mipChain: false)
		{
			name = "mm_xmas_lights_emission (" + setName + ")",
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		Pixels = new Color32[Size * Size];
		for (int i = 0; i < Pixels.Length; i++)
		{
			Pixels[i] = new Color32(0, 0, 0, 255);
		}
	}

	public override bool Paint(int g, int colour, float level, bool force)
	{
		Color c = Palette[colour] * level;
		c.a = 1f;
		Color32 c32 = c;
		if (!force && c32.r == _last[g].r && c32.g == _last[g].g && c32.b == _last[g].b)
		{
			return false;
		}
		_last[g] = c32;
		for (int y = SquareY0; y < SquareY1; y++)
		{
			for (int x = SquareX[g, 0]; x < SquareX[g, 1]; x++)
			{
				Pixels[y * Size + x] = c32;
			}
		}
		return true;
	}
}

/// <summary>
/// The Christmas tree: its texture (xmas_tree_lights.png) is painted in four columns (red, orange, green, blue), and every
/// bulb's UVs sit in one column, all on the same rows. Each column is a group of bulbs, drawn here from the texture's own
/// pixels so the bulbs keep their shading: dimmed, or copied from another column to change colour.
/// </summary>
internal class ColumnBulbTexture : BulbTexture
{
	// The texture is read at 256x256 (from 512x512)
	private const int Size = 256;
	private const int Columns = 4;
	private const int ColumnWidth = Size / Columns;
	// The rows the bulbs use (v 410-466 of 512 from the top: rows 23-51 here, counted from the bottom), with a little room
	private const int Row0 = 20, Row1 = 56;

	private readonly Color32[] _source;
	private readonly int[] _lastColour = new int[Columns];
	private readonly byte[] _lastLevel = new byte[Columns];

	public override int Groups => Columns;

	public ColumnBulbTexture(string setName, Texture original)
	{
		_source = ReadPixels(original);
		Pixels = (Color32[])_source.Clone();
		Texture = new Texture2D(Size, Size, TextureFormat.RGBA32, mipChain: true)
		{
			name = original.name + " (" + setName + ")",
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp
		};
	}

	// The texture isn't readable (it's only on the GPU), so it is drawn into a render texture and read back from that
	private static Color32[] ReadPixels(Texture original)
	{
		RenderTexture rt = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
		RenderTexture active = RenderTexture.active;
		Texture2D read = new Texture2D(Size, Size, TextureFormat.RGBA32, mipChain: false);
		try
		{
			Graphics.Blit(original, rt);
			RenderTexture.active = rt;
			read.ReadPixels(new Rect(0, 0, Size, Size), 0, 0, recalculateMipMaps: false);
			read.Apply(updateMipmaps: false);
			return read.GetPixels32();
		}
		finally
		{
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(rt);
			UnityEngine.Object.Destroy(read);
		}
	}

	public override bool Paint(int g, int colour, float level, bool force)
	{
		byte level8 = (byte)Mathf.RoundToInt(level * 255f);
		if (!force && _lastColour[g] == colour && _lastLevel[g] == level8)
		{
			return false;
		}
		_lastColour[g] = colour;
		_lastLevel[g] = level8;
		int from = colour * ColumnWidth, to = g * ColumnWidth;
		for (int y = Row0; y < Row1; y++)
		{
			int row = y * Size;
			for (int x = 0; x < ColumnWidth; x++)
			{
				Color32 c = _source[row + from + x];
				Pixels[row + to + x] = new Color32((byte)(c.r * level8 / 255), (byte)(c.g * level8 / 255), (byte)(c.b * level8 / 255), c.a);
			}
		}
		return true;
	}

	public override void Apply()
	{
		Texture.SetPixels32(Pixels);
		Texture.Apply(updateMipmaps: true);   // (from a distance the bulbs are small)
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
