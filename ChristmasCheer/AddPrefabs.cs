using BepInEx.Configuration;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;
using UnityEngine;
using static ChristmasCheer.PieceAssets;

namespace ChristmasCheer;

internal static class AddPrefabs
{
	internal const string Category = "Christmas Cheer";

	public static void LoadPieces()
	{
		PieceAssets.Init();
		ChristmasCheerPlugin.TryAddPiece(AddXmasLights01);
		ChristmasCheerPlugin.TryAddPiece(AddXmasLights02);
		ChristmasCheerPlugin.TryAddPiece(AddXmasAngelsLight);
		ChristmasCheerPlugin.TryAddPiece(AddXmasBellsLight);
		ChristmasCheerPlugin.TryAddPiece(AddXmasDeerLight);
		ChristmasCheerPlugin.TryAddPiece(AddXmasSnowmanLight);
		ChristmasCheerPlugin.TryAddPiece(AddXmasGarland);
		ChristmasCheerPlugin.TryAddPiece(AddXmasWreath);
		ChristmasCheerPlugin.TryAddPiece(AddXmasTree);
		ChristmasCheerPlugin.TryAddPiece(AddXmasTreeWhite);
		ChristmasCheerPlugin.TryAddPiece(AddXmasGates);
		ChristmasCheerPlugin.TryAddPiece(AddXmasGingerbreadHouse);
		ChristmasCheerPlugin.TryAddPiece(AddXmasCarousel);
		ChristmasCheerPlugin.TryAddPiece(AddXmasTrain);
		ChristmasCheerPlugin.TryAddPiece(AddXmasOlaf);
		ChristmasCheerPlugin.TryAddPiece(AddXmasCabin);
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
					Amount = 1,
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
					Amount = 1,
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
		XmasLights.Set("lights02", MainConfig.lights02Pattern, MainConfig.lights02Speed).Setup(gameObject);
		PieceManager.Instance.AddPiece(customPiece);
	}

	// The window lights: flat glowing pictures to hang on a wall or in a window, each running a light pattern with its
	// own settings (each picture is one part, so it animates as a whole)
	public static void AddXmasAngelsLight() => AddWindowLight("mm_xmas_angels_light", "angels", MainConfig.angelsPattern, MainConfig.angelsSpeed);

	public static void AddXmasBellsLight() => AddWindowLight("mm_xmas_bells_light", "bells", MainConfig.bellsPattern, MainConfig.bellsSpeed);

	public static void AddXmasDeerLight() => AddWindowLight("mm_xmas_deer_light", "deer", MainConfig.deerPattern, MainConfig.deerSpeed);

	public static void AddXmasSnowmanLight() => AddWindowLight("mm_xmas_snowman_light", "snowman", MainConfig.snowmanPattern, MainConfig.snowmanSpeed);

	/// <summary>
	/// Adds a window light: built at a workbench for 1 Resin and 1 Wood, its name and description "$piece_&lt;prefab
	/// without mm_&gt;" and "..._description", and its glow animated as light set <paramref name="lightSet"/>.
	/// </summary>
	private static void AddWindowLight(string prefab, string lightSet, ConfigEntry<LightPattern> pattern, ConfigEntry<float> speed)
	{
		string token = "$piece_" + prefab.Substring("mm_".Length);
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>(prefab);
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = token,
			Description = token + "_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Lighting },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 1,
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
		XmasLights.Set(lightSet, pattern, speed).Setup(gameObject);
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
					Amount = 1,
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
					Amount = 1,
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
					Amount = 1,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 1,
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
					Amount = 1,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 1,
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
					Amount = 1,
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
					Amount = 1,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 1,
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
					Amount = 10,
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
		// Its music, played by CarouselToggle while it runs
		AddSound(gameObject, "Festive_Carousel_Waltz", "carousel's music", loop: true, MainConfig.carouselMusicVolume.Value, minDistance: 6f, maxDistance: 35f);
		// Its string lights (they turn with it), with their own settings
		XmasLights.Set("carousel", MainConfig.carouselPattern, MainConfig.carouselSpeed).Setup(gameObject);
		// [E] to start and stop it
		if (!gameObject.GetComponent<CarouselToggle>())
		{
			gameObject.AddComponent<CarouselToggle>();
		}
		PieceManager.Instance.AddPiece(customPiece);
	}

