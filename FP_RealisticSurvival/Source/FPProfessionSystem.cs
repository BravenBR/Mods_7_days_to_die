using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using Challenges;
using HarmonyLib;
using UnityEngine;

namespace FP.RealisticSurvival.Professions
{
	public sealed class ModApi : IModApi
	{
		public void InitMod(Mod mod)
		{
			try
			{
				ProfessionManager.SetModPath(mod == null ? string.Empty : mod.Path);
				PatchProfessionSystem();
				ModEvents.GameStartDone.RegisterHandler(OnGameStartDone);
				ModEvents.UnityUpdate.RegisterHandler(OnUnityUpdate);
				ModEvents.WorldShuttingDown.RegisterHandler(OnWorldShuttingDown);
				Log.Out("[FP_RealisticSurvival] Loaded server-authoritative profession progression.");
			}
			catch (Exception ex)
			{
				Log.Error("[FP_RealisticSurvival] Failed to initialize professions: " + ex);
			}
		}

		private static void PatchProfessionSystem()
		{
			Harmony harmony = new Harmony("fp.realisticsurvival.professions");
			Assembly assembly = typeof(ModApi).Assembly;
			int patchedClasses = 0;
			int failedClasses = 0;

			foreach (Type type in assembly.GetTypes())
			{
				if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
				{
					continue;
				}

				try
				{
					harmony.CreateClassProcessor(type).Patch();
					patchedClasses++;
				}
				catch (Exception ex)
				{
					failedClasses++;
					Log.Error("[FP_RealisticSurvival] Harmony patch failed for " + type.FullName + ": " + ex);
				}
			}

			Log.Out(
				"[FP_RealisticSurvival] Harmony classes applied: " +
				patchedClasses + ", failed: " + failedClasses + ".");
		}

		private static void OnGameStartDone(ref ModEvents.SGameStartDoneData data)
		{
			ProfessionManager.ResetRuntime();
		}

		private static void OnUnityUpdate(ref ModEvents.SUnityUpdateData data)
		{
			ProfessionManager.Update();
		}

		private static void OnWorldShuttingDown(ref ModEvents.SWorldShuttingDownData data)
		{
			ProfessionManager.ResetRuntime();
		}
	}

	internal sealed class ProfessionDefinition
	{
		public readonly string Name;
		public readonly string SettingName;

		public ProfessionDefinition(string name)
		{
			Name = name;
			SettingName = name + "XpPercent";
		}
	}

	internal static class ProfessionManager
	{
		public static readonly int[] LevelThresholds = { 0, 1000, 4000, 12000, 30000, 70000 };

		public static readonly ProfessionDefinition[] Definitions =
		{
			new ProfessionDefinition("fpMiner"),
			new ProfessionDefinition("fpLumberjack"),
			new ProfessionDefinition("fpGunslinger"),
			new ProfessionDefinition("fpSmg"),
			new ProfessionDefinition("fpRifleman"),
			new ProfessionDefinition("fpSharpshooter"),
			new ProfessionDefinition("fpHunter"),
			new ProfessionDefinition("fpCrossbowman"),
			new ProfessionDefinition("fpShotgunner"),
			new ProfessionDefinition("fpAssassin"),
			new ProfessionDefinition("fpBrawler"),
			new ProfessionDefinition("fpCrusher"),
			new ProfessionDefinition("fpClubs"),
			new ProfessionDefinition("fpSpearman"),
			new ProfessionDefinition("fpBaton"),
			new ProfessionDefinition("fpLooter"),
			new ProfessionDefinition("fpLightArmor"),
			new ProfessionDefinition("fpMediumArmor"),
			new ProfessionDefinition("fpHeavyArmor"),
			new ProfessionDefinition("fpCook"),
			new ProfessionDefinition("fpFarmer"),
			new ProfessionDefinition("fpLocksmith"),
			new ProfessionDefinition("fpDemolition"),
			new ProfessionDefinition("fpEngineer"),
			new ProfessionDefinition("fpMechanic"),
			new ProfessionDefinition("fpMedic"),
			new ProfessionDefinition("fpBuilder"),
			new ProfessionDefinition("fpSurvivor"),
			new ProfessionDefinition("fpInfiltrator"),
			new ProfessionDefinition("fpMerchant")
		};

		private static readonly Dictionary<string, ProfessionDefinition> ByName =
			new Dictionary<string, ProfessionDefinition>(StringComparer.OrdinalIgnoreCase);

		private static float nextPlayerRefresh;
		private static float nextSurvivalAward;
		private static float nextLocalXpPoll;
		private static float localXpBaselineUntil;
		private static float localXpNotificationAt;
		private static string modPath = string.Empty;
		private static bool recipeRequirementsLoaded;
		private static int observedLocalPlayerId = int.MinValue;
		private static readonly Dictionary<string, float> ObservedLocalXp =
			new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<string, float> PendingLocalXp =
			new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
		private const string RemoteXpReasonPrefix = "FP_RS_PROFESSION_XP|";
		private const int RemoteXpScale = 100;
		private const string DukeNoteMerchantXpCVar = "fp_duke_note_merchant_xp";
		private const string TraderSaleXpCVar = "_xpFromSelling";
		private const string TraderSaleChallengeStat = "fp_trader_sale_dukes";
		private static readonly FieldInfo ChallengeAwardCreditField =
			AccessTools.Field(typeof(QuestEventManager), "ChallengeAwardCredit");
		private static readonly FieldInfo ChallengeStatField =
			AccessTools.Field(typeof(ChallengeObjectiveChallengeStatAwarded), "challengeStat");
		private static readonly PropertyInfo ChallengeCurrentProperty =
			AccessTools.Property(typeof(BaseChallengeObjective), "Current");
		private static readonly PropertyInfo ChallengeCompleteProperty =
			AccessTools.Property(typeof(BaseChallengeObjective), "Complete");
		private static int lastTraderSaleCreditFrame = -1;
		private static int lastTraderSaleCreditAmount;
		private static readonly Dictionary<string, int> RemoteXpRequestsThisFrame =
			new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<string, float> RecentCraftXpAwards =
			new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<string, float> RecentItemGainXpAwards =
			new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<string, List<RecipeRequirement>> RecipeRequirements =
			new Dictionary<string, List<RecipeRequirement>>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<int, ProfessionLevelCache> ProfessionLevelCaches =
			new Dictionary<int, ProfessionLevelCache>();
		private static readonly Dictionary<int, LootContext> LootContexts =
			new Dictionary<int, LootContext>();
		private static readonly Dictionary<int, HarvestContext> LastHarvestContexts =
			new Dictionary<int, HarvestContext>();
		private static readonly FieldInfo CollectedItemsField =
			AccessTools.Field(typeof(XUiC_CollectedItemList), "items");
		private static FieldInfo notificationSkillField;
		private static FieldInfo notificationItemField;
		private const string NoProfessionResetCVar = "fp_professions_no_reset";
		private static readonly Dictionary<string, float> ProfessionXpScales =
			new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase)
			{
				{ "fpMiner", 0.35f },
				{ "fpLumberjack", 0.35f },
				{ "fpGunslinger", 0.25f },
				{ "fpSmg", 0.25f },
				{ "fpRifleman", 0.25f },
				{ "fpSharpshooter", 0.25f },
				{ "fpHunter", 0.25f },
				{ "fpCrossbowman", 0.25f },
				{ "fpShotgunner", 0.25f },
				{ "fpAssassin", 0.25f },
				{ "fpBrawler", 0.25f },
				{ "fpCrusher", 0.25f },
				{ "fpClubs", 0.25f },
				{ "fpSpearman", 0.25f },
				{ "fpBaton", 0.25f },
				{ "fpLooter", 0.45f },
				{ "fpLightArmor", 0.35f },
				{ "fpMediumArmor", 0.35f },
				{ "fpHeavyArmor", 0.35f },
				{ "fpCook", 0.55f },
				{ "fpFarmer", 0.35f },
				{ "fpLocksmith", 0.5f },
				{ "fpDemolition", 0.3f },
				{ "fpEngineer", 0.5f },
				{ "fpMechanic", 0.35f },
				{ "fpMedic", 0.55f },
				{ "fpBuilder", 0.35f },
				{ "fpSurvivor", 0.45f },
				{ "fpInfiltrator", 0.45f },
				{ "fpMerchant", 0.55f }
			};
		private sealed class RecipeRequirement
		{
			public string Profession;
			public int Level;
		}

		private sealed class ProfessionLevelCache
		{
			public float Until;
			public readonly Dictionary<string, int> Levels =
				new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		}

		private struct HarvestContext
		{
			public string BlockName;
			public float Until;
		}

		private sealed class LootContext
		{
			public float Until;
			public bool HasSnapshot;
			public readonly Dictionary<string, int> RemainingItems =
				new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		}

		public sealed class HarvestAwardContext
		{
			public EntityPlayer Player;
			public string TargetItemName;
			public string HeldName;
			public string BlockName;
			public float CreatedAt;
			public readonly Dictionary<string, int> BeforeCounts =
				new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		}

		static ProfessionManager()
		{
			for (int i = 0; i < Definitions.Length; i++)
			{
				ByName[Definitions[i].Name] = Definitions[i];
			}
		}

		public static void SetModPath(string path)
		{
			modPath = path ?? string.Empty;
			recipeRequirementsLoaded = false;
			RecipeRequirements.Clear();
		}

		public static void ResetRuntime()
		{
			nextPlayerRefresh = 0f;
			nextSurvivalAward = 0f;
			nextLocalXpPoll = 0f;
			localXpBaselineUntil = 0f;
			localXpNotificationAt = 0f;
			observedLocalPlayerId = int.MinValue;
			ObservedLocalXp.Clear();
			PendingLocalXp.Clear();
			RemoteXpRequestsThisFrame.Clear();
			RecentCraftXpAwards.Clear();
			RecentItemGainXpAwards.Clear();
			ProfessionLevelCaches.Clear();
			LootContexts.Clear();
			LastHarvestContexts.Clear();
		}

		public static void Update()
		{
			if (GameManager.Instance == null || GameManager.Instance.World == null)
			{
				return;
			}

			World world = GameManager.Instance.World;
			float now = Time.realtimeSinceStartup;
			UpdateLocalXpNotifications(world, now);
			if (now >= nextPlayerRefresh)
			{
				nextPlayerRefresh = now + 3f;
				List<EntityPlayer> players = world.GetPlayers();
				for (int i = 0; i < players.Count; i++)
				{
					EnsurePlayer(players[i]);
				}
			}

			if (!world.IsRemote() && now >= nextSurvivalAward)
			{
				nextSurvivalAward = now + 60f;
				List<EntityPlayer> players = world.GetPlayers();
				for (int i = 0; i < players.Count; i++)
				{
					EntityPlayer player = players[i];
					if (player != null && player.IsSpawned() && player.Health > 0)
					{
						AddXp(player, "fpSurvivor", 5f, "time alive");
					}
				}
			}
		}

		private static void UpdateLocalXpNotifications(World world, float now)
		{
			if (now < nextLocalXpPoll)
			{
				return;
			}

			nextLocalXpPoll = now + 0.1f;
			EntityPlayerLocal player = world.GetPrimaryPlayer() as EntityPlayerLocal;
			if (player == null || player.Buffs == null || player.Progression == null)
			{
				return;
			}

			if (observedLocalPlayerId != player.entityId)
			{
				observedLocalPlayerId = player.entityId;
				localXpBaselineUntil = now + 5f;
				localXpNotificationAt = 0f;
				ObservedLocalXp.Clear();
				PendingLocalXp.Clear();
			}

			bool establishingBaseline = now < localXpBaselineUntil;
			for (int i = 0; i < Definitions.Length; i++)
			{
				string profession = Definitions[i].Name;
				float current = GetXp(player, profession);
				float previous;
				if (!ObservedLocalXp.TryGetValue(profession, out previous) ||
					establishingBaseline ||
					current < previous)
				{
					ObservedLocalXp[profession] = current;
					continue;
				}

				float gained = current - previous;
				ObservedLocalXp[profession] = current;
				if (gained <= 0.01f)
				{
					continue;
				}

				bool hadPending = PendingLocalXp.Count > 0;
				float pending;
				PendingLocalXp.TryGetValue(profession, out pending);
				PendingLocalXp[profession] = pending + gained;
				if (!hadPending)
				{
					localXpNotificationAt = now + 0.6f;
				}
			}

			if (PendingLocalXp.Count == 0 || now < localXpNotificationAt)
			{
				return;
			}

			for (int i = 0; i < Definitions.Length; i++)
			{
				string profession = Definitions[i].Name;
				float amount;
				if (PendingLocalXp.TryGetValue(profession, out amount))
				{
					ShowProfessionXpNotification(player, profession, Mathf.Max(1, Mathf.RoundToInt(amount)));
				}
			}

			PendingLocalXp.Clear();
			localXpNotificationAt = 0f;
		}

