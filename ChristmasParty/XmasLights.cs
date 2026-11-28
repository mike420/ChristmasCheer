using System;
using System.Collections.Generic;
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
/// (red, yellow, blue, green, orange, repeating along the string), so each square is a group of bulbs. The lights'
/// material is given a small texture made here, and the squares in it are redrawn as the pattern runs.
/// The material is shared, so every placed string runs the same pattern in step.
/// </summary>
internal static class XmasLights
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

	private static readonly int EmissionMap = Shader.PropertyToID("_EmissionMap");
	private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

	private static readonly List<Material> s_materials = new List<Material>();
	private static Texture2D s_texture;
	private static Color32[] s_pixels;
	private static readonly Color32[] s_last = new Color32[5];
	private static float s_nextDraw;
	private static int s_active;
	private static float s_brightness = -1f;

	private static readonly System.Random s_random = new System.Random();
	private static readonly bool[] s_twinkleOn = new bool[5];
	private static readonly float[] s_twinkleNext = new float[5];

	private static bool HasGraphics => SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;

	/// <summary>Gives a lights prefab the animated emission texture, and counts its placed copies so the work stops when none are around.</summary>
	public static void Setup(GameObject prefab)
	{
		if (!prefab.GetComponent<XmasLightsInstance>())
		{
			prefab.AddComponent<XmasLightsInstance>();
		}
		if (!HasGraphics)
		{
			return;
		}
		CreateTexture();
		foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
		{
			foreach (Material material in renderer.sharedMaterials)
			{
				// Only the bulbs' material: one that already glows from an emission texture. Other parts (like the wooden
				// anchors) use the Standard shader too, so they have an emission slot, but it is off and empty.
				if (material != null && !s_materials.Contains(material) && material.HasProperty(EmissionMap)
					&& material.IsKeywordEnabled("_EMISSION") && material.GetTexture(EmissionMap) != null)
				{
					material.SetTexture(EmissionMap, s_texture);
					s_materials.Add(material);
				}
			}
		}
		s_brightness = -1f;
		Draw(force: true);
	}

	private static void CreateTexture()
	{
		if (s_texture != null)
		{
			return;
		}
		s_texture = new Texture2D(Size, Size, TextureFormat.RGBA32, mipChain: false)
		{
			name = "mm_xmas_lights_emission",
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		s_pixels = new Color32[Size * Size];
		for (int i = 0; i < s_pixels.Length; i++)
		{
			s_pixels[i] = new Color32(0, 0, 0, 255);
		}
	}

	internal static void Added() => s_active++;
	internal static void Removed() => s_active = Math.Max(0, s_active - 1);

	/// <summary>Called every frame from the plugin.</summary>
	public static void Tick()
	{
		if (s_texture == null || s_active == 0 || Time.time < s_nextDraw)
		{
			return;
		}
		s_nextDraw = Time.time + Interval;
		Draw(force: false);
	}

	private static void Draw(bool force)
	{
		if (s_texture == null)
		{
			return;
		}

		float brightness = MainConfig.lightsBrightness.Value;
		if (brightness != s_brightness)
		{
			s_brightness = brightness;
			foreach (Material material in s_materials)
			{
				if (material != null)
				{
					material.SetColor(EmissionColor, Color.white * brightness);
				}
			}
		}

		float t = Time.time * MainConfig.lightsSpeed.Value;
		LightPattern pattern = MainConfig.lightsPattern.Value;
		if (pattern == LightPattern.Combination)
		{
			int count = (int)LightPattern.Combination - 1;   // every pattern but Steady and Combination
			pattern = (LightPattern)(1 + (int)(Time.time / CombinationTime) % count);
		}

		bool changed = force;
		for (int g = 0; g < Groups; g++)
		{
			Level(pattern, g, t, out int colour, out float level);
			Color c = Palette[colour] * Mathf.Lerp(OffLevel, 1f, Mathf.Clamp01(level));
			c.a = 1f;
			Color32 c32 = c;
			if (!changed && c32.r == s_last[g].r && c32.g == s_last[g].g && c32.b == s_last[g].b)
			{
				continue;
			}
			changed = true;
			s_last[g] = c32;
			for (int y = SquareY0; y < SquareY1; y++)
			{
				for (int x = SquareX[g, 0]; x < SquareX[g, 1]; x++)
				{
					s_pixels[y * Size + x] = c32;
				}
			}
		}
		if (changed)
		{
			s_texture.SetPixels32(s_pixels);
			s_texture.Apply(updateMipmaps: false);
		}
	}

	/// <summary>The colour (an index into the palette) and brightness (0-1) of bulb group <paramref name="g"/> at time <paramref name="t"/>.</summary>
	private static void Level(LightPattern pattern, int g, float t, out int colour, out float level)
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
				if (Time.time >= s_twinkleNext[g])
				{
					s_twinkleOn[g] = s_random.NextDouble() < 0.7;
					s_twinkleNext[g] = Time.time + (0.15f + (float)s_random.NextDouble() * 0.6f) / MainConfig.lightsSpeed.Value;
				}
				level = s_twinkleOn[g] ? 1f : 0f;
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

/// <summary>On each placed (or ghost) copy of a lights piece, so the lights are only animated while some are loaded.</summary>
internal class XmasLightsInstance : MonoBehaviour
{
	private void OnEnable() => XmasLights.Added();
	private void OnDisable() => XmasLights.Removed();
}