	public static void AddXmasTrain()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_train");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_train",
			Description = "$piece_xmas_train_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Building },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 4,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 2,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		// Its chugging, played by TrainToggle while it runs (a toy, so heard from closer than the carousel)
		AddSound(gameObject, "steam-locomotive-chugging_1bpm", "toy train's chugging", loop: true, MainConfig.trainSoundVolume.Value, minDistance: 3f, maxDistance: 20f);
		// Its whistle, which TrainToggle blows now and then while it runs: on a child of its own, so it doesn't take the
		// chugging's AudioSource, and carrying a little further than the chugging
		Transform whistle = gameObject.transform.Find(TrainToggle.WhistleChild);
		if (whistle == null)
		{
			whistle = new GameObject(TrainToggle.WhistleChild).transform;
			whistle.SetParent(gameObject.transform, false);
		}
		AddSound(whistle.gameObject, "henrys-whistle", "toy train's whistle", loop: false, volume: 1f, minDistance: 4f, maxDistance: 30f);
		// [E] to start and stop it
		if (!gameObject.GetComponent<TrainToggle>())
		{
			gameObject.AddComponent<TrainToggle>();
		}
		PieceManager.Instance.AddPiece(customPiece);
	}

	public static void AddXmasOlaf()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_olaf");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_olaf",
			Description = "$piece_xmas_olaf_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Building },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 1,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 1,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		PieceManager.Instance.AddPiece(customPiece);
	}

	public static void AddXmasCabin()
	{
		GameObject gameObject = ChristmasCheerPlugin.christmasBundle.LoadAsset<GameObject>("mm_xmas_cabin");
		CustomPiece customPiece = new CustomPiece(gameObject, fixReference: true, new PieceConfig
		{
			Name = "$piece_xmas_cabin",
			Description = "$piece_xmas_cabin_description",
			CraftingStation = "piece_workbench",
			PieceTable = "_HammerPieceTable",
			Category = Category,
			Usage = new[] { PieceUsages.Building },
			Requirements = new RequirementConfig[2]
			{
				new RequirementConfig
				{
					Item = "Wood",
					Amount = 10,
					Recover = true
				},
				new RequirementConfig
				{
					Item = "Resin",
					Amount = 2,
					Recover = true
				}
			}
		});
		gameObject.GetComponent<Piece>().m_placeEffect = buildWood;
		WearNTear component = gameObject.GetComponent<WearNTear>();
		component.m_destroyedEffect = breakWood;
		component.m_hitEffect = hitWood;
		PieceManager.Instance.AddPiece(customPiece);
	}

	/// <summary>
	/// Gives an object a 3D sound from the bundle, heard from it and fading with distance, which the piece's
	/// <see cref="AnimatedPieceToggle"/> plays. Logs a warning, and leaves it silent, if the clip isn't in the bundle.
	/// </summary>
	private static void AddSound(GameObject host, string clipName, string what, bool loop, float volume, float minDistance, float maxDistance)
	{
		AudioClip clip = ChristmasCheerPlugin.christmasBundle.LoadAsset<AudioClip>(clipName);
		if (clip == null)
		{
			Jotunn.Logger.LogWarning($"[ChristmasCheer] The {what} ({clipName}) is not in the asset bundle.");
			return;
		}
		AudioSource source = host.GetComponent<AudioSource>();
		if (!source)
		{
			source = host.AddComponent<AudioSource>();
		}
		source.clip = clip;
		source.loop = loop;
		source.playOnAwake = false;
		source.spatialBlend = 1f;   // heard from the piece, fading with distance
		source.rolloffMode = AudioRolloffMode.Linear;
		source.minDistance = minDistance;
		source.maxDistance = maxDistance;
		source.dopplerLevel = 0f;
		source.volume = volume;
	}
}