		private static void ShowProfessionXpNotification(
			EntityPlayerLocal player,
			string profession,
			int amount)
		{
			if (amount <= 0)
			{
				return;
			}

			try
			{
				LocalPlayerUI playerUi = LocalPlayerUI.GetUIForPlayer(player);
				XUiC_CollectedItemList notificationList =
					playerUi == null || playerUi.xui == null
						? null
						: playerUi.xui.CollectedItemList;
				ProgressionValue value = player.Progression.GetProgressionValue(profession);
				if (notificationList == null || value == null)
				{
					return;
				}

				notificationList.AddCraftingSkillNotification(value, false);
				ReplaceProfessionNotificationText(
					notificationList,
					value,
					"+" + amount.ToString(CultureInfo.InvariantCulture) +
					" XP - " + Localization.Get(profession + "Name"));
			}
			catch (Exception ex)
			{
				Log.Warning("[FP_RealisticSurvival] Could not display profession XP: " + ex.Message);
			}
		}

		private static void ReplaceProfessionNotificationText(
			XUiC_CollectedItemList notificationList,
			ProgressionValue profession,
			string text)
		{
			IList items = CollectedItemsField == null
				? null
				: CollectedItemsField.GetValue(notificationList) as IList;
			if (items == null)
			{
				return;
			}

			for (int i = items.Count - 1; i >= 0; i--)
			{
				object data = items[i];
				if (data == null)
				{
					continue;
				}

				if (notificationSkillField == null || notificationSkillField.DeclaringType != data.GetType())
				{
					notificationSkillField = AccessTools.Field(data.GetType(), "CraftingSkill");
					notificationItemField = AccessTools.Field(data.GetType(), "Item");
				}

				ProgressionValue entrySkill = notificationSkillField == null
					? null
					: notificationSkillField.GetValue(data) as ProgressionValue;
				if (entrySkill == null || !entrySkill.Name.Equals(profession.Name, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}

				GameObject item = notificationItemField == null
					? null
					: notificationItemField.GetValue(data) as GameObject;
				if (item == null)
				{
					return;
				}

				UILabel label = item.transform.GetComponentInChildren<UILabel>();
				if (label == null)
				{
					label = item.transform.GetComponent<UILabel>();
				}

				if (label != null)
				{
					label.text = text;
				}
				return;
			}
		}

		public static void EnsurePlayer(EntityPlayer player)
		{
			if (player == null || player.Progression == null || player.Buffs == null)
			{
				return;
			}

			bool isServer = player.world != null && !player.world.IsRemote();
			for (int i = 0; i < Definitions.Length; i++)
			{
				string profession = Definitions[i].Name;
				string cvar = GetXpCVar(profession);
				if (isServer)
				{
					player.Buffs.TrackCustomVar(cvar, true);
				}

				float xp = Mathf.Max(0f, player.Buffs.GetCustomVar(cvar));
				SetProfessionLevel(player, profession, GetLevelForXp(xp));
			}

			if (isServer)
			{
				player.Buffs.TrackCustomVar(NoProfessionResetCVar, true);
				ClearVanillaDeathPenalty(player);
				player.Progression.SkillPoints = 0;
			}
		}

		public static void AwardXp(EntityPlayer player, string profession, float baseAmount, string source)
		{
			if (player == null ||
				player.world == null ||
				baseAmount <= 0f ||
				string.IsNullOrEmpty(profession) ||
				!ByName.ContainsKey(profession))
			{
				return;
			}

			if (!player.world.IsRemote())
			{
				AddXp(player, profession, baseAmount, source);
				return;
			}

			RequestServerXp(player, profession, baseAmount, source);
			AddLocalXpPreview(player, profession, baseAmount, source);
		}

		public static bool IsRemoteXpReason(string reason)
		{
			return !string.IsNullOrEmpty(reason) &&
				reason.StartsWith(RemoteXpReasonPrefix, StringComparison.Ordinal);
		}

		public static bool ConsumeRemoteXpRequest(int entityId, string reason, int scaledAmount)
		{
			if (!IsRemoteXpReason(reason))
			{
				return false;
			}

			World world = GameManager.Instance == null ? null : GameManager.Instance.World;
			EntityPlayer player = world == null ? null : world.GetEntity(entityId) as EntityPlayer;
			if (player == null || player.world == null || player.world.IsRemote())
			{
				return true;
			}

			string payload = reason.Substring(RemoteXpReasonPrefix.Length);
			string[] parts = payload.Split(new[] { '|' }, 2);
			string profession = parts.Length > 0 ? parts[0] : string.Empty;
			string source = parts.Length > 1 ? parts[1] : "remote";
			float baseAmount = Mathf.Max(0f, scaledAmount / (float)RemoteXpScale);
			AddXp(player, profession, baseAmount, source);
			return true;
		}

		public static bool IsRecipeAllowed(EntityPlayer player, Recipe recipe)
		{
			if (recipe == null)
			{
				return true;
			}

			EnsureRecipeRequirementsLoaded();
			if (RecipeRequirements.Count == 0)
			{
				return true;
			}

			string name = GetRecipeName(recipe);
			if (string.IsNullOrEmpty(name))
			{
				return true;
			}

			List<RecipeRequirement> requirements;
			if (!RecipeRequirements.TryGetValue(name, out requirements) ||
				requirements == null ||
				requirements.Count == 0)
			{
				return true;
			}

			if (player == null)
			{
				return false;
			}

			for (int i = 0; i < requirements.Count; i++)
			{
				RecipeRequirement requirement = requirements[i];
				if (requirement == null || string.IsNullOrEmpty(requirement.Profession))
				{
					continue;
				}

				int level = GetCachedProfessionLevel(player, requirement.Profession);
				if (level >= Mathf.Clamp(requirement.Level, 1, 6))
				{
					return true;
				}
			}

			return false;
		}

		private static int GetCachedProfessionLevel(EntityPlayer player, string profession)
		{
			if (player == null || string.IsNullOrEmpty(profession))
			{
				return 1;
			}

			float now = Time.realtimeSinceStartup;
			ProfessionLevelCache cache;
			if (!ProfessionLevelCaches.TryGetValue(player.entityId, out cache) || cache.Until < now)
			{
				cache = new ProfessionLevelCache();
				cache.Until = now + 0.25f;
				ProfessionLevelCaches[player.entityId] = cache;
			}

			int level;
			if (cache.Levels.TryGetValue(profession, out level))
			{
				return level;
			}

			level = GetLevelForXp(GetXp(player, profession));
			cache.Levels[profession] = level;
			return level;
		}

		private static void EnsureRecipeRequirementsLoaded()
		{
			if (recipeRequirementsLoaded)
			{
				return;
			}

			recipeRequirementsLoaded = true;
			RecipeRequirements.Clear();
			if (string.IsNullOrEmpty(modPath))
			{
				return;
			}

			string path = Path.Combine(modPath, "Config", "progression.xml");
			if (!File.Exists(path))
			{
				return;
			}

			try
			{
				XmlDocument document = new XmlDocument();
				document.Load(path);
				XmlNodeList skills = document.SelectNodes("//crafting_skill[starts-with(@name,'fp')]");
				if (skills == null)
				{
					return;
				}

				foreach (XmlNode skill in skills)
				{
					XmlAttribute nameAttribute = skill.Attributes == null ? null : skill.Attributes["name"];
					string profession = nameAttribute == null ? string.Empty : nameAttribute.Value;
					if (!ByName.ContainsKey(profession))
					{
						continue;
					}

					XmlNodeList effects = skill.SelectNodes(".//passive_effect[@name='RecipeTagUnlocked']");
					if (effects == null)
					{
						continue;
					}

					foreach (XmlNode effect in effects)
					{
						XmlAttribute tagsAttribute = effect.Attributes == null ? null : effect.Attributes["tags"];
						XmlAttribute levelAttribute = effect.Attributes == null ? null : effect.Attributes["level"];
						if (tagsAttribute == null || string.IsNullOrEmpty(tagsAttribute.Value))
						{
							continue;
						}

						int level = ParseUnlockLevel(levelAttribute == null ? string.Empty : levelAttribute.Value);
						string[] tags = tagsAttribute.Value.Split(',');
						for (int i = 0; i < tags.Length; i++)
						{
							RegisterRecipeRequirement(tags[i], profession, level);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Warning("[FP_RealisticSurvival] Could not load profession recipe locks: " + ex.Message);
				RecipeRequirements.Clear();
			}
		}

		private static int ParseUnlockLevel(string raw)
		{
			if (string.IsNullOrEmpty(raw))
			{
				return 1;
			}

			string[] parts = raw.Split(',');
			int level;
			if (int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out level))
			{
				return Mathf.Clamp(level, 1, 6);
			}

			return 1;
		}

		private static void RegisterRecipeRequirement(string rawName, string profession, int level)
		{
			string name = NormalizeRecipeName(rawName);
			if (string.IsNullOrEmpty(name))
			{
				return;
			}

			AddRecipeRequirement(name, profession, level);
			const string variantSuffix = ":varianthelper";
			if (name.EndsWith(variantSuffix, StringComparison.OrdinalIgnoreCase))
			{
				AddRecipeRequirement(name.Substring(0, name.Length - variantSuffix.Length), profession, level);
			}
			else
			{
				AddRecipeRequirement(name + ":VariantHelper", profession, level);
			}
		}

		private static void AddRecipeRequirement(string recipeName, string profession, int level)
		{
			string key = NormalizeRecipeName(recipeName);
			if (string.IsNullOrEmpty(key))
			{
				return;
			}

			List<RecipeRequirement> requirements;
			if (!RecipeRequirements.TryGetValue(key, out requirements))
			{
				requirements = new List<RecipeRequirement>();
				RecipeRequirements[key] = requirements;
			}

			for (int i = 0; i < requirements.Count; i++)
			{
				RecipeRequirement existing = requirements[i];
				if (existing != null &&
					existing.Profession.Equals(profession, StringComparison.OrdinalIgnoreCase))
				{
					existing.Level = Mathf.Min(existing.Level, Mathf.Clamp(level, 1, 6));
					return;
				}
			}

			requirements.Add(new RecipeRequirement
			{
				Profession = profession,
				Level = Mathf.Clamp(level, 1, 6)
			});
		}

		private static string GetRecipeName(Recipe recipe)
		{
			try
			{
				return NormalizeRecipeName(recipe.GetName());
			}
			catch
			{
				return string.Empty;
			}
		}

		private static string NormalizeRecipeName(string name)
		{
			return (name ?? string.Empty).Trim().ToLowerInvariant();
		}

		public static void AddXp(EntityPlayer player, string profession, float baseAmount, string source)
		{
			ApplyXp(player, profession, baseAmount, source, false, true);
		}

		private static void AddLocalXpPreview(EntityPlayer player, string profession, float baseAmount, string source)
		{
			ApplyXp(player, profession, baseAmount, source, true, false);
		}

		private static void ApplyXp(
			EntityPlayer player,
			string profession,
			float baseAmount,
			string source,
			bool allowRemote,
			bool synchronize)
		{
			if (player == null ||
				player.world == null ||
				(player.world.IsRemote() && !allowRemote) ||
				player.Buffs == null ||
				player.Progression == null ||
				baseAmount <= 0f ||
				!ByName.ContainsKey(profession))
			{
				return;
			}

			float globalMultiplier = Mathf.Max(0f, GamePrefs.GetInt(EnumGamePrefs.XPMultiplier) / 100f);
			float legacyXpMultiplier = GetLegacyXpMultiplier(player);
			float professionBaseScale = GetProfessionXpScale(profession);
			float awarded = baseAmount *
				professionBaseScale *
				globalMultiplier *
				legacyXpMultiplier;
			if (awarded <= 0f)
			{
				return;
			}

			string cvar = GetXpCVar(profession);
			player.Buffs.TrackCustomVar(cvar, true);
			float oldXp = Mathf.Max(0f, player.Buffs.GetCustomVar(cvar));
			float newXp = Mathf.Min(LevelThresholds[LevelThresholds.Length - 1], oldXp + awarded);
			int oldLevel = GetLevelForXp(oldXp);
			int newLevel = GetLevelForXp(newXp);

			player.Buffs.SetCustomVar(cvar, newXp, synchronize, CVarOperation.set);
			SetProfessionLevel(player, profession, newLevel);

			if (newLevel > oldLevel)
			{
				PlayProfessionLevelUpSound(player);
				Log.Out(
					"[FP_RealisticSurvival] Player " + player.entityId +
					" reached " + profession + " level " + newLevel +
					" from " + source + ".");
			}
		}

		private static float GetProfessionXpScale(string profession)
		{
			float scale;
			return !string.IsNullOrEmpty(profession) &&
				ProfessionXpScales.TryGetValue(profession, out scale)
					? Mathf.Max(0f, scale)
					: 0.4f;
		}

		private static void PlayProfessionLevelUpSound(EntityPlayer player)
		{
			try
			{
				if (player == null || player.Buffs == null)
				{
					return;
				}

				player.Buffs.AddBuff("buffFPProfessionLevelUpSound", player.entityId, true, false, 0.35f);
			}
			catch (Exception ex)
			{
				Log.Warning("[FP_RealisticSurvival] Could not play profession level-up sound: " + ex.Message);
			}
		}

		private static void ClearVanillaDeathPenalty(EntityPlayer player)
		{
			try
			{
				if (player == null || player.Buffs == null)
				{
					return;
				}

				player.Buffs.SetCustomVar("_expdeficit", 0f, true, CVarOperation.set);
				player.Buffs.SetCustomVar("$NearDeathTraumaCounter", 0f, true, CVarOperation.set);
				player.Buffs.SetCustomVar("$NearDeathTraumaEffect", 0f, true, CVarOperation.set);
				player.Buffs.SetCustomVar("$NearDeathRegen", 0f, true, CVarOperation.set);
				player.Buffs.RemoveBuff("buffNearDeathTrauma", player.entityId, true);
				player.Buffs.RemoveBuff("buffNearDeathTraumaTrigger", player.entityId, true);
				player.Buffs.RemoveBuff("buffNearDeathRegen", player.entityId, true);
				player.Buffs.RemoveBuff("buffNearDeathProtection", player.entityId, true);
				player.Buffs.RemoveBuff("buffNewbieCoat", player.entityId, true);
			}
			catch (Exception ex)
			{
				Log.Warning("[FP_RealisticSurvival] Could not clear vanilla death penalty state: " + ex.Message);
			}
		}

		public static float ComputeHarvestXp(ItemStack stack, string heldName, string harvestedName)
		{
			return ComputeHarvestXp(stack, heldName, harvestedName, string.Empty);
		}

		public static float ComputeHarvestXp(
			ItemStack stack,
			string heldName,
			string harvestedName,
			string blockName)
		{
			if (stack == null || stack.IsEmpty())
			{
				return 0f;
			}

			string held = (heldName ?? string.Empty).ToLowerInvariant();
			string harvested = (harvestedName ?? string.Empty).ToLowerInvariant();
			string block = (blockName ?? string.Empty).ToLowerInvariant();
			float count = Mathf.Max(1f, stack.count);
			float economic = GetItemEconomicValue(stack.itemValue);
			string profession = ClassifyHarvest(held, harvested, block);
			float scale = 0.35f;
			if (profession == "fpLumberjack")
			{
				scale = 0.55f;
				if (IsTreeBlock(block))
				{
					scale *= 1.65f;
				}
				if (IsLumberjackTool(held))
				{
					scale *= held.Contains("chainsaw") ? 1.65f : 1.35f;
				}
			}
			else if (profession == "fpMiner")
			{
				scale = 0.7f;
				bool soil = IsSoilHarvest(harvested, block);
				if (soil && held.Contains("shovel"))
				{
					scale *= 1.65f;
				}
				else if (!soil && IsMiningTool(held) && !held.Contains("shovel"))
				{
					scale *= held.Contains("auger") ? 1.55f : 1.35f;
				}
			}
			else if (profession == "fpMechanic")
			{
				scale = 0.9f;
				if (IsSalvageTool(held))
				{
					scale *= held.Contains("impactdriver") ? 1.45f : 1.25f;
				}
			}
			else if (profession == "fpFarmer")
			{
				scale = 2.5f;
			}

			float valuePart = Mathf.Sqrt(Mathf.Max(0f, economic)) * 0.1f;
			float amount = count * scale + valuePart;
			return Mathf.Clamp(amount, 1f, 180f);
		}

		public static HarvestAwardContext CaptureHarvestAward(ItemActionData actionData, ItemValue itemValue)
		{
			EntityPlayer player = GetActionPlayer(actionData);
			if (player == null || player.world == null || itemValue.type == 0)
			{
				return null;
			}

			string itemName = GetItemName(itemValue);
			if (string.IsNullOrEmpty(itemName))
			{
				return null;
			}

			HarvestAwardContext context = CaptureBlockHarvestAward(
				player,
				GetActionBlockName(actionData),
				GetActionHeldName(actionData));
			context.TargetItemName = itemName;
			return context;
		}

		public static HarvestAwardContext CaptureBlockHarvestAward(
			EntityPlayer player,
			string blockName,
			string heldName)
		{
			if (player == null || player.world == null)
			{
				return null;
			}

			HarvestAwardContext context = new HarvestAwardContext();
			context.Player = player;
			context.BlockName = blockName ?? string.Empty;
			context.HeldName = heldName ?? string.Empty;
			context.CreatedAt = Time.realtimeSinceStartup;
			SnapshotPlayerItemCounts(player, context.BeforeCounts);
			return context;
		}

		public static void FinishHarvestAward(HarvestAwardContext context, string source)
		{
			if (context == null ||
				context.Player == null ||
				context.Player.world == null ||
				Time.realtimeSinceStartup - context.CreatedAt > 3f)
			{
				return;
			}

			Dictionary<string, int> afterCounts =
				new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			SnapshotPlayerItemCounts(context.Player, afterCounts);

			if (!string.IsNullOrEmpty(context.TargetItemName))
			{
				AwardHarvestDelta(context, context.TargetItemName, GetCountDelta(context, afterCounts, context.TargetItemName), source);
				return;
			}

			foreach (KeyValuePair<string, int> entry in afterCounts)
			{
				int delta = GetCountDelta(context, afterCounts, entry.Key);
				if (delta > 0)
				{
					AwardHarvestDelta(context, entry.Key, delta, source);
				}
			}
		}

		private static void AwardHarvestDelta(
			HarvestAwardContext context,
			string itemName,
			int count,
			string source)
		{
			if (count <= 0 || string.IsNullOrEmpty(itemName))
			{
				return;
			}

			string profession = ClassifyHarvest(context.HeldName, itemName, context.BlockName);
			if (string.IsNullOrEmpty(profession) || !IsLikelyHarvestGain(itemName, profession))
			{
				return;
			}

			ItemValue itemValue = ItemClass.GetItem(itemName, false);
			if (itemValue.type == 0)
			{
				return;
			}

			ItemStack stack = new ItemStack(itemValue, count);
			float amount = ComputeHarvestXp(stack, context.HeldName, itemName, context.BlockName);
			if (TryReserveItemGainXp(context.Player, profession, itemName, count, source))
			{
				AwardXp(context.Player, profession, amount, source);
			}
		}

		private static int GetCountDelta(
			HarvestAwardContext context,
			Dictionary<string, int> afterCounts,
			string itemName)
		{
			int before;
			int after;
			context.BeforeCounts.TryGetValue(itemName, out before);
			afterCounts.TryGetValue(itemName, out after);
			return Mathf.Max(0, after - before);
		}

		private static EntityPlayer GetActionPlayer(ItemActionData actionData)
		{
			try
			{
				return actionData == null || actionData.invData == null
					? null
					: actionData.invData.holdingEntity as EntityPlayer;
			}
			catch
			{
				return null;
			}
		}

		private static string GetActionHeldName(ItemActionData actionData)
		{
			try
			{
				return actionData == null || actionData.invData == null
					? string.Empty
					: GetItemName(actionData.invData.itemValue);
			}
			catch
			{
				return string.Empty;
			}
		}

		private static string GetActionBlockName(ItemActionData actionData)
		{
			try
			{
				if (actionData == null ||
					actionData.attackDetails == null ||
					actionData.attackDetails.blockBeingDamaged.Block == null)
				{
					return string.Empty;
				}

				return actionData.attackDetails.blockBeingDamaged.Block.GetBlockName();
			}
			catch
			{
				return string.Empty;
			}
		}

		private static void SnapshotPlayerItemCounts(
			EntityPlayer player,
			Dictionary<string, int> counts)
		{
			if (player == null || counts == null)
			{
				return;
			}

			try
			{
				if (player.inventory != null)
				{
					AddItemCounts(counts, player.inventory.GetSlots());
				}

				if (player.bag != null)
				{
					AddItemCounts(counts, player.bag.GetSlots());
				}
			}
			catch
			{
			}
		}

		private static void AddItemCounts(Dictionary<string, int> counts, ItemStack[] stacks)
		{
			if (stacks == null)
			{
				return;
			}

			for (int i = 0; i < stacks.Length; i++)
			{
				ItemStack stack = stacks[i];
				if (stack == null || stack.IsEmpty())
				{
					continue;
				}

				string name = GetItemName(stack.itemValue);
				if (string.IsNullOrEmpty(name))
				{
					continue;
				}

				int current;
				counts.TryGetValue(name, out current);
				counts[name] = current + Mathf.Max(1, stack.count);
			}
		}

		public static void AwardCollectedItemXp(EntityPlayer player, ItemStack stack, string source)
		{
			if (player == null || player.world == null || stack == null || stack.IsEmpty())
			{
				return;
			}

			string itemName = GetItemName(stack.itemValue);
			if (string.IsNullOrEmpty(itemName))
			{
				return;
			}

			int lootCount;
			if (TryConsumeLootItem(player, stack, out lootCount))
			{
				float lootAmount = ComputeItemValueXp(stack.itemValue, lootCount, 1.5f, 0.11f, 180f);
				if (TryReserveItemGainXp(player, "fpLooter", itemName, lootCount, "looting"))
				{
					AwardXp(player, "fpLooter", lootAmount, "looting");
				}
				return;
			}

			if (IsInLootContext(player))
			{
				return;
			}

			bool isItemNotification = string.Equals(source, "item gain", StringComparison.OrdinalIgnoreCase);
			bool isHarvestNotification = string.Equals(source, "harvesting", StringComparison.OrdinalIgnoreCase);
			if ((!isItemNotification || !IsInHarvestContext(player)) && !isHarvestNotification)
			{
				return;
			}

			string held = player.inventory == null
				? string.Empty
				: GetItemName(player.inventory.holdingItemItemValue);
			string blockName = GetRecentHarvestBlockName(player);
			string profession = ClassifyHarvest(held, itemName, blockName);
			if (string.IsNullOrEmpty(profession) || !IsLikelyHarvestGain(itemName, profession))
			{
				return;
			}

			float amount = ComputeHarvestXp(stack, held, itemName, blockName);
			if (TryReserveItemGainXp(player, profession, itemName, stack.count, source))
			{
				AwardXp(player, profession, amount, source);
			}
		}

		public static void MarkLootContext(EntityPlayer player, float seconds)
		{
			MarkLootContext(player, null, seconds);
		}

		public static void MarkLootContext(EntityPlayer player, ITileEntityLootable lootable, float seconds)
		{
			if (player == null)
			{
				return;
			}

			float until = Time.realtimeSinceStartup + Mathf.Max(0.25f, seconds);
			LootContext existing;
			bool hasExisting = LootContexts.TryGetValue(player.entityId, out existing);
			if (lootable == null && hasExisting && existing.HasSnapshot)
			{
				existing.Until = Mathf.Max(existing.Until, until);
				return;
			}

			LootContext context = new LootContext();
			context.Until = until;
			SnapshotLootItems(lootable, context);
			if (!context.HasSnapshot && hasExisting && existing.HasSnapshot)
			{
				existing.Until = Mathf.Max(existing.Until, until);
				return;
			}

			LootContexts[player.entityId] = context;
		}

		public static void ClearLootContext(EntityPlayer player)
		{
			if (player == null)
			{
				return;
			}

			LootContexts.Remove(player.entityId);
		}

		public static void RecordHarvestContext(EntityPlayer player, string blockName)
		{
			if (player == null)
			{
				return;
			}

			HarvestContext context = new HarvestContext();
			context.BlockName = blockName ?? string.Empty;
			context.Until = Time.realtimeSinceStartup + 1.25f;
			LastHarvestContexts[player.entityId] = context;
		}

		private static bool IsInLootContext(EntityPlayer player)
		{
			LootContext context;
			return player != null &&
				LootContexts.TryGetValue(player.entityId, out context) &&
				context.Until >= Time.realtimeSinceStartup;
		}

		private static bool TryConsumeLootItem(EntityPlayer player, ItemStack stack, out int count)
		{
			count = 0;
			if (player == null || stack == null || stack.IsEmpty())
			{
				return false;
			}

			LootContext context;
			if (!LootContexts.TryGetValue(player.entityId, out context) ||
				context.Until < Time.realtimeSinceStartup ||
				!context.HasSnapshot)
			{
				return false;
			}

			string key = GetLootItemKey(stack.itemValue);
			int remaining;
			if (string.IsNullOrEmpty(key) ||
				!context.RemainingItems.TryGetValue(key, out remaining) ||
				remaining <= 0)
			{
				return false;
			}

			count = Mathf.Min(Mathf.Max(1, stack.count), remaining);
			context.RemainingItems[key] = remaining - count;
			return count > 0;
		}

		private static void SnapshotLootItems(ITileEntityLootable lootable, LootContext context)
		{
			if (lootable == null || context == null)
			{
				return;
			}

			try
			{
				if (GetLootableBool(lootable, "bPlayerBackpack") ||
					GetLootableBool(lootable, "bPlayerStorage") ||
					GetLootableBool(lootable, "bWasTouched"))
				{
					return;
				}
			}
			catch
			{
				return;
			}

			ItemStack[] stacks = null;
			try
			{
				stacks = lootable.items;
			}
			catch
			{
				stacks = null;
			}

			if (stacks == null)
			{
				return;
			}

			for (int i = 0; i < stacks.Length; i++)
			{
				ItemStack stack = stacks[i];
				if (stack == null || stack.IsEmpty())
				{
					continue;
				}

				string key = GetLootItemKey(stack.itemValue);
				if (string.IsNullOrEmpty(key))
				{
					continue;
				}

				int current;
				context.RemainingItems.TryGetValue(key, out current);
				context.RemainingItems[key] = current + Mathf.Max(1, stack.count);
			}

			context.HasSnapshot = context.RemainingItems.Count > 0;
		}

		private static bool GetLootableBool(ITileEntityLootable lootable, string memberName)
		{
			if (lootable == null || string.IsNullOrEmpty(memberName))
			{
				return false;
			}

			try
			{
				Type type = lootable.GetType();
				FieldInfo field = AccessTools.Field(type, memberName);
				if (field != null && field.FieldType == typeof(bool))
				{
					return (bool)field.GetValue(lootable);
				}

				PropertyInfo property = AccessTools.Property(type, memberName);
				if (property != null && property.PropertyType == typeof(bool))
				{
					return (bool)property.GetValue(lootable, null);
				}
			}
			catch
			{
			}

			return false;
		}

		private static string GetLootItemKey(ItemValue itemValue)
		{
			string name = GetItemName(itemValue);
			if (!string.IsNullOrEmpty(name))
			{
				return name.ToLowerInvariant();
			}

			try
			{
				return itemValue.GetItemId().ToString(CultureInfo.InvariantCulture);
			}
			catch
			{
				return string.Empty;
			}
		}

		private static bool IsInHarvestContext(EntityPlayer player)
		{
			HarvestContext context;
			return player != null &&
				LastHarvestContexts.TryGetValue(player.entityId, out context) &&
				context.Until >= Time.realtimeSinceStartup;
		}

		private static string GetRecentHarvestBlockName(EntityPlayer player)
		{
			if (player == null)
			{
				return string.Empty;
			}

			HarvestContext context;
			if (LastHarvestContexts.TryGetValue(player.entityId, out context) &&
				context.Until >= Time.realtimeSinceStartup)
			{
				return context.BlockName ?? string.Empty;
			}

			return string.Empty;
		}

		private static bool TryReserveItemGainXp(
			EntityPlayer player,
			string profession,
			string itemName,
			int count,
			string source)
		{
			if (player == null)
			{
				return false;
			}

			string key =
				player.entityId.ToString(CultureInfo.InvariantCulture) + "|" +
				profession + "|" +
				(itemName ?? string.Empty).ToLowerInvariant() + "|" +
				Mathf.Max(1, count).ToString(CultureInfo.InvariantCulture);
			float now = Time.realtimeSinceStartup;
			float until;
			if (RecentItemGainXpAwards.TryGetValue(key, out until) && until >= now)
			{
				return false;
			}

			RecentItemGainXpAwards[key] = now + 0.2f;
			if (RecentItemGainXpAwards.Count > 256)
			{
				RecentItemGainXpAwards.Clear();
			}

			return true;
		}

		public static float ComputeCraftXp(ItemValue itemValue, int count, Recipe recipe)
		{
			return ComputeCraftXp(itemValue, count, recipe, 0f);
		}

		public static int GetRecipeOutputCount(Recipe recipe, int fallback)
		{
			int safeFallback = Mathf.Max(1, fallback);
			if (recipe == null)
			{
				return safeFallback;
			}

			int outputCount = GetIntMember(recipe, "count");
			return outputCount > 0 ? outputCount : safeFallback;
		}

		public static float ComputeCraftXp(ItemValue itemValue, int count, Recipe recipe, float extraComplexity)
		{
			int safeCount = Mathf.Max(1, count);
			float economic = GetItemEconomicValue(itemValue);
			float quality = Mathf.Clamp(GetItemQuality(itemValue), 1, 6);
			float recipeComplexity = Mathf.Max(0f, extraComplexity);
			if (recipe != null)
			{
				recipeComplexity += Mathf.Max(0f, GetIntMember(recipe, "craftExpGain"));
				recipeComplexity += Mathf.Max(0f, GetIntMember(recipe, "unlockExpGain") * 0.25f);
				recipeComplexity += Mathf.Max(0f, GetFloatMember(recipe, "craftingTime") * 1.5f);
				recipeComplexity += Mathf.Max(0f, GetIntMember(recipe, "count") * 2f);
				recipeComplexity += EstimateIngredientComplexity(recipe);
			}

			float qualityMultiplier = 0.8f + quality * 0.24f;
			float complexity = Mathf.Max(economic, recipeComplexity);
			float amount = (3f + Mathf.Sqrt(Mathf.Max(1f, complexity)) * 0.85f) * safeCount * qualityMultiplier;
			return Mathf.Clamp(amount, 2f * safeCount, 600f);
		}

		public static bool TryReserveCraftXp(EntityPlayer player, ItemValue itemValue)
		{
			if (player == null)
			{
				return false;
			}

			string itemName = GetItemName(itemValue);
			if (string.IsNullOrEmpty(itemName))
			{
				itemName = itemValue.GetItemId().ToString(CultureInfo.InvariantCulture);
			}

			string key = player.entityId.ToString(CultureInfo.InvariantCulture) + "|" + itemName;
			float now = Time.realtimeSinceStartup;
			float until;
			if (RecentCraftXpAwards.TryGetValue(key, out until) && until >= now)
			{
				return false;
			}

			RecentCraftXpAwards[key] = now + 0.35f;
			if (RecentCraftXpAwards.Count > 128)
			{
				RecentCraftXpAwards.Clear();
			}

			return true;
		}

		public static float ComputeItemValueXp(ItemValue itemValue, int count, float baseAmount, float valueScale, float maxAmount)
		{
			int safeCount = Mathf.Max(1, count);
			float economic = GetItemEconomicValue(itemValue);
			float quality = Mathf.Clamp(GetItemQuality(itemValue), 1, 6);
			float qualityMultiplier = 0.85f + quality * 0.15f;
			float amount = (baseAmount + Mathf.Sqrt(Mathf.Max(0f, economic)) * valueScale) * safeCount * qualityMultiplier;
			return Mathf.Clamp(amount, baseAmount, maxAmount);
		}

		public static int GetItemQuality(ItemValue itemValue)
		{
			try
			{
				return Mathf.Clamp((int)itemValue.Quality, 1, 6);
			}
			catch
			{
				return 1;
			}
		}

		private static float GetItemEconomicValue(ItemValue itemValue)
		{
			try
			{
				ItemClass itemClass = itemValue.ItemClass;
				return itemClass == null ? 0f : Mathf.Max(0f, itemClass.EconomicValue);
			}
			catch
			{
				return 0f;
			}
		}

		private static float EstimateIngredientComplexity(Recipe recipe)
		{
			try
			{
				FieldInfo field = AccessTools.Field(typeof(Recipe), "ingredients");
				IEnumerable ingredients = field == null ? null : field.GetValue(recipe) as IEnumerable;
				if (ingredients == null)
				{
					return 0f;
				}

				float total = 0f;
				foreach (object ingredient in ingredients)
				{
					if (ingredient == null)
					{
						continue;
					}

					float count = Mathf.Max(1f, GetFloatMember(ingredient, "count"));
					if (count <= 1f)
					{
						count = Mathf.Max(1f, GetFloatMember(ingredient, "Count"));
					}

					total += count * 1.5f;
				}

				return total;
			}
			catch
			{
				return 0f;
			}
		}

		private static int GetIntMember(object instance, string name)
		{
			return Mathf.RoundToInt(GetFloatMember(instance, name));
		}

		private static float GetFloatMember(object instance, string name)
		{
			try
			{
				if (instance == null || string.IsNullOrEmpty(name))
				{
					return 0f;
				}

				Type type = instance.GetType();
				FieldInfo field = AccessTools.Field(type, name);
				if (field != null)
				{
					object value = field.GetValue(instance);
					return value == null ? 0f : Convert.ToSingle(value, CultureInfo.InvariantCulture);
				}

				PropertyInfo property = AccessTools.Property(type, name);
				if (property != null)
				{
					object value = property.GetValue(instance, null);
					return value == null ? 0f : Convert.ToSingle(value, CultureInfo.InvariantCulture);
				}
			}
			catch
			{
			}

			return 0f;
		}

		private static void RequestServerXp(
			EntityPlayer player,
			string profession,
			float baseAmount,
			string source)
		{
			if (GameManager.Instance == null)
			{
				return;
			}

			int scaledAmount = Mathf.Max(1, Mathf.RoundToInt(baseAmount * RemoteXpScale));
			string requestKey =
				player.entityId.ToString(CultureInfo.InvariantCulture) + "|" +
				profession + "|" +
				scaledAmount.ToString(CultureInfo.InvariantCulture) + "|" +
				SanitizeXpSource(source);
			int frame;
			if (RemoteXpRequestsThisFrame.TryGetValue(requestKey, out frame) &&
				frame == Time.frameCount)
			{
				return;
			}

			RemoteXpRequestsThisFrame[requestKey] = Time.frameCount;
			if (RemoteXpRequestsThisFrame.Count > 128)
			{
				RemoteXpRequestsThisFrame.Clear();
			}

			GameManager.Instance.AddExpServer(
				player.entityId,
				RemoteXpReasonPrefix + profession + "|" + SanitizeXpSource(source),
				scaledAmount);
		}

		private static string SanitizeXpSource(string source)
		{
			if (string.IsNullOrEmpty(source))
			{
				return "remote";
			}

			return source.Replace("|", " ").Replace("\r", " ").Replace("\n", " ");
		}

		public static void ResetPlayer(EntityPlayer player)
		{
			if (player == null || player.Buffs == null || player.Progression == null)
			{
				return;
			}

			if (HasProfessionResetProtection(player))
			{
				ClearVanillaDeathPenalty(player);
				player.Progression.SkillPoints = 0;
				Log.Out("[FP_RealisticSurvival] Player " + player.entityId + " kept profession progress after death.");
				return;
			}

			for (int i = 0; i < Definitions.Length; i++)
			{
				string profession = Definitions[i].Name;
				player.Buffs.SetCustomVar(GetXpCVar(profession), 0f, true, CVarOperation.set);
				SetProfessionLevel(player, profession, 1);
			}

			player.Progression.SkillPoints = 0;
			ClearVanillaDeathPenalty(player);
		}

		public static void CreditTraderSaleDukes(EntityPlayer player, int amount)
		{
			if (player == null ||
				player.world == null ||
				player.world.IsRemote() ||
				amount <= 0 ||
				!QuestEventManager.HasInstance)
			{
				return;
			}

			int frame = Time.frameCount;
			if (frame == lastTraderSaleCreditFrame && amount == lastTraderSaleCreditAmount)
			{
				return;
			}

			lastTraderSaleCreditFrame = frame;
			lastTraderSaleCreditAmount = amount;
			QuestEventManager.Current.ChallengeAwardCredited(TraderSaleChallengeStat, amount);
		}

		public static bool IsTraderSaleXp(string cvarName)
		{
			return string.Equals(cvarName, TraderSaleXpCVar, StringComparison.Ordinal);
		}

		public static void ResetActiveTraderSaleObjectives()
		{
			if (!QuestEventManager.HasInstance ||
				ChallengeAwardCreditField == null ||
				ChallengeStatField == null ||
				ChallengeCurrentProperty == null ||
				ChallengeCompleteProperty == null)
			{
				return;
			}

			Delegate handlers = ChallengeAwardCreditField.GetValue(QuestEventManager.Current) as Delegate;
			if (handlers == null)
			{
				return;
			}

			foreach (Delegate handler in handlers.GetInvocationList())
			{
				ChallengeObjectiveChallengeStatAwarded objective =
					handler.Target as ChallengeObjectiveChallengeStatAwarded;
				if (objective == null ||
					!string.Equals(
						ChallengeStatField.GetValue(objective) as string,
						TraderSaleChallengeStat,
						StringComparison.Ordinal))
				{
					continue;
				}

				ChallengeCurrentProperty.SetValue(objective, 0, null);
				ChallengeCompleteProperty.SetValue(objective, false, null);
			}
		}

		public static bool HasProfessionResetProtection(EntityPlayer player)
		{
			return player != null &&
				player.Buffs != null &&
				player.Buffs.GetCustomVar(NoProfessionResetCVar) >= 1f;
		}

		public static void EnableProfessionResetProtection(EntityPlayer player)
		{
			if (player == null || player.Buffs == null)
			{
				return;
			}

			player.Buffs.TrackCustomVar(NoProfessionResetCVar, true);
			player.Buffs.SetCustomVar(NoProfessionResetCVar, 1f, true, CVarOperation.set);
		}

		public static void AwardDukeNoteMerchantXp(EntityPlayer player)
		{
			if (player == null || player.Buffs == null)
			{
				return;
			}

			player.Buffs.TrackCustomVar(DukeNoteMerchantXpCVar, true);
			if (player.Buffs.GetCustomVar(DukeNoteMerchantXpCVar) >= 1f)
			{
				return;
			}

			player.Buffs.SetCustomVar(DukeNoteMerchantXpCVar, 1f, true, CVarOperation.set);
			AwardXp(player, "fpMerchant", 250f, "starter trader note");
		}

		public static float GetXp(EntityPlayer player, string profession)
		{
			return player == null || player.Buffs == null
				? 0f
				: Mathf.Max(0f, player.Buffs.GetCustomVar(GetXpCVar(profession)));
		}

		public static int GetLevelForXp(float xp)
		{
			for (int i = LevelThresholds.Length - 1; i >= 0; i--)
			{
				if (xp >= LevelThresholds[i])
				{
					return i + 1;
				}
			}

			return 1;
		}

		public static float GetProgressToNextLevel(EntityPlayer player, string profession)
		{
			float xp = GetXp(player, profession);
			int level = GetLevelForXp(xp);
			if (level >= LevelThresholds.Length)
			{
				return 1f;
			}

			float start = LevelThresholds[level - 1];
			float end = LevelThresholds[level];
			return Mathf.Clamp01((xp - start) / Mathf.Max(1f, end - start));
		}

		public static void AwardCraftingXp(EntityPlayer player, ItemValue itemValue, int count, Recipe recipe, float extraComplexity, string source)
		{
			if (player == null || itemValue.type == 0)
			{
				return;
			}

			if (!TryReserveCraftXp(player, itemValue))
			{
				return;
			}

			string profession = ClassifyCraftedItem(itemValue) == "fpCook" ? "fpCook" : "fpEngineer";
			float amount = ComputeCraftXp(itemValue, Mathf.Max(1, count), recipe, extraComplexity);
			AwardXp(player, profession, amount, source);
		}

		public static bool IsProfession(string name)
		{
			return !string.IsNullOrEmpty(name) && ByName.ContainsKey(name);
		}

		public static string ClassifyCombatItem(ItemValue itemValue)
		{
			string name = GetItemName(itemValue).ToLowerInvariant();
			if (name.Length == 0)
			{
				return string.Empty;
			}

			if (name.Contains("smg5")) return "fpSmg";
			if (name.StartsWith("gunhandgun")) return "fpGunslinger";
			if (name.StartsWith("gunmg")) return "fpRifleman";
			if (name.StartsWith("gunrifle")) return "fpSharpshooter";
			if (name.StartsWith("gunshotgun")) return "fpShotgunner";
			if (name.Contains("crossbow")) return "fpCrossbowman";
			if (name.StartsWith("gunbow")) return "fpHunter";
			if (name.Contains("blade") || name.Contains("knife") || name.Contains("machete")) return "fpAssassin";
			if (name.Contains("knuckle")) return "fpBrawler";
			if (name.Contains("sledge")) return "fpCrusher";
			if (name.Contains("club")) return "fpClubs";
			if (name.Contains("spear")) return "fpSpearman";
			if (name.Contains("baton")) return "fpBaton";
			if (name.Contains("explosive") || name.Contains("rocket") || name.Contains("grenade") ||
				name.Contains("pipebomb") || name.Contains("dynamite") || name.StartsWith("mine"))
			{
				return "fpDemolition";
			}

			if (name.Contains("junk") || name.Contains("robotic") || name.Contains("turret"))
			{
				return "fpEngineer";
			}

			return string.Empty;
		}

		public static string ClassifyHarvest(string heldName, string harvestedName)
		{
			return ClassifyHarvest(heldName, harvestedName, string.Empty);
		}

		public static string ClassifyHarvest(string heldName, string harvestedName, string blockName)
		{
			string held = (heldName ?? string.Empty).ToLowerInvariant();
			string harvested = (harvestedName ?? string.Empty).ToLowerInvariant();
			string block = (blockName ?? string.Empty).ToLowerInvariant();

			if (IsFarmerHarvestItem(harvested) || IsFarmerHarvestBlock(block))
			{
				return "fpFarmer";
			}

			if (IsTreeBlock(block) && IsWoodHarvestItem(harvested))
			{
				return "fpLumberjack";
			}

			if (IsSalvageTool(held) && IsMechanicHarvestItem(harvested))
			{
				return "fpMechanic";
			}

			if (IsMiningHarvestBlock(block) || IsMiningHarvestItem(harvested))
			{
				return "fpMiner";
			}

			if (IsMechanicHarvestItem(harvested))
			{
				return "fpMechanic";
			}

			return string.Empty;
		}

		private static bool IsLikelyHarvestGain(string itemName, string profession)
		{
			string item = (itemName ?? string.Empty).ToLowerInvariant();
			if (profession == "fpLumberjack")
			{
				return IsWoodHarvestItem(item);
			}

			if (profession == "fpMiner")
			{
				return IsMiningHarvestItem(item);
			}

			if (profession == "fpMechanic")
			{
				return IsMechanicHarvestItem(item);
			}

			if (profession == "fpFarmer")
			{
				return IsFarmerHarvestItem(item);
			}

			return false;
		}

		private static bool IsFarmerHarvestItem(string item)
		{
			item = (item ?? string.Empty).ToLowerInvariant();
			return item.Contains("crop") || item.Contains("seed") ||
				item.Contains("corn") || item.Contains("potato") ||
				item.Contains("yucca") || item.Contains("cotton") ||
				item.Contains("goldenrod") || item.Contains("chrysanthemum") ||
				item.Contains("mushroom") || item.Contains("pumpkin") ||
				item.Contains("blueberr") || item.Contains("aloe") ||
				item.Contains("hop") || item.Contains("coffee") ||
				item.Contains("fiber") || item.Contains("fibers") ||
				item.Contains("plant");
		}

		private static bool IsFarmerHarvestBlock(string blockName)
		{
			string block = (blockName ?? string.Empty).ToLowerInvariant();
			return block.Contains("crop") || block.Contains("planted") ||
				block.Contains("plant") || block.Contains("grass") ||
				block.Contains("cotton") || block.Contains("goldenrod") ||
				block.Contains("chrysanthemum") || block.Contains("aloe") ||
				block.Contains("mushroom") || block.Contains("yucca") ||
				block.Contains("corn") || block.Contains("potato") ||
				block.Contains("pumpkin") || block.Contains("blueberr");
		}

		private static bool IsWoodHarvestItem(string item)
		{
			item = (item ?? string.Empty).ToLowerInvariant();
			return item.Contains("wood") || item.Contains("plank") || item.Contains("log");
		}

		private static bool IsMiningHarvestItem(string item)
		{
			item = (item ?? string.Empty).ToLowerInvariant();
			return item.Contains("stone") || item.Contains("rock") ||
				item.Contains("ore") || item.Contains("iron") ||
				item.Contains("coal") || item.Contains("lead") ||
				item.Contains("nitrate") || item.Contains("shale") ||
				item.Contains("sand") || item.Contains("clay") ||
				item.Contains("dirt") || item.Contains("soil") ||
				item.Contains("snow") || item.Contains("cobblestone");
		}

		private static bool IsMiningHarvestBlock(string blockName)
		{
			string block = (blockName ?? string.Empty).ToLowerInvariant();
			return block.Contains("terrain") || block.Contains("ore") ||
				block.Contains("boulder") || block.Contains("rock") ||
				block.Contains("stone") || block.Contains("coal") ||
				block.Contains("lead") || block.Contains("nitrate") ||
				block.Contains("shale") || block.Contains("iron") ||
				block.Contains("sand") || block.Contains("clay") ||
				block.Contains("dirt") || block.Contains("soil") ||
				block.Contains("snow") || block.Contains("gravel");
		}

		private static bool IsMechanicHarvestItem(string item)
		{
			item = (item ?? string.Empty).ToLowerInvariant();
			return item.Contains("mechanical") || item.Contains("electric") ||
				item.Contains("scrap") || item.Contains("polymer") ||
				item.Contains("brass") || item.Contains("radiator") ||
				item.Contains("headlight") || item.Contains("engine") ||
				item.Contains("battery") || item.Contains("gas");
		}

		private static bool IsTreeBlock(string blockName)
		{
			string block = (blockName ?? string.Empty).ToLowerInvariant();
			return block.Contains("tree") || block.Contains("pine") ||
				block.Contains("oak") || block.Contains("birch") ||
				block.Contains("stump");
		}

		private static bool IsSoilHarvest(string harvestedName, string blockName)
		{
			string harvested = (harvestedName ?? string.Empty).ToLowerInvariant();
			string block = (blockName ?? string.Empty).ToLowerInvariant();
			return harvested.Contains("clay") || harvested.Contains("dirt") ||
				harvested.Contains("soil") || harvested.Contains("sand") ||
				harvested.Contains("snow") || block.Contains("terrain") ||
				block.Contains("dirt") || block.Contains("soil") ||
				block.Contains("sand") || block.Contains("snow") ||
				block.Contains("clay");
		}

		private static bool IsLumberjackTool(string heldName)
		{
			string held = (heldName ?? string.Empty).ToLowerInvariant();
			return held.Contains("axe") || held.Contains("chainsaw");
		}

		private static bool IsMiningTool(string heldName)
		{
			string held = (heldName ?? string.Empty).ToLowerInvariant();
			return held.Contains("pick") || held.Contains("auger") ||
				held.Contains("shovel");
		}

		private static bool IsSalvageTool(string heldName)
		{
			string held = (heldName ?? string.Empty).ToLowerInvariant();
			return held.Contains("wrench") || held.Contains("ratchet") ||
				held.Contains("impactdriver");
		}

		public static string ClassifyCraftedItem(ItemValue itemValue)
		{
			string combat = ClassifyCombatItem(itemValue);
			if (!string.IsNullOrEmpty(combat))
			{
				return combat;
			}

			string name = GetItemName(itemValue).ToLowerInvariant();
			if (name.Length == 0)
			{
				return string.Empty;
			}

			if (name.StartsWith("armor")) return string.Empty;
			if (name.StartsWith("food") || name.StartsWith("drink") || name.Contains("cooking")) return "fpCook";
			if (name.StartsWith("medical") || name.StartsWith("drug")) return "fpMedic";
			if (name.StartsWith("planted") || name.Contains("seed")) return "fpFarmer";
			if (name.StartsWith("vehicle") || name.Contains("engine") || name.Contains("battery")) return "fpMechanic";
			if (name.Contains("lockpick")) return "fpLocksmith";
			if (name.Contains("axe") || name.Contains("chainsaw")) return "fpLumberjack";
			if (name.Contains("pickaxe") || name.Contains("auger") || name.Contains("shovel")) return "fpMiner";
			if (name.Contains("wrench") || name.Contains("ratchet") || name.Contains("impactdriver")) return "fpMechanic";
			if (name.Contains("hammer") || name.Contains("nailgun") || name.Contains("frame") ||
				name.Contains("door") || name.Contains("ladder") || name.Contains("concrete") ||
				name.Contains("cement"))
			{
				return "fpBuilder";
			}

			if (name.StartsWith("modvehicle")) return "fpMechanic";
			if (name.StartsWith("modarmor")) return "fpEngineer";
			if (name.StartsWith("modgun") || name.StartsWith("modmelee") ||
				name.Contains("generator") || name.Contains("batterybank") ||
				name.Contains("electric") || name.Contains("workbench") ||
				name.Contains("forge") || name.Contains("chemistrystation") ||
				name.Contains("trap") || name.Contains("robotic") || name.Contains("drone"))
			{
				return "fpEngineer";
			}

			return string.Empty;
		}

		public static string GetItemName(ItemValue itemValue)
		{
			try
			{
				ItemClass itemClass = itemValue.ItemClass;
				return itemClass == null ? string.Empty : itemClass.GetItemName();
			}
			catch
			{
				return string.Empty;
			}
		}

		public static void AwardArmorXp(EntityPlayer player, int damage)
		{
			if (player == null || damage <= 0 || player.equipment == null)
			{
				return;
			}

			List<ItemValue> armor = player.equipment.GetArmor();
			int light = 0;
			int medium = 0;
			int heavy = 0;
			for (int i = 0; i < armor.Count; i++)
			{
				string name = GetItemName(armor[i]).ToLowerInvariant();
				if (name.Length == 0)
				{
					continue;
				}

				if (IsHeavyArmor(name)) heavy++;
				else if (IsMediumArmor(name)) medium++;
				else light++;
			}

			AwardArmorType(player, "fpLightArmor", damage, light);
			AwardArmorType(player, "fpMediumArmor", damage, medium);
			AwardArmorType(player, "fpHeavyArmor", damage, heavy);
		}

		private static void AwardArmorType(EntityPlayer player, string profession, int damage, int pieces)
		{
			if (pieces <= 0)
			{
				return;
			}

			float pieceScale = pieces / 4f;
			float fullSetBonus = pieces >= 4 ? 1.5f : 1f;
			AddXp(player, profession, Mathf.Max(1f, damage * pieceScale * fullSetBonus), "armor damage");
		}

		private static bool IsMediumArmor(string name)
		{
			return name.Contains("farmer") || name.Contains("biker") || name.Contains("scavenger") ||
				name.Contains("ranger") || name.Contains("commando") || name.Contains("assassin");
		}

		private static bool IsHeavyArmor(string name)
		{
			return name.Contains("miner") || name.Contains("nomad") || name.Contains("nerd") ||
				name.Contains("raider");
		}

		private static void SetProfessionLevel(EntityPlayer player, string profession, int level)
		{
			ProgressionValue value = player.Progression.GetProgressionValue(profession);
			if (value != null && value.Level != level)
			{
				value.Level = Mathf.Clamp(level, 1, 6);
				player.Progression.bProgressionStatsChanged = true;
			}
		}

		private static string GetXpCVar(string profession)
		{
			return "fp_xp_" + profession;
		}

		private static float GetLegacyXpMultiplier(EntityPlayer player)
		{
			try
			{
				float value = EffectManager.GetValue(
					PassiveEffects.PlayerExpGain,
					ItemValue.None,
					1f,
					player,
					null,
					FastTags<TagGroup.Global>.none,
					true,
					true,
					true,
					false,
					false,
					-1,
					false,
					true);
				return Mathf.Max(0f, value);
			}
			catch
			{
				return 1f;
			}
		}
	}

	[HarmonyPatch(typeof(Progression), "AddLevelExp")]
	internal static class DisableUniversalExperiencePatch
	{
		private static bool Prefix(
			Progression __instance,
			int _exp,
			string _cvarXPName,
			ref int __result)
		{
			EntityAlive parent = Traverse.Create(__instance).Field("parent").GetValue<EntityAlive>();
			EntityPlayer player = parent as EntityPlayer;
			if (player != null)
			{
				if (ProfessionManager.IsTraderSaleXp(_cvarXPName))
				{
					ProfessionManager.CreditTraderSaleDukes(player, _exp);
				}

				__result = 0;
				return false;
			}

			return true;
		}
	}

	[HarmonyPatch(typeof(GameManager), "AwardKill", new Type[] { typeof(EntityAlive), typeof(EntityAlive) })]
	internal static class ProfessionKillExperiencePatch
	{
		private static void Postfix(EntityAlive killer, EntityAlive killedEntity)
		{
			EntityPlayer player = killer as EntityPlayer;
			if (player == null || killedEntity == null || player.world == null || player.world.IsRemote())
			{
				return;
			}

			ItemValue attackingItem = killedEntity.lastDamageResponse.Source == null
				? player.inventory.holdingItemItemValue
				: killedEntity.lastDamageResponse.Source.AttackingItem;
			string profession = ProfessionManager.ClassifyCombatItem(attackingItem);
			if (!string.IsNullOrEmpty(profession))
			{
				float xp = Mathf.Clamp(100f + killedEntity.GetMaxHealth() * 0.2f, 100f, 400f);
				ProfessionManager.AddXp(player, profession, xp, "kill");
			}

			if (player.IsCrouching)
			{
				ProfessionManager.AddXp(player, "fpInfiltrator", 40f, "stealth kill");
			}
		}
	}

	[HarmonyPatch(typeof(EntityPlayer), "DamageEntity", new Type[] { typeof(DamageSource), typeof(int), typeof(bool), typeof(float) })]
	internal static class ArmorUseExperiencePatch
	{
		private static void Postfix(EntityPlayer __instance, DamageSource _damageSource, int __result)
		{
			if (__result <= 0 ||
				__instance == null ||
				__instance.world == null ||
				__instance.world.IsRemote())
			{
				return;
			}

			Entity source = __instance.world.GetEntity(_damageSource.getEntityId());
			if (source is EntityAlive && source.entityId != __instance.entityId)
			{
				ProfessionManager.AwardArmorXp(__instance, __result);
				ProfessionManager.AddXp(__instance, "fpSurvivor", Mathf.Max(1f, __result * 0.25f), "hostile damage");
			}
		}
	}

	[HarmonyPatch(typeof(EntityAlive), "AddHealth", new Type[] { typeof(int) })]
	internal static class MedicHealingExperiencePatch
	{
		private static void Prefix(EntityAlive __instance, int _v, ref int __state)
		{
			__state = __instance == null ? 0 : __instance.Health;
		}

		private static void Postfix(EntityAlive __instance, int _v, int __state)
		{
			EntityPlayer player = __instance as EntityPlayer;
			if (player == null || player.world == null || player.world.IsRemote() || _v <= 0)
			{
				return;
			}

			int healed = Mathf.Max(0, player.Health - __state);
			if (healed <= 0)
			{
				return;
			}

			ProfessionManager.AddXp(
				player,
				"fpMedic",
				Mathf.Clamp(healed * 3f, 3f, 300f),
				"healing");
		}
	}

	[HarmonyPatch(typeof(Entity), "AddUIHarvestingItem", new Type[] { typeof(ItemStack), typeof(bool) })]
	internal static class HarvestProfessionExperiencePatch
	{
		private static void Postfix(Entity __instance, ItemStack _is)
		{
			// The vanilla UI harvesting popup is also used by drop/repair flows.
			// Real harvest XP is awarded from GameUtils.collectHarvestedItem below.
		}
	}

	[HarmonyPatch(typeof(GameUtils), "collectHarvestedItem", new Type[] { typeof(ItemActionData), typeof(ItemValue), typeof(int), typeof(float), typeof(bool) })]
	internal static class HarvestedItemProfessionExperiencePatch
	{
		private static void Prefix(
			ItemActionData _actionData,
			ItemValue _iv,
			out ProfessionManager.HarvestAwardContext __state)
		{
			__state = ProfessionManager.CaptureHarvestAward(_actionData, _iv);
		}

		private static void Postfix(ProfessionManager.HarvestAwardContext __state)
		{
			ProfessionManager.FinishHarvestAward(__state, "harvesting");
		}
	}

	[HarmonyPatch(typeof(XUiC_CollectedItemList), "AddItemStack", new Type[] { typeof(ItemStack), typeof(bool) })]
	internal static class CollectedItemListProfessionExperiencePatch
	{
		private static readonly FieldInfo LocalPlayerField =
			AccessTools.Field(typeof(XUiC_CollectedItemList), "localPlayer");

		private static void Postfix(XUiC_CollectedItemList __instance, ItemStack _is)
		{
			try
			{
				EntityPlayer player = LocalPlayerField == null
					? null
					: LocalPlayerField.GetValue(__instance) as EntityPlayer;
				if (player == null && GameManager.Instance != null && GameManager.Instance.World != null)
				{
					player = GameManager.Instance.World.GetPrimaryPlayer();
				}

				ProfessionManager.AwardCollectedItemXp(player, _is, "item gain");
			}
			catch (Exception ex)
			{
				Log.Warning("[FP_RealisticSurvival] Could not award item gain profession XP: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(XUiC_LootWindow), "OnOpen")]
	internal static class LootWindowOpenProfessionContextPatch
	{
		private static readonly FieldInfo LootableField =
			AccessTools.Field(typeof(XUiC_LootWindow), "te");

		private static void Postfix(XUiC_LootWindow __instance)
		{
			World world = GameManager.Instance == null ? null : GameManager.Instance.World;
			EntityPlayer player = world == null ? null : world.GetPrimaryPlayer();
			ITileEntityLootable lootable = LootableField == null || __instance == null
				? null
				: LootableField.GetValue(__instance) as ITileEntityLootable;
			ProfessionManager.MarkLootContext(player, lootable, 300f);
		}
	}

	[HarmonyPatch(typeof(XUiC_LootWindow), "SetTileEntityChest")]
	internal static class LootWindowSetTileEntityProfessionContextPatch
	{
		private static void Prefix(string _lootContainerName, ITileEntityLootable _te)
		{
			World world = GameManager.Instance == null ? null : GameManager.Instance.World;
			EntityPlayer player = world == null ? null : world.GetPrimaryPlayer();
			ProfessionManager.MarkLootContext(player, _te, 300f);
		}
	}

	[HarmonyPatch(typeof(XUiC_LootWindow), "OnClose")]
	internal static class LootWindowCloseProfessionContextPatch
	{
		private static void Postfix()
		{
			World world = GameManager.Instance == null ? null : GameManager.Instance.World;
			EntityPlayer player = world == null ? null : world.GetPrimaryPlayer();
			ProfessionManager.ClearLootContext(player);
		}
	}

	[HarmonyPatch(typeof(EntityBuffs), "FireEvent", new Type[] { typeof(MinEventTypes), typeof(MinEventParams) })]
	internal static class ProfessionMinEventExperiencePatch
	{
		private static void Postfix(EntityBuffs __instance, MinEventTypes _eventType, MinEventParams _params)
		{
			EntityPlayer player = __instance == null ? null : __instance.parent as EntityPlayer;
			if (player == null || player.world == null || _params == null)
			{
				return;
			}

			string eventName = _eventType.ToString();
			if (eventName == "onSelfOpenLootContainer" ||
				eventName == "onSelfLootContainer")
			{
				ProfessionManager.MarkLootContext(player, 30f);
			}
			else if (eventName == "onSelfCloseLootContainer")
			{
				ProfessionManager.ClearLootContext(player);
			}
			else if (eventName == "onSelfHarvestBlock" ||
				eventName == "onSelfHarvestOther" ||
				eventName == "onSelfDamagedBlock")
			{
				string blockName = _params.BlockValue.Block == null
					? string.Empty
					: _params.BlockValue.Block.GetBlockName();
				ProfessionManager.RecordHarvestContext(player, blockName);
			}
			else if (eventName == "onSelfItemCrafted")
			{
				ProfessionManager.AwardCraftingXp(player, _params.ItemValue, 1, null, 0f, "crafting");
			}
			else if (eventName == "onSelfItemLooted")
			{
				ProfessionManager.MarkLootContext(player, 6f);
			}
			else if (eventName == "onSelfItemSold" || eventName == "onSelfItemBought")
			{
				float amount = ProfessionManager.ComputeItemValueXp(_params.ItemValue, 1, 4f, 0.18f, 140f);
				ProfessionManager.AwardXp(player, "fpMerchant", amount, "trading");
			}
			else if (eventName == "onSelfItemRepaired")
			{
				string profession = ProfessionManager.ClassifyCraftedItem(_params.ItemValue);
				if (string.IsNullOrEmpty(profession))
				{
					profession = "fpBuilder";
				}
				ProfessionManager.AwardXp(player, profession, 10f, "repairing");
			}
			else if (eventName == "onSelfItemLost" &&
				ProfessionManager.GetItemName(_params.ItemValue).Equals(
					"resourceLockPick",
					StringComparison.OrdinalIgnoreCase))
			{
				ProfessionManager.AwardXp(player, "fpLocksmith", 18f, "lockpick attempt");
			}
			else if (eventName == "onSelfPlaceBlock")
			{
				string blockName = _params.BlockValue.Block == null
					? string.Empty
					: _params.BlockValue.Block.GetBlockName().ToLowerInvariant();
				if (blockName.StartsWith("planted") || blockName.Contains("crop"))
				{
					ProfessionManager.AwardXp(player, "fpFarmer", 6f, "planting");
				}
				else
				{
					ProfessionManager.AwardXp(player, "fpBuilder", 3f, "building");
				}
			}
			else if (eventName == "onSelfUpgradedBlock")
			{
				ProfessionManager.AwardXp(player, "fpBuilder", 8f, "upgrading");
			}
			else if (eventName == "onSelfRepairBlock")
			{
				ProfessionManager.AwardXp(player, "fpBuilder", 5f, "block repair");
			}
			else if (eventName == "onSelfPrimaryActionEnd")
			{
				string itemName = ProfessionManager.GetItemName(_params.ItemValue).ToLowerInvariant();
				if (itemName.Equals("fpprofessionmemoryscroll", StringComparison.OrdinalIgnoreCase))
				{
					ProfessionManager.EnableProfessionResetProtection(player);
				}
				else if (itemName.Equals("noteduke01", StringComparison.OrdinalIgnoreCase))
				{
					ProfessionManager.AwardDukeNoteMerchantXp(player);
				}
				else if (itemName.StartsWith("medical", StringComparison.OrdinalIgnoreCase) ||
					itemName.StartsWith("drug", StringComparison.OrdinalIgnoreCase))
				{
					float amount = itemName.Equals("medicalbandage", StringComparison.OrdinalIgnoreCase)
						? 4f
						: 6f;
					ProfessionManager.AwardXp(player, "fpMedic", amount, "medical treatment");
				}
			}
		}
	}

	[HarmonyPatch(typeof(XUiC_RecipeStack), "AddItemToInventory")]
	internal static class ProfessionCraftingQueueExperiencePatch
	{
		private static readonly FieldInfo OutputItemValueField =
			AccessTools.Field(typeof(XUiC_RecipeStack), "outputItemValue");
		private static readonly FieldInfo RecipeField =
			AccessTools.Field(typeof(XUiC_RecipeStack), "recipe");

		private static void Postfix(XUiC_RecipeStack __instance, bool __result)
		{
			if (!__result || __instance == null || GameManager.Instance == null)
			{
				return;
			}

			World world = GameManager.Instance.World;
			EntityPlayer player = world == null ? null : world.GetPrimaryPlayer();
			if (player == null)
			{
				return;
			}

			object rawItemValue = OutputItemValueField == null
				? null
				: OutputItemValueField.GetValue(__instance);
			if (!(rawItemValue is ItemValue))
			{
				return;
			}

			ItemValue itemValue = (ItemValue)rawItemValue;
			Recipe recipe = RecipeField == null ? null : RecipeField.GetValue(__instance) as Recipe;
			int count = ProfessionManager.GetRecipeOutputCount(recipe, 1);
			ProfessionManager.AwardCraftingXp(player, itemValue, count, recipe, 0f, "crafting");
		}
	}

	[HarmonyPatch(typeof(QuestEventManager), "CraftedItem", new Type[] { typeof(ItemStack) })]
	internal static class ProfessionCraftedItemEventExperiencePatch
	{
		private static void Postfix(ItemStack __0)
		{
			try
			{
				if (__0 == null || __0.IsEmpty() || GameManager.Instance == null)
				{
					return;
				}

				World world = GameManager.Instance.World;
				EntityPlayer player = world == null ? null : world.GetPrimaryPlayer();
				if (player == null)
				{
					return;
				}

				ProfessionManager.AwardCraftingXp(
					player,
					__0.itemValue,
					Mathf.Max(1, __0.count),
					null,
					0f,
					"crafting");
			}
			catch (Exception ex)
			{
				Log.Warning("[FP_RealisticSurvival] Could not award crafted-item event XP: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(TileEntityWorkstation), "AddCraftComplete")]
	internal static class ProfessionWorkstationCraftCompletePatch
	{
		private static void Postfix(
			int crafterEntityID,
			ItemValue itemCrafted,
			string recipeName,
			string itemScrapped,
			int craftExpGain,
			int craftedCount)
		{
			try
			{
				World world = GameManager.Instance == null ? null : GameManager.Instance.World;
				EntityPlayer player = world == null ? null : world.GetEntity(crafterEntityID) as EntityPlayer;
				if (player == null || player.world == null || itemCrafted.type == 0)
				{
					return;
				}

				float extraComplexity = Mathf.Max(0f, craftExpGain);
				ProfessionManager.AwardCraftingXp(
					player,
					itemCrafted,
					Mathf.Max(1, craftedCount),
					null,
					extraComplexity,
					string.IsNullOrEmpty(recipeName) ? "workstation crafting" : "workstation crafting: " + recipeName);
			}
			catch (Exception ex)
			{
				Log.Warning("[FP_RealisticSurvival] Could not award workstation crafting XP: " + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(Recipe), "IsUnlocked")]
	internal static class ProfessionRecipeIsUnlockedPatch
	{
		private static void Postfix(Recipe __instance, EntityPlayer _ep, ref bool __result)
		{
			if (__result && !ProfessionManager.IsRecipeAllowed(_ep, __instance))
			{
				__result = false;
			}
		}
	}

	[HarmonyPatch(typeof(Recipe), "CanCraft", new Type[] { typeof(IList<ItemStack>), typeof(EntityAlive), typeof(int) })]
	internal static class ProfessionRecipeCanCraftPatch
	{
		private static void Postfix(Recipe __instance, EntityAlive _ea, ref bool __result)
		{
			if (!__result)
			{
				return;
			}

			EntityPlayer player = _ea as EntityPlayer;
			if (!ProfessionManager.IsRecipeAllowed(player, __instance))
			{
				__result = false;
			}
		}
	}

	[HarmonyPatch(typeof(Recipe), "CanCraftAny", new Type[] { typeof(IList<ItemStack>), typeof(EntityAlive) })]
	internal static class ProfessionRecipeCanCraftAnyPatch
	{
		private static void Postfix(Recipe __instance, EntityAlive _ea, ref bool __result)
		{
			if (!__result)
			{
				return;
			}

			EntityPlayer player = _ea as EntityPlayer;
			if (!ProfessionManager.IsRecipeAllowed(player, __instance))
			{
				__result = false;
			}
		}
	}

	[HarmonyPatch(typeof(XUiC_RecipeStack), "SetRecipe")]
	internal static class ProfessionRecipeStackSetRecipePatch
	{
		private static bool Prefix(Recipe _recipe, int startingEntityId, ref bool __result)
		{
			World world = GameManager.Instance == null ? null : GameManager.Instance.World;
			EntityPlayer player = world == null ? null : world.GetEntity(startingEntityId) as EntityPlayer;
			if (player == null && world != null)
			{
				player = world.GetPrimaryPlayer();
			}

			if (ProfessionManager.IsRecipeAllowed(player, _recipe))
			{
				return true;
			}

			__result = false;
			return false;
		}
	}

	[HarmonyPatch(typeof(GameManager), "AddExpServer", new Type[] { typeof(int), typeof(string), typeof(int) })]
	internal static class ProfessionRemoteExperiencePatch
	{
		private static bool Prefix(int __0, string __1, int __2)
		{
			if (!ProfessionManager.IsRemoteXpReason(__1))
			{
				return true;
			}

			World world = GameManager.Instance == null ? null : GameManager.Instance.World;
			if (world != null && world.IsRemote())
			{
				return true;
			}

			ProfessionManager.ConsumeRemoteXpRequest(__0, __1, __2);
			return false;
		}
	}

	[HarmonyPatch(typeof(EntityPlayer), "Kill", new Type[] { typeof(DamageResponse) })]
	internal static class ResetProfessionsOnDeathPatch
	{
		private static void Postfix(EntityPlayer __instance)
		{
			if (__instance != null && __instance.world != null && !__instance.world.IsRemote())
			{
				ProfessionManager.ResetActiveTraderSaleObjectives();
				ProfessionManager.ResetPlayer(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(EntityPlayer), "get_unModifiedGameStage")]
	internal static class ProfessionDerivedGameStagePatch
	{
		private static void Postfix(EntityPlayer __instance, ref int __result)
		{
			if (__instance == null || __instance.world == null)
			{
				return;
			}

			float normalizedTotal = 0f;
			for (int i = 0; i < ProfessionManager.Definitions.Length; i++)
			{
				normalizedTotal += ProfessionManager.GetXp(
					__instance,
					ProfessionManager.Definitions[i].Name) /
					ProfessionManager.LevelThresholds[ProfessionManager.LevelThresholds.Length - 1];
			}

			float average = normalizedTotal / ProfessionManager.Definitions.Length;
			int derived = 1 + Mathf.RoundToInt(average * 220f) + Mathf.Max(0, __instance.world.WorldDay - 1);
			__result = Mathf.Clamp(derived, 1, 300);
		}
	}

	[HarmonyPatch(typeof(ProgressionValue), "get_PercToNextLevel")]
	internal static class ProfessionProgressDisplayPatch
	{
		private static void Postfix(ProgressionValue __instance, ref float __result)
		{
			if (__instance == null || !ProfessionManager.IsProfession(__instance.Name))
			{
				return;
			}

			World world = GameManager.Instance == null ? null : GameManager.Instance.World;
			EntityPlayer player = world == null ? null : world.GetPrimaryPlayer();
			if (player != null)
			{
				__result = ProfessionManager.GetProgressToNextLevel(player, __instance.Name);
			}
		}
	}

	internal static class ProfessionSkillScreenSelector
	{
		private const string ProfessionCategory = "attCrafting";
		private static int forceSelectionUntilFrame;

		public static void SelectProfessions(XUiC_CategoryList categoryList, XUiC_SkillList skillList)
		{
			forceSelectionUntilFrame = Mathf.Max(forceSelectionUntilFrame, Time.frameCount + 20);
			SelectProfessions(categoryList, skillList, true);
		}

		public static void TickSelection(XUiC_CategoryList categoryList, XUiC_SkillList skillList)
		{
			if (Time.frameCount > forceSelectionUntilFrame)
			{
				return;
			}

			SelectProfessions(categoryList, skillList, false);
		}

		private static void SelectProfessions(XUiC_CategoryList categoryList, XUiC_SkillList skillList, bool selectFirst)
		{
			try
			{
				if (categoryList != null)
				{
					categoryList.SetCategory(ProfessionCategory);
				}
			}
			catch
			{
			}

			try
			{
				if (skillList != null)
				{
					bool changed = !string.Equals(skillList.Category, ProfessionCategory, StringComparison.OrdinalIgnoreCase);
					skillList.Category = ProfessionCategory;
					skillList.RefreshSkillList();
					if (selectFirst || changed || skillList.SelectedEntry == null)
					{
						skillList.SelectFirstEntry();
					}
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(XUiC_SkillListWindow), "OnOpen")]
	internal static class ProfessionSkillListWindowOpenPatch
	{
		private static void Postfix(XUiC_SkillListWindow __instance)
		{
			if (__instance == null)
			{
				return;
			}

			ProfessionSkillScreenSelector.SelectProfessions(
				__instance.categoryList,
				__instance.skillList);
		}
	}

	[HarmonyPatch(typeof(XUiC_SkillWindowGroup), "OnOpen")]
	internal static class ProfessionSkillWindowGroupOpenPatch
	{
		private static void Postfix(XUiC_SkillWindowGroup __instance)
		{
			if (__instance == null)
			{
				return;
			}

			ProfessionSkillScreenSelector.SelectProfessions(
				__instance.categoryList,
				__instance.skillList);
		}
	}

	[HarmonyPatch(typeof(XUiC_SkillWindowGroup), "Update")]
	internal static class ProfessionSkillWindowGroupUpdatePatch
	{
		private static void Postfix(XUiC_SkillWindowGroup __instance)
		{
			if (__instance == null)
			{
				return;
			}

			ProfessionSkillScreenSelector.TickSelection(
				__instance.categoryList,
				__instance.skillList);
		}
	}

	internal static class ProfessionUiBindingDefaults
	{
		public static bool TryGet(string bindingName, out string value)
		{
			value = string.Empty;
			if (string.IsNullOrEmpty(bindingName))
			{
				return true;
			}

			switch (bindingName.ToLowerInvariant())
			{
				case "itemcolor":
				case "color":
					value = "FFFFFF";
					return true;
				case "itemicon":
				case "icon":
					value = "resourcePaper";
					return true;
				case "itemiconatlas":
				case "iconatlas":
					value = "ItemIconAtlas";
					return true;
				case "level":
				case "skill":
				case "next":
				case "text":
				case "name":
				case "tooltip":
					value = string.Empty;
					return true;
				default:
					return false;
			}
		}
	}

	[HarmonyPatch(typeof(XUiC_SkillCraftingInfoEntry), "GetBindingValueInternal")]
	internal static class ProfessionSkillCraftingInfoEntryBindingSafetyPatch
	{
		private static Exception Finalizer(
			Exception __exception,
			ref bool __result,
			ref string _value,
			string _bindingName)
		{
			if (__exception == null)
			{
				return null;
			}

			string fallback;
			if (ProfessionUiBindingDefaults.TryGet(_bindingName, out fallback))
			{
				_value = fallback;
				__result = true;
			}

			return null;
		}
	}

	[HarmonyPatch(typeof(XUiC_UnlockByEntry), "GetBindingValueInternal")]
	internal static class ProfessionUnlockByEntryBindingSafetyPatch
	{
		private static Exception Finalizer(
			Exception __exception,
			ref bool __result,
			ref string value,
			string bindingName)
		{
			if (__exception == null)
			{
				return null;
			}

			string fallback;
			if (ProfessionUiBindingDefaults.TryGet(bindingName, out fallback))
			{
				value = fallback;
				__result = true;
			}

			return null;
		}
	}

	[HarmonyPatch(typeof(GameEvent.SequenceActions.ActionBaseClientAction), "OnServerPerform")]
	internal static class ProfessionChallengeRewardPatch
	{
		private static bool Prefix(
			GameEvent.SequenceActions.ActionBaseClientAction __instance,
			Entity target)
		{
			GameEvent.SequenceActions.ActionAddXP action =
				__instance as GameEvent.SequenceActions.ActionAddXP;
			EntityPlayer player = target as EntityPlayer;
			GameEventActionSequence owner = action == null ? null : action.Owner;
			if (player == null || owner == null || string.IsNullOrEmpty(owner.Name))
			{
				return true;
			}

			string profession;
			if (owner.Name.StartsWith("fp_rs_trader_sales_reward_", StringComparison.Ordinal))
			{
				profession = "fpMerchant";
			}
			else if (owner.Name.StartsWith("fp_rs_walker_reward_", StringComparison.Ordinal))
			{
				profession = "fpSurvivor";
			}
			else
			{
				profession = InferChallengeRewardProfession(owner.Name);
				if (string.IsNullOrEmpty(profession))
				{
					return true;
				}
			}

			int amount = GameEventManager.GetIntValue(player, action.xpAmountText, 0);
			if (amount > 0)
			{
				ProfessionManager.AddXp(player, profession, amount, "challenge reward");
			}

			return false;
		}

		private static string InferChallengeRewardProfession(string eventName)
		{
			if (string.IsNullOrEmpty(eventName))
			{
				return string.Empty;
			}

			string lower = eventName.ToLowerInvariant();
			if (lower.Contains("trader") || lower.Contains("merchant"))
			{
				return "fpMerchant";
			}

			if (lower.Contains("builder"))
			{
				return "fpBuilder";
			}

			if (lower.Contains("miner"))
			{
				return "fpMiner";
			}

			if (lower.Contains("lumberjack"))
			{
				return "fpLumberjack";
			}

			if (lower.Contains("mechanic"))
			{
				return "fpMechanic";
			}

			if (lower.Contains("engineer"))
			{
				return "fpEngineer";
			}

			if (lower.Contains("cook"))
			{
				return "fpCook";
			}

			if (lower.Contains("looter"))
			{
				return "fpLooter";
			}

			if (lower.Contains("demolition"))
			{
				return "fpDemolition";
			}

			if (lower.Contains("farmer") || lower.Contains("farming") || lower.Contains("crop"))
			{
				return "fpFarmer";
			}

			if (lower.Contains("healer") || lower.Contains("medical") || lower.Contains("medic"))
			{
				return "fpMedic";
			}

			if (lower.Contains("hunter") || lower.Contains("animal"))
			{
				return "fpHunter";
			}

			if (lower.Contains("gatherer") || lower.Contains("harvesting"))
			{
				return "fpMiner";
			}

			if (lower.Contains("crafting") || lower.Contains("workstation") ||
				lower.Contains("homesteading"))
			{
				return "fpEngineer";
			}

			if (lower.Contains("zombie") || lower.Contains("slayer") ||
				lower.Contains("survivor") || lower.Contains("basics") ||
				lower.Contains("burnt") || lower.Contains("desert") ||
				lower.Contains("snow") || lower.Contains("wasteland") ||
				lower.StartsWith("challenge_reward_", StringComparison.Ordinal))
			{
				return "fpSurvivor";
			}

			return string.Empty;
		}
	}

	[HarmonyPatch(typeof(RewardExp), "GiveReward", new Type[] { typeof(EntityPlayer) })]
	internal static class ProfessionQuestExpRewardPatch
	{
		private static bool Prefix(RewardExp __instance, EntityPlayer player)
		{
			if (__instance == null || player == null || __instance.OwnerQuest == null)
			{
				return true;
			}

			string questId = __instance.OwnerQuest.ID;
			if (string.IsNullOrEmpty(questId) ||
				(!questId.Equals("quest_whiteRiverCitizen1", StringComparison.OrdinalIgnoreCase) &&
				!questId.StartsWith("q_basic", StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}

			int amount = 0;
			int.TryParse(__instance.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out amount);
			if (amount <= 0)
			{
				amount = 500;
			}

			ProfessionManager.AwardXp(player, "fpSurvivor", amount, "starter quest reward");
			return false;
		}
	}

	[HarmonyPatch(typeof(ProgressionClass.DisplayData), "GetName")]
	internal static class ProfessionDisplayNamePatch
	{
		private static bool Prefix(
			ProgressionClass.DisplayData __instance,
			int level,
			ref string __result)
		{
			return true;
		}

		private static Exception Finalizer(Exception __exception, ref string __result)
		{
			if (__exception == null)
			{
				return null;
			}

			__result = string.Empty;
			return null;
		}
	}

	[HarmonyPatch(typeof(XUiC_PlayersListEntry), "Init")]
	internal static class HidePlayerListGameStagePatch
	{
		private static void Postfix(XUiC_PlayersListEntry __instance)
		{
			try
			{
				if (__instance == null || __instance.GamestageText == null)
				{
					return;
				}

				__instance.GamestageText.Text = string.Empty;
				__instance.GamestageText.IsVisible = false;
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(ProgressionClass.DisplayData), "GetIcon")]
	internal static class ProfessionDisplayIconSafetyPatch
	{
		private static Exception Finalizer(Exception __exception, ref string __result)
		{
			if (__exception == null)
			{
				return null;
			}

			__result = "resourceWood";
			return null;
		}
	}

	[HarmonyPatch(typeof(ProgressionClass.DisplayData), "GetIconTint")]
	internal static class ProfessionDisplayIconTintSafetyPatch
	{
		private static Exception Finalizer(Exception __exception, ref string __result)
		{
			if (__exception == null)
			{
				return null;
			}

			__result = "FFFFFF";
			return null;
		}
	}

	[HarmonyPatch(typeof(ProgressionClass.DisplayData), "get_HasQuality")]
	internal static class ProfessionDisplayHasQualitySafetyPatch
	{
		private static Exception Finalizer(Exception __exception, ref bool __result)
		{
			if (__exception == null)
			{
				return null;
			}

			__result = false;
			return null;
		}
	}

	[HarmonyPatch(typeof(RecipeUnlockData), "GetName")]
	internal static class ProfessionRecipeUnlockNameSafetyPatch
	{
		private static Exception Finalizer(Exception __exception, ref string __result)
		{
			if (__exception == null)
			{
				return null;
			}

			__result = string.Empty;
			return null;
		}
	}

	[HarmonyPatch(typeof(RecipeUnlockData), "GetIcon")]
	internal static class ProfessionRecipeUnlockIconSafetyPatch
	{
		private static Exception Finalizer(Exception __exception, ref string __result)
		{
			if (__exception == null)
			{
				return null;
			}

			__result = "resourceWood";
			return null;
		}
	}
}
