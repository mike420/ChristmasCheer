using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;
using UnityEngine;
using static ChristmasCheer.PieceAssets;

namespace ChristmasCheer;

internal static class AddPrefabs
{
	internal const string Category = "ChristmasCheer";

	public static void LoadPieces()
	{
		PieceAssets.Init();
		ChristmasCheerPlugin.TryAddPiece(AddXmasLights01);
		ChristmasCheerPlugin.TryAddPiece(AddXmasLights02);
        ChristmasCheerPlugin.TryAddPiece(AddXmasGarland);
		ChristmasCheerPlugin.TryAddPiece(AddXmasWreath);
        ChristmasCheerPlugin.TryAddPiece(AddXmasTree);
        ChristmasCheerPlugin.TryAddPiece(AddXmasTreeWhite);
        ChristmasCheerPlugin.TryAddPiece(AddXmasGates);
		ChristmasCheerPlugin.TryAddPiece(AddXmasGingerbreadHouse);
        ChristmasCheerPlugin.TryAddPiece(AddXmasCarousel);
    }

	public static void AddXmasLights01()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_lights_01");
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

	public static void AddXmasLights02()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_lights_02");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_lights_02",
			Description = "$piece_xmas_lights_02_desc",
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
		XmasLights.Set("lights02", MainConfig.lights02Pattern, MainConfig.lights02Speed).Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
    }

    public static void AddXmasGarland()
    {
        GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_garland");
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

	public static void AddXmasWreath()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_wreath");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_wreath",
			Description = "$piece_xmas_wreath_description",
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
		XmasLights.Set("wreath", MainConfig.wreathPattern, MainConfig.wreathSpeed).Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
	}

    public static void AddXmasTree()
    {
        GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_tree");
        CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
        {
            Name = "$piece_xmas_tree",
            Description = "$piece_xmas_tree_description",
            CraftingStation = "piece_workbench",
            PieceTable = "_HammerPieceTable",
            Category = Category,
            Usage = new[] { PieceUsages.Building, PieceUsages.Lighting },
            Requirements = new RequirementConfig[2]
            {
                new RequirementConfig
                {
                    Item = "Wood",
                    Amount = 20,
                    Recover = true
                },
                new RequirementConfig
                {
                    Item = "Resin",
                    Amount = 10,
                    Recover = true
                }
            }
        });
        gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
        WearNTear component = gameObject.GetComponent<WearNTear>();
        component.m_destroyedEffect = breakWood;
        component.m_hitEffect = hitWood;
        XmasLights.Set("tree", MainConfig.treePattern, MainConfig.treeSpeed).Setup(gameObject);
        PieceManager.Instance.AddPiece(customPiece);
    }

    public static void AddXmasTreeWhite()
    {
        GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_tree_white");
        CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
        {
            Name = "$piece_xmas_tree_white",
            Description = "$piece_xmas_tree_white_description",
            CraftingStation = "piece_workbench",
            PieceTable = "_HammerPieceTable",
            Category = Category,
            Usage = new[] { PieceUsages.Building, PieceUsages.Lighting },
            Requirements = new RequirementConfig[2]
            {
                new RequirementConfig
                {
                    Item = "Wood",
                    Amount = 20,
                    Recover = true
                },
                new RequirementConfig
                {
                    Item = "Resin",
                    Amount = 10,
                    Recover = true
                }
            }
        });
        gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
        WearNTear component = gameObject.GetComponent<WearNTear>();
        component.m_destroyedEffect = breakWood;
        component.m_hitEffect = hitWood;
        XmasLights.Set("tree", MainConfig.treePattern, MainConfig.treeSpeed).Setup(gameObject);
        PieceManager.Instance.AddPiece(customPiece);
    }

    public static void AddXmasGates()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_gates");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_gates",
			Description = "$piece_xmas_gates_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Building, PieceUsages.Lighting },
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

	public static void AddXmasGingerbreadHouse()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_gingerbread_house");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_gingerbread_house",
			Description = "$piece_xmas_gingerbread_house_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Building, PieceUsages.Lighting },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 20,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 10,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		XmasLights.Set("gingerbread", MainConfig.gingerbreadPattern, MainConfig.gingerbreadSpeed).Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
    }

    public static void AddXmasCarousel()
    {
        GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_carousel");
        CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
        {
            Name = "$piece_xmas_carousel",
            Description = "$piece_xmas_carousel_description",
            CraftingStation = "piece_workbench",
            PieceTable = "_HammerPieceTable",
            Category = Category,
            Usage = new[] { PieceUsages.Building },
            Requirements = new RequirementConfig[2]
            {
                new RequirementConfig
                {
                    Item = "Wood",
                    Amount = 40,
                    Recover = true
                },
                new RequirementConfig
                {
                    Item = "Resin",
                    Amount = 20,
                    Recover = true
                }
            }
        });
        gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
        WearNTear component = gameObject.GetComponent<WearNTear>();
        component.m_destroyedEffect = breakWood;
        component.m_hitEffect = hitWood;
        // Its music: a looping 3D sound, played by CarouselToggle while it runs
        AudioClip music = ChristmasCheerPlugin.christmasBundle.LoadAsset<AudioClip>("Festive_Carousel_Waltz");
        if (music == null)
        {
            Jotunn.Logger.LogWarning("[ChristmasCheer] The carousel's music (Festive_Carousel_Waltz) is not in the asset bundle.");
        }
        else
        {
            AudioSource source = gameObject.GetComponent<AudioSource>();
            if (!source)
            {
                source = gameObject.AddComponent<AudioSource>();
            }
            source.clip = music;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 1f;   // heard from the carousel, fading with distance
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 6f;
            source.maxDistance = 35f;
            source.dopplerLevel = 0f;
            source.volume = MainConfig.carouselMusicVolume.Value;
        }
        // Its string lights (they turn with it), with their own settings
        XmasLights.Set("carousel", MainConfig.carouselPattern, MainConfig.carouselSpeed).Setup(gameObject);
        // [E] to start and stop it
        if (!gameObject.GetComponent<CarouselToggle>())
        {
            gameObject.AddComponent<CarouselToggle>();
        }
        PieceManager.Instance.AddPiece(customPiece);
    }
}
