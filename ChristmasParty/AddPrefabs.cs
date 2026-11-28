using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;
using UnityEngine;
using static ChristmasParty.PieceAssets;

namespace ChristmasParty;

internal static class AddPrefabs
{
	internal const string Category = "ChristmasParty";
	internal const string XmasLights01PrefabName = "mm_xmas_lights_01";

	public static void LoadPieces()
	{
		PieceAssets.Init();
		ChristmasPartyPlugin.TryAddPiece(AddXmasLights01);
	}

	public static void AddXmasLights01()
	{
		GameObject gameObject = ChristmasPartyPlugin.christmasBundle.LoadAsset<GameObject>(XmasLights01PrefabName);
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_lights_01",
			Description = "$piece_xmas_lights_01_desc",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Building },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 2,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 1,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		XmasLights.Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
	}
}
