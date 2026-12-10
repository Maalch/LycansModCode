using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Fusion;
using HarmonyLib;
using UnityEngine;

namespace LycansNewRoles;

[HarmonyPatch(typeof(GameManager), "CheckForEndGame")]
internal class CheckForEndgamePatch
{
	private static bool Prefix(GameManager __instance)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Invalid comparison between Unknown and I4
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Invalid comparison between Unknown and I4
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Invalid comparison between Unknown and I4
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Invalid comparison between Unknown and I4
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Invalid comparison between Unknown and I4
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Invalid comparison between Unknown and I4
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Invalid comparison between Unknown and I4
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Invalid comparison between Unknown and I4
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Invalid comparison between Unknown and I4
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Invalid comparison between Unknown and I4
		//IL_0b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Invalid comparison between Unknown and I4
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Invalid comparison between Unknown and I4
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (NetworkBool.op_Implicit(__instance.IsStarted) && !NetworkBool.op_Implicit(__instance.IsFinished))
			{
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: voodoo hunt");
				if (NetworkBool.op_Implicit(VoodooManager.Instance.VoodooTriggered))
				{
					PlayerCustom specificNewPrimaryRole = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Voodoo);
					if ((Object)(object)specificNewPrimaryRole != (Object)null)
					{
						if (PlayerCustomRegistry.CountWhere((PlayerCustom o) => !NetworkBool.op_Implicit(o.PlayerController.IsDead) && o.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Voodoo && o.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Zombie) == 0)
						{
							PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, specificNewPrimaryRole.Index);
							return false;
						}
						if (!NetworkBool.op_Implicit(VoodooManager.Instance.VoodooActive))
						{
							PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, PlayerCustomRegistry.Where((PlayerCustom o) => o.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Voodoo && o.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Zombie).First().Index);
						}
						return false;
					}
				}
				if (NetworkBool.op_Implicit(BeastManager.Instance.BeastActive) || NetworkBool.op_Implicit(CultistManager.Instance.CultistActive) || NetworkBool.op_Implicit(VoodooManager.Instance.VoodooActive))
				{
					return false;
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: village idiot");
				PlayerCustom specificNewPrimaryRole2 = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.VillageIdiot);
				if ((Object)(object)specificNewPrimaryRole2 != (Object)null && !NetworkBool.op_Implicit(specificNewPrimaryRole2.PlayerController.IsDead) && PlayerRegistry.CountWhere((Predicate<PlayerController>)((PlayerController o) => !NetworkBool.op_Implicit(o.IsDead))) == 1)
				{
					PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, specificNewPrimaryRole2.Index);
					return false;
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: agent");
				if ((int)GameManager.LocalGameState == 4 && PlayerRegistry.CountWhere((Predicate<PlayerController>)((PlayerController o) => !NetworkBool.op_Implicit(o.IsDead))) <= BalancingValues.AgentMaxSurvivorsToWin(PlayerCustomRegistry.Count))
				{
					IEnumerable<PlayerCustom> enumerable = PlayerCustomRegistry.Where((PlayerCustom o) => o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Agent);
					if (enumerable.Any())
					{
						int num = 0;
						foreach (PlayerCustom item in enumerable)
						{
							PlayerController playerController = item.PlayerController;
							if (!NetworkBool.op_Implicit(playerController.IsDead))
							{
								num++;
							}
						}
						if (num == 1)
						{
							PlayerCustom playerCustom = enumerable.First((PlayerCustom o) => !NetworkBool.op_Implicit(o.PlayerController.IsDead));
							if (!NetworkBool.op_Implicit(playerCustom.Kidnapped))
							{
								PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, playerCustom.Index);
								return false;
							}
						}
					}
				}
				bool flag = false;
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: spy");
				PlayerCustom specificNewPrimaryRole3 = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Spy);
				if ((Object)(object)specificNewPrimaryRole3 != (Object)null && specificNewPrimaryRole3.SoloRoleObjectiveCount >= BalancingValues.SpyGoal(PlayerCustomRegistry.Count) && !NetworkBool.op_Implicit(specificNewPrimaryRole3.PlayerController.IsDead) && !NetworkBool.op_Implicit(specificNewPrimaryRole3.Kidnapped))
				{
					flag = true;
					if ((int)GameManager.LocalGameState == 4)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, specificNewPrimaryRole3.Index);
						return false;
					}
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: scientist");
				PlayerCustom specificNewPrimaryRole4 = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Scientist);
				if ((Object)(object)specificNewPrimaryRole4 != (Object)null && specificNewPrimaryRole4.SoloRoleObjectiveCount >= BalancingValues.ScientistGoal(PlayerCustomRegistry.Count) && !NetworkBool.op_Implicit(specificNewPrimaryRole4.PlayerController.IsDead) && !NetworkBool.op_Implicit(specificNewPrimaryRole4.Kidnapped))
				{
					flag = true;
					if ((int)GameManager.LocalGameState == 4)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, specificNewPrimaryRole4.Index);
						return false;
					}
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: kidnapper");
				PlayerCustom kidnapper = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Kidnapper);
				if ((Object)(object)kidnapper != (Object)null && !NetworkBool.op_Implicit(kidnapper.PlayerController.IsDead))
				{
					if (PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.Ref != kidnapper.Ref && !NetworkBool.op_Implicit(o.Kidnapped) && !NetworkBool.op_Implicit(o.PlayerController.IsDead)) == 0)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, kidnapper.Index);
						return false;
					}
					if ((int)GameManager.LocalGameState == 4 && PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.Ref != kidnapper.Ref && !NetworkBool.op_Implicit(o.Kidnapped) && !NetworkBool.op_Implicit(o.PlayerController.IsDead)) <= 1)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, kidnapper.Index);
						return false;
					}
					if (kidnapper.SoloRoleObjectiveCount >= BalancingValues.KidnapperTargetAmount(PlayerCustomRegistry.Count))
					{
						flag = true;
						if ((int)GameManager.LocalGameState == 4 && kidnapper.SoloRoleObjectiveCount >= BalancingValues.KidnapperTargetAmount(PlayerCustomRegistry.Count))
						{
							PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, kidnapper.Index);
							return false;
						}
					}
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: voodoo");
				PlayerCustom specificNewPrimaryRole5 = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Voodoo);
				if ((Object)(object)specificNewPrimaryRole5 != (Object)null && !NetworkBool.op_Implicit(specificNewPrimaryRole5.PlayerController.IsDead) && !NetworkBool.op_Implicit(specificNewPrimaryRole5.Kidnapped))
				{
					int num2 = PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Voodoo || o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Zombie);
					int num3 = PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Voodoo && o.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Zombie && !NetworkBool.op_Implicit(o.PlayerController.IsDead));
					int num4 = PlayerCustomRegistry.CountWhere((PlayerCustom o) => ((int)o.PlayerController.Role == 1 || o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Traitor) && !NetworkBool.op_Implicit(o.PlayerController.IsDead));
					if (num2 >= num3 && num2 > num4)
					{
						flag = true;
						if ((int)GameManager.LocalGameState == 4)
						{
							PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, specificNewPrimaryRole5.Index);
							return false;
						}
					}
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: beast");
				PlayerCustom beast = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Beast);
				if ((Object)(object)beast != (Object)null && !NetworkBool.op_Implicit(beast.PlayerController.IsDead) && !NetworkBool.op_Implicit(beast.Kidnapped) && PlayerCustomRegistry.AllPlayers.All((PlayerCustom o) => o.Ref == beast.Ref || NetworkBool.op_Implicit(o.PlayerController.IsDead) || o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Zombie || NetworkBool.op_Implicit(o.BeastMark) || NetworkBool.op_Implicit(o.Kidnapped) || NetworkBool.op_Implicit(o.ResurrectedByNecromancer)))
				{
					flag = true;
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: mercenary");
				PlayerCustom specificNewPrimaryRole6 = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Mercenary);
				if ((Object)(object)specificNewPrimaryRole6 != (Object)null && !NetworkBool.op_Implicit(specificNewPrimaryRole6.PlayerController.IsDead) && !NetworkBool.op_Implicit(specificNewPrimaryRole6.Kidnapped) && specificNewPrimaryRole6.SoloRoleObjectiveCount >= specificNewPrimaryRole6.SoloRoleObjectiveTarget)
				{
					flag = true;
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: cultist");
				PlayerCustom specificNewPrimaryRole7 = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Cultist);
				if ((Object)(object)specificNewPrimaryRole7 != (Object)null && !NetworkBool.op_Implicit(specificNewPrimaryRole7.PlayerController.IsDead) && !NetworkBool.op_Implicit(specificNewPrimaryRole7.Kidnapped) && specificNewPrimaryRole7.SoloRoleObjectiveCount >= 10000)
				{
					flag = true;
				}
				LycansUtility.AddLogOnlyForMe("CheckForEndGame: lovers");
				List<PlayerCustom> list = PlayerCustomRegistry.Where((PlayerCustom o) => o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Lover).ToList();
				if (list.Count == 2 && !NetworkBool.op_Implicit(PlayerRegistry.GetPlayer(list.First().Ref).IsDead) && !list.Any((PlayerCustom o) => NetworkBool.op_Implicit(o.Kidnapped)))
				{
					if (PlayerRegistry.CountWhere((Predicate<PlayerController>)((PlayerController o) => !NetworkBool.op_Implicit(o.IsDead))) == 2)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, list.First().Index);
						return false;
					}
					if ((int)GameManager.LocalGameState == 4 && PlayerRegistry.CountWhere((Predicate<PlayerController>)((PlayerController o) => !NetworkBool.op_Implicit(o.IsDead))) <= 4)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, list.First().Index);
						return false;
					}
				}
				List<PlayerCustom> list2 = PlayerCustomRegistry.Where((PlayerCustom o) => !NetworkBool.op_Implicit(o.PlayerController.IsDead)).ToList();
				if (!NetworkBool.op_Implicit(__instance.BattleRoyale))
				{
					int num5 = list2.Count((PlayerCustom o) => (int)o.PlayerController.Role == 1);
					int num6 = list2.Count - num5;
					LycansUtility.AddLogOnlyForMe("CheckForEndGame: default case 1");
					if ((int)GameManager.LocalGameState == 4 && num5 > 0)
					{
						foreach (PlayerCustom item2 in list2)
						{
							if (item2.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Traitor)
							{
								num5++;
								num6--;
							}
							if (item2.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Lover && (int)item2.PlayerController.Role == 1)
							{
								num6 += 2;
							}
						}
					}
					LycansUtility.AddLogOnlyForMe("CheckForEndGame: default case 2");
					if (num5 == 0 && !flag)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, PlayerCustomRegistry.GetAnyVillager().Index);
						return false;
					}
					if (num6 == 0)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, PlayerCustomRegistry.Where((PlayerCustom o) => (int)o.PlayerController.Role == 1 && o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.None).First().Index);
						return false;
					}
					LycansUtility.AddLogOnlyForMe("CheckForEndGame: default case 3");
					if ((int)GameManager.State.Current == 4)
					{
						foreach (PlayerCustom item3 in list2)
						{
							if ((NetworkBool.op_Implicit(item3.Downed) || NetworkBool.op_Implicit(item3.Kidnapped)) && ((int)item3.PlayerController.Role == 1 || item3.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Traitor))
							{
								num5--;
							}
						}
					}
					LycansUtility.AddLogOnlyForMe("CheckForEndGame: default case 4");
					if (num5 >= num6 && (int)GameManager.State.Current == 4)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, PlayerCustomRegistry.Where((PlayerCustom o) => (int)o.PlayerController.Role == 1 && o.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.None).First().Index);
						return false;
					}
					if (GameManager.Instance.Score >= GameManager.Instance.MaxScore)
					{
						PlayerCustom.Rpc_End_Game(((SimulationBehaviour)__instance).Runner, PlayerCustomRegistry.GetAnyVillager().Index);
						return false;
					}
				}
				else if (list2.Count <= 1)
				{
					GameManager.Rpc_EndGameBattleRoyale(((SimulationBehaviour)__instance).Runner);
					return false;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			Plugin.Logger.LogError((object)("CheckForEndgamePatch: " + ex));
			StackTrace stackTrace = new StackTrace();
			Plugin.Logger.LogError((object)("StackTrace: " + stackTrace));
			return true;
		}
	}
}
