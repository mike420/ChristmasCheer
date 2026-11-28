using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;
using UnityEngine;
using static ChristmasParty.PieceAssets;

namespace ChristmasParty;

internal static class AddPrefabs
{
	internal const string Category = "ChristmasParty";

	public static void LoadPieces()
	{
		PieceAssets.Init();
		ChristmasPartyPlugin.TryAddPiece(AddXmasLights01);
		ChristmasPartyPlugin.TryAddPiece(AddXmasGates);
		ChristmasPartyPlugin.TryAddPiece(AddXmasGarland);
	}

	public static void AddXmasLights01()
	{
		GameObject gameObject = ChristmasPartyPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_lights_01");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_lights_01",
			Description = "$piece_xmas_lights_01_desc",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Lighting },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 10,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 2,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		XmasLights.Set("lights", MainConfig.lightsPattern, MainConfig.lightsSpeed).Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
	}

	public static void AddXmasGates()
	{
		GameObject gameObject = ChristmasPartyPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_gates");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_gates",
			Description = "$piece_xmas_gates_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Lighting },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 20,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 10,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		// Both posts' lights are one set, with their own settings
		XmasLights.Set("gates", MainConfig.gatesPattern, MainConfig.gatesSpeed).Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
	}

	public static void AddXmasGarland()
	{
		GameObject gameObject = ChristmasPartyPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_garland");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_garland",
			Description = "$piece_xmas_garland_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Lighting },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 10,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 4,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		XmasLights.Set("garland", MainConfig.garlandPattern, MainConfig.garlandSpeed).Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
	}
}
