using Jotunn.Managers;
using UnityEngine;

namespace ChristmasParty;

internal static class PieceAssets
{
	public static EffectList buildWood;
	public static EffectList breakWood;
	public static EffectList hitWood;

	private static bool s_built;

	public static void Init()
	{
		if (s_built)
		{
			return;
		}

		buildWood = Effects("sfx_build_hammer_wood");
		breakWood = Effects("sfx_wood_break");
		hitWood = Effects("sfx_wood_hit");

		s_built = true;
	}

	public static EffectList Effects(params string[] prefabNames)
	{
		EffectList.EffectData[] effects = new EffectList.EffectData[prefabNames.Length];
		for (int i = 0; i < prefabNames.Length; i++)
		{
			effects[i] = new EffectList.EffectData { m_prefab = PrefabManager.Cache.GetPrefab<GameObject>(prefabNames[i]) };
		}
		return new EffectList { m_effectPrefabs = effects };
	}
}
