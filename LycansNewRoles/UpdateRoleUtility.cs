using System.Collections.Generic;
using System.Linq;
using Fusion;
using LycansNewRoles.PowerObjects;
using Managers;
using UnityEngine;

namespace LycansNewRoles;

public static class UpdateRoleUtility
{
	public static Color GetPrimaryRoleColor(PlayerRole playerRole, PlayerCustom.PlayerNewPrimaryRole newPrimaryRole, PlayerCustom.PlayerPrimaryRolePower primaryRolePower)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (newPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.None)
		{
			return PlayerCustom.GetNewPrimaryRoleColor(newPrimaryRole);
		}
		Color result = Color.white;
		switch ((int)playerRole)
		{
		case 0:
			result = (((uint)(primaryRolePower - 30) > 3u) ? GameUI.VillagerColor : PlayerCustom.GetPrimaryRolePowerColor(primaryRolePower));
			break;
		case 1:
			result = GameUI.WolfColor;
			break;
		case 2:
			result = GameUI.HunterColor;
			break;
		case 3:
			result = GameUI.AlchemistColor;
			break;
		}
		return result;
	}

	public static string ListWolvesAsString(List<PlayerRef> playersToExclude)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		PlayerCustom specificPrimaryRolePower = PlayerCustomRegistry.GetSpecificPrimaryRolePower(PlayerCustom.PlayerPrimaryRolePower.Necromancer);
		if ((Object)(object)specificPrimaryRolePower != (Object)null && specificPrimaryRolePower.PrimaryRoleTargetRef != PlayerRef.None)
		{
			playersToExclude.Add(specificPrimaryRolePower.PrimaryRoleTargetRef);
		}
		List<PlayerController> players = (from o in PlayerCustomRegistry
			where ((int)o.PlayerController.Role == 1 || o.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Mole) && !playersToExclude.Contains(o.Ref)
			select o.PlayerController).ToList();
		return ListPlayersAsString(players);
	}

	public static string ListPlayersAsString(List<PlayerController> players)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		foreach (PlayerController player in players)
		{
			if (text != string.Empty)
			{
				text += " / ";
			}
			string text2 = text;
			NetworkString<_32> username = player.PlayerData.Username;
			text = text2 + ((object)username/*cast due to constrained. prefix*/).ToString();
		}
		return text;
	}

	public static string GetNewPrimaryRoleKey(PlayerController playerController, PlayerCustom playerCustom)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (playerCustom.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.None)
		{
			return "NALES_ROLE_" + PlayerCustom.GetNewPrimaryRoleString(playerCustom);
		}
		if (PlayerCustom.IsPrimaryRolePowerForEliteVillagers(playerCustom.PrimaryRolePower) && (int)playerCustom.PlayerController.Role != 1)
		{
			return "NALES_DRAFT_MAIN_ROLE_NAME_ELITE";
		}
		PlayerRole role = playerController.Role;
		PlayerRole val = role;
		if ((int)val != 0)
		{
			if ((int)val == 1)
			{
				return NetworkBool.op_Implicit(playerCustom.IsWolfPup) ? "NALES_DRAFT_MAIN_ROLE_NAME_PUP" : "NALES_DRAFT_MAIN_ROLE_NAME_WOLF";
			}
			return "";
		}
		return "NALES_DRAFT_MAIN_ROLE_NAME_VILLAGER";
	}

	public static string GetPrimaryRolePowerKey(PlayerCustom.PlayerPrimaryRolePower primaryRolePower)
	{
		if (primaryRolePower != PlayerCustom.PlayerPrimaryRolePower.None)
		{
			return "NALES_ROLE_" + PlayerCustom.GetPrimaryRolePowerString(primaryRolePower);
		}
		return "";
	}

	public static string GetPrimaryRoleDetails(PlayerCustom playerCustom, bool forSpectator)
	{
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_102a: Unknown result type (might be due to invalid IL or missing references)
		//IL_157f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1052: Unknown result type (might be due to invalid IL or missing references)
		//IL_1435: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Invalid comparison between Unknown and I4
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_113e: Unknown result type (might be due to invalid IL or missing references)
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2101: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_111c: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2174: Unknown result type (might be due to invalid IL or missing references)
		//IL_2179: Unknown result type (might be due to invalid IL or missing references)
		//IL_2127: Unknown result type (might be due to invalid IL or missing references)
		//IL_212c: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_115e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1190: Unknown result type (might be due to invalid IL or missing references)
		//IL_1195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		TickTimer primaryRolePowerCooldownTimer;
		switch (playerCustom.NewPrimaryRole)
		{
		case PlayerCustom.PlayerNewPrimaryRole.VillageIdiot:
		{
			string newValue2 = "";
			switch (playerCustom.SoloRoleObjectiveTarget)
			{
			case 0:
				newValue2 = TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_WARLOCK");
				break;
			case 1:
				newValue2 = TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_BOMBER");
				break;
			case 2:
				newValue2 = TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_SABOTEUR");
				break;
			}
			if (NetworkBool.op_Implicit(GameManager.LightingManager.IsNight))
			{
				string text4 = "";
				text4 = ((playerCustom.PrimaryRolePowerCurrentMaterials < 3000) ? "<color=green>" : ((playerCustom.PrimaryRolePowerCurrentMaterials >= 7000) ? "<color=red>" : "<color=white>"));
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_NIGHT_AVAILABLE").Replace("{0}", newValue2).Replace("{1}", text4 + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / 10000)) + "</color>");
				}
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
				{
					string text5 = TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_NIGHT_AVAILABLE_IN").Replace("{0}", newValue2);
					primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
					return text5.Replace("{1}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString()).Replace("{2}", text4 + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / 10000)) + "</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_NIGHT_UNAVAILABLE").Replace("{0}", newValue2).Replace("{1}", text4 + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / 10000)) + "</color>");
			}
			if (playerCustom.PrimaryRolePowerRemainingUses > 0)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_DAY_AVAILABLE").Replace("{0}", newValue2);
			}
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
			{
				string text6 = TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_DAY_AVAILABLE_IN").Replace("{0}", newValue2);
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				return text6.Replace("{1}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_VILLAGE_IDIOT_DAY_UNAVAILABLE").Replace("{0}", newValue2);
		}
		case PlayerCustom.PlayerNewPrimaryRole.Spy:
			if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SPY_DETAILS_IN_PROGRESS").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / BalancingValues.SpyGoal(PlayerCustomRegistry.Count))).ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_SPY_DETAILS_TOO_FAR").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / BalancingValues.SpyGoal(PlayerCustomRegistry.Count))).ToString());
		case PlayerCustom.PlayerNewPrimaryRole.Scientist:
			if (playerCustom.PrimaryRolePowerRemainingUses > 0)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SCIENTIST_AVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / BalancingValues.ScientistGoal(PlayerCustomRegistry.Count))).ToString());
			}
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
			{
				string text12 = TranslationManager.Instance.GetTranslation("NALES_ROLE_SCIENTIST_AVAILABLE_IN").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / BalancingValues.ScientistGoal(PlayerCustomRegistry.Count))).ToString());
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				return text12.Replace("{1}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_SCIENTIST_UNAVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / BalancingValues.ScientistGoal(PlayerCustomRegistry.Count))).ToString());
		case PlayerCustom.PlayerNewPrimaryRole.Lover:
		{
			if (forSpectator)
			{
				return null;
			}
			PlayerCustom playerCustom2 = playerCustom.FindLoverPartner();
			if ((Object)(object)playerCustom2 == (Object)null)
			{
				return null;
			}
			PlayerController playerController = playerCustom2.PlayerController;
			string newValue3 = ((object)playerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString();
			int value = Mathf.RoundToInt(playerController.Hunger * 100f / (float)GameManager.Instance.MaxHunger);
			ShowRoleDescriptionPatch.LoverPartnerCurrentHealthPercentageToShow = value;
			if ((int)playerCustom.PlayerController.Role == 1)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_LOVER_WOLF_DETAILS").Replace("{0}", newValue3).Replace("{1}", value.ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_LOVER_VILLAGER_DETAILS").Replace("{0}", newValue3).Replace("{1}", value.ToString());
		}
		case PlayerCustom.PlayerNewPrimaryRole.Beast:
			if (playerCustom.PrimaryRolePowerRemainingUses > 0)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_BEAST_AVAILABLE");
			}
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
			{
				string translation5 = TranslationManager.Instance.GetTranslation("NALES_ROLE_BEAST_AVAILABLE_IN");
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				return translation5.Replace("{0}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_BEAST_UNAVAILABLE");
		case PlayerCustom.PlayerNewPrimaryRole.Mercenary:
		{
			string text8 = ((playerCustom.SoloRoleObjectiveCount >= playerCustom.SoloRoleObjectiveTarget) ? "<color=green>" : "<color=red>");
			string newValue4 = text8 + playerCustom.SoloRoleObjectiveCount + "</color>";
			if (playerCustom.PrimaryRoleTargetRef == PlayerRef.None)
			{
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
				{
					string text9 = TranslationManager.Instance.GetTranslation("NALES_ROLE_MERCENARY_COOLDOWN").Replace("{0}", newValue4).Replace("{1}", playerCustom.SoloRoleObjectiveTarget.ToString());
					primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
					return text9.Replace("{2}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_MERCENARY_NO_TARGET").Replace("{0}", newValue4).Replace("{1}", playerCustom.SoloRoleObjectiveTarget.ToString());
			}
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			if (!((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_MERCENARY_MARKED").Replace("{0}", newValue4).Replace("{1}", playerCustom.SoloRoleObjectiveTarget.ToString());
			}
			string text10 = TranslationManager.Instance.GetTranslation("NALES_ROLE_MERCENARY_NOT_MARKED").Replace("{0}", newValue4).Replace("{1}", playerCustom.SoloRoleObjectiveTarget.ToString());
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			return text10.Replace("{2}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
		}
		case PlayerCustom.PlayerNewPrimaryRole.Voodoo:
		{
			int num = PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Zombie);
			if (playerCustom.PrimaryRolePowerRemainingUses > 0)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_VOODOO_AVAILABLE").Replace("{0}", num.ToString());
			}
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
			{
				string text7 = TranslationManager.Instance.GetTranslation("NALES_ROLE_VOODOO_AVAILABLE_IN").Replace("{0}", num.ToString());
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				return text7.Replace("{1}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_VOODOO_UNAVAILABLE").Replace("{0}", num.ToString());
		}
		case PlayerCustom.PlayerNewPrimaryRole.Zombie:
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_ZOMBIE_DETAILS").Replace("{0}", ((object)PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Voodoo).PlayerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString());
		case PlayerCustom.PlayerNewPrimaryRole.Kidnapper:
			if (playerCustom.PrimaryRolePowerRemainingUses > 0)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_KIDNAPPER_AVAILABLE").Replace("{0}", playerCustom.SoloRoleObjectiveCount.ToString()).Replace("{1}", BalancingValues.KidnapperTargetAmount(PlayerCustomRegistry.Count).ToString());
			}
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
			{
				string text11 = TranslationManager.Instance.GetTranslation("NALES_ROLE_KIDNAPPER_AVAILABLE_IN").Replace("{0}", playerCustom.SoloRoleObjectiveCount.ToString()).Replace("{1}", BalancingValues.KidnapperTargetAmount(PlayerCustomRegistry.Count).ToString());
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				return text11.Replace("{2}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_KIDNAPPER_UNAVAILABLE").Replace("{0}", playerCustom.SoloRoleObjectiveCount.ToString()).Replace("{1}", BalancingValues.KidnapperTargetAmount(PlayerCustomRegistry.Count).ToString());
		case PlayerCustom.PlayerNewPrimaryRole.Cultist:
			if (NetworkBool.op_Implicit(CultistManager.Instance.CultistActive))
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_CULTIST_HUNT").Replace("{0}", CultistManager.Instance.CultistCaptures.ToString()).Replace("{1}", CultistManager.Instance.CultistCapturesObjective.ToString());
			}
			if (playerCustom.PrimaryRolePowerRemainingUses > 0)
			{
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_CULTIST_AVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / 10000)).ToString()).Replace("{1}", CultistSkull.AllSkulls.Count.ToString());
			}
			primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
			if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
			{
				string text3 = TranslationManager.Instance.GetTranslation("NALES_ROLE_CULTIST_AVAILABLE_IN").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / 10000)).ToString()).Replace("{1}", CultistSkull.AllSkulls.Count.ToString());
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				return text3.Replace("{2}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
			}
			return TranslationManager.Instance.GetTranslation("NALES_ROLE_CULTIST_UNAVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.SoloRoleObjectiveCount * 100 / 10000)).ToString()).Replace("{1}", CultistSkull.AllSkulls.Count.ToString());
		default:
			switch (playerCustom.PrimaryRolePower)
			{
			case PlayerCustom.PlayerPrimaryRolePower.Necromancer:
			{
				string newValue = ((playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials) ? ("<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "</color>") : ("<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "</color>"));
				if (!NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_NECROMANCER_NO_TARGET").Replace("{0}", newValue);
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_NECROMANCER_TARGET").Replace("{0}", newValue);
			}
			case PlayerCustom.PlayerPrimaryRolePower.Deceiver:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_DECEIVER_AVAILABLE");
				}
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
				{
					string translation = TranslationManager.Instance.GetTranslation("NALES_ROLE_DECEIVER_AVAILABLE_IN");
					primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
					return translation.Replace("{0}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_DECEIVER_UNAVAILABLE");
			case PlayerCustom.PlayerPrimaryRolePower.Warlock:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_WARLOCK_AVAILABLE");
				}
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
				{
					string translation4 = TranslationManager.Instance.GetTranslation("NALES_ROLE_WARLOCK_AVAILABLE_IN");
					primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
					return translation4.Replace("{0}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_WARLOCK_UNAVAILABLE");
			case PlayerCustom.PlayerPrimaryRolePower.Saboteur:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_SABOTEUR_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SABOTEUR_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Possessor:
			{
				PlayerRef primaryRoleTargetRef = playerCustom.PrimaryRoleTargetRef;
				if (((PlayerRef)(ref primaryRoleTargetRef)).IsNone)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_POSSESSOR_NO_TARGET");
				}
				PlayerCustom player = PlayerCustomRegistry.GetPlayer(playerCustom.PrimaryRoleTargetRef);
				if (playerCustom.PrimaryRolePowerCurrentMaterials < playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
					{
						return TranslationManager.Instance.GetTranslation("NALES_ROLE_POSSESSOR_TARGET_VISIBLE").Replace("{0}", ((object)player.PlayerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString()).Replace("{1}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
					}
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_POSSESSOR_TARGET_NOT_VISIBLE").Replace("{0}", ((object)player.PlayerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString());
				}
				if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool) || (NetworkBool.op_Implicit(playerCustom.PlayerController.IsWolf) && NetworkBool.op_Implicit(player.Possessed)))
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_POSSESSOR_POSSESSING").Replace("{0}", ((object)player.PlayerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_POSSESSOR_AVAILABLE").Replace("{0}", ((object)player.PlayerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString());
			}
			case PlayerCustom.PlayerPrimaryRolePower.Bomber:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_BOMBER_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_BOMBER_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Ritualist:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_RITUALIST_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_RITUALIST_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Predator:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_PREDATOR_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_PREDATOR_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Sneak:
				if (LycansUtility.WolvesCanTransform)
				{
					if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
					{
						return TranslationManager.Instance.GetTranslation("NALES_ROLE_SNEAK_SILENT").Replace("{0}", LycansUtility.GetInputDisplayCustom((InputActionName)5));
					}
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_SNEAK_NOISY").Replace("{0}", LycansUtility.GetInputDisplayCustom((InputActionName)5));
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SNEAK_DAY").Replace("{0}", LycansUtility.GetInputDisplayCustom((InputActionName)5));
			case PlayerCustom.PlayerPrimaryRolePower.Host:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_HOST_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_HOST_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Tracker:
				if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_TRACKER_ACTIVE").Replace("{0}", LycansUtility.GetInputDisplayCustom((InputActionName)5));
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_TRACKER_INACTIVE").Replace("{0}", LycansUtility.GetInputDisplayCustom((InputActionName)5));
			case PlayerCustom.PlayerPrimaryRolePower.Fartmaster:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_FARTMASTER_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_FARTMASTER_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Impostor:
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_IMPOSTOR_DETAILS").Replace("{0}", LycansUtility.GetInputDisplayCustom((InputActionName)5));
			case PlayerCustom.PlayerPrimaryRolePower.Exorcist:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_EXORCIST_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_EXORCIST_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Investigator:
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_INVESTIGATOR_DETAILS").Replace("{0}", playerCustom.PrimaryRolePowerCurrentMaterials.ToString());
			case PlayerCustom.PlayerPrimaryRolePower.Survivalist:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_SURVIVALIST_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SURVIVALIST_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Priest:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_PRIEST_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_PRIEST_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Scout:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_SCOUT_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SCOUT_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Magician:
			{
				string text = ((playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials) ? "<color=green>" : "<color=red>");
				int count = MagicianBeacon.AssociatedBeacons.Count;
				string text2 = ((count > 0) ? "<color=green>" : "<color=red>");
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_MAGICIAN_DETAILS").Replace("{0}", text + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>").Replace("{1}", text2 + count + "</color>");
			}
			case PlayerCustom.PlayerPrimaryRolePower.Shadow:
				if ((float)playerCustom.PrimaryRolePowerCurrentMaterials >= 10000f)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_SHADOW_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SHADOW_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Hermit:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_HERMIT_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_HERMIT_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Runemaster:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_RUNEMASTER_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>").Replace("{1}", (playerCustom.Ref == PlayerController.Local.Ref) ? playerCustom.AssociatedRunes.Count.ToString() : "?")
						.Replace("{2}", 8.ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_RUNEMASTER_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>").Replace("{1}", (playerCustom.Ref == PlayerController.Local.Ref) ? playerCustom.AssociatedRunes.Count.ToString() : "?")
					.Replace("{2}", 8.ToString());
			case PlayerCustom.PlayerPrimaryRolePower.Inventor:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_INVENTOR_DETAILS").Replace("{0}", "<color=green>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_INVENTOR_DETAILS").Replace("{0}", "<color=red>" + Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)) + "%</color>");
			case PlayerCustom.PlayerPrimaryRolePower.Avatar:
				if (!NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_AVATAR_AVAILABLE");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_AVATAR_UNAVAILABLE");
			case PlayerCustom.PlayerPrimaryRolePower.Hunter:
				if (NetworkBool.op_Implicit(playerCustom.PlayerController.IsGunLoaded))
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_HUNTER_WITH_BULLET");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_HUNTER_WITHOUT_BULLET");
			case PlayerCustom.PlayerPrimaryRolePower.Alchemist:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_ALCHEMIST_AVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_ALCHEMIST_UNAVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
			case PlayerCustom.PlayerPrimaryRolePower.Spotter:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_SPOTTER_AVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_SPOTTER_UNAVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
			case PlayerCustom.PlayerPrimaryRolePower.Purifier:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_PURIFIER_AVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_PURIFIER_UNAVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
			case PlayerCustom.PlayerPrimaryRolePower.Guard:
				if (playerCustom.PrimaryRolePowerRemainingUses > 0)
				{
					if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
					{
						return TranslationManager.Instance.GetTranslation("NALES_ROLE_GUARD_AVAILABLE_ARMOR_ACTIVE");
					}
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_GUARD_AVAILABLE_ARMOR_INACTIVE");
				}
				primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
				if (((TickTimer)(ref primaryRolePowerCooldownTimer)).IsRunning)
				{
					if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
					{
						string translation2 = TranslationManager.Instance.GetTranslation("NALES_ROLE_GUARD_AVAILABLE_IN_ARMOR_ACTIVE");
						primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
						return translation2.Replace("{0}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
					}
					string translation3 = TranslationManager.Instance.GetTranslation("NALES_ROLE_GUARD_AVAILABLE_IN_ARMOR_INACTIVE");
					primaryRolePowerCooldownTimer = playerCustom.PrimaryRolePowerCooldownTimer;
					return translation3.Replace("{0}", Mathf.CeilToInt(((TickTimer)(ref primaryRolePowerCooldownTimer)).RemainingTime(((SimulationBehaviour)playerCustom).Runner).Value).ToString());
				}
				if (NetworkBool.op_Implicit(playerCustom.NewPrimaryRoleUniqueBool))
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_GUARD_UNAVAILABLE_ARMOR_ACTIVE");
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_GUARD_UNAVAILABLE_ARMOR_INACTIVE");
			case PlayerCustom.PlayerPrimaryRolePower.Inquisitor:
				if (playerCustom.PrimaryRolePowerCurrentMaterials >= playerCustom.PowerMaterialsInfo.RequiredMaterials)
				{
					return TranslationManager.Instance.GetTranslation("NALES_ROLE_INQUISITOR_AVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
				}
				return TranslationManager.Instance.GetTranslation("NALES_ROLE_INQUISITOR_UNAVAILABLE").Replace("{0}", Mathf.FloorToInt((float)(playerCustom.PrimaryRolePowerCurrentMaterials * 100 / playerCustom.PowerMaterialsInfo.RequiredMaterials)).ToString());
			default:
				return null;
			}
		}
	}

	public static string GetSecondaryRoleKey(PlayerCustom.PlayerSecondaryRole secondaryRole)
	{
		return "NALES_ROLE_" + PlayerCustom.GetSecondaryRoleString(secondaryRole);
	}

	public static RoleDescription GetFullRoleDescription(PlayerController player, PlayerCustom playerCustom, bool withAlly)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		PlayerCustom.PlayerNewPrimaryRole newPrimaryRole = playerCustom.NewPrimaryRole;
		PlayerCustom.PlayerPrimaryRolePower primaryRolePower = playerCustom.PrimaryRolePower;
		PlayerCustom.PlayerSecondaryRole secondaryRole = playerCustom.SecondaryRole;
		string text = null;
		Color primaryRoleColor = GetPrimaryRoleColor(player.Role, newPrimaryRole, primaryRolePower);
		List<object> list = new List<object>();
		if (newPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.None)
		{
			text = "NALES_ROLE_BASE_DESCRIPTION_" + PlayerCustom.GetNewPrimaryRoleString(playerCustom);
		}
		else if (PlayerCustom.IsPrimaryRolePowerForEliteVillagers(playerCustom.PrimaryRolePower) && (int)player.Role != 1)
		{
			text = "NALES_ROLE_BASE_DESCRIPTION_ELITE";
		}
		else
		{
			PlayerRole role = player.Role;
			PlayerRole val = role;
			text = (((int)val == 0) ? "NALES_ROLE_BASE_DESCRIPTION_VILLAGER" : (((int)val != 1) ? "" : (NetworkBool.op_Implicit(playerCustom.IsWolfPup) ? "NALES_ROLE_BASE_DESCRIPTION_PUP" : "NALES_ROLE_BASE_DESCRIPTION_WOLF")));
		}
		if (primaryRolePower != PlayerCustom.PlayerPrimaryRolePower.None)
		{
			if (PlayerCustom.IsPrimaryRolePowerForEliteVillagers(primaryRolePower) && (int)player.Role != 1)
			{
				list.Add(TranslationManager.Instance.GetTranslation("NALES_ROLE_" + PlayerCustom.GetPrimaryRolePowerString(primaryRolePower)));
			}
			else
			{
				list.Add(" " + TranslationManager.Instance.GetTranslation("NALES_ROLE_" + PlayerCustom.GetPrimaryRolePowerString(primaryRolePower)));
			}
		}
		else
		{
			list.Add("");
		}
		if (secondaryRole != PlayerCustom.PlayerSecondaryRole.None)
		{
			list.Add(" - " + TranslationManager.Instance.GetTranslation("NALES_ROLE_" + PlayerCustom.GetSecondaryRoleString(secondaryRole)));
		}
		else
		{
			list.Add("");
		}
		if (withAlly && newPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Lover && (newPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Traitor || PlayerCustomRegistry.CountWhere((PlayerCustom o) => (int)o.PlayerController.Role == 1 && o.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Lover) > 1))
		{
			PlayerCustom playerCustom2 = PlayerCustomRegistry.AllPlayers.FirstOrDefault((PlayerCustom o) => o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Lover && (int)o.PlayerController.Role == 1);
			PlayerRef item = (((Object)(object)playerCustom2 != (Object)null) ? playerCustom2.Ref : PlayerRef.None);
			List<PlayerRef> list2 = new List<PlayerRef> { player.Ref, item };
			if (newPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Traitor)
			{
				PlayerCustom playerCustom3 = PlayerCustomRegistry.AllPlayers.FirstOrDefault((PlayerCustom o) => o.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Mole);
				PlayerRef item2 = (((Object)(object)playerCustom3 != (Object)null) ? playerCustom3.Ref : PlayerRef.None);
				list2.Add(item2);
			}
			string text2 = ListWolvesAsString(list2);
			string text3 = "";
			text3 = ((newPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Traitor) ? TranslationManager.Instance.GetTranslation("NALES_ROLE_WOLF_PARTNER") : TranslationManager.Instance.GetTranslation("NALES_ROLE_TRAITOR_WOLF"));
			list.Add(" (" + text3 + text2 + ")");
		}
		else
		{
			list.Add("");
		}
		return new RoleDescription
		{
			Key = text,
			Arguments = list,
			Color = primaryRoleColor
		};
	}
}
