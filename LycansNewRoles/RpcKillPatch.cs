using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using HarmonyLib;
using Helpers.Collections;
using LycansNewRoles.NewEffects;
using LycansNewRoles.NewPrimaryRoles;
using UnityEngine;

namespace LycansNewRoles;

[HarmonyPatch(typeof(PlayerController), "Rpc_Kill")]
internal class RpcKillPatch
{
	private static bool Prefix(PlayerRef killer, PlayerController __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Invalid comparison between Unknown and I4
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Invalid comparison between Unknown and I4
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Invalid comparison between Unknown and I4
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Invalid comparison between Unknown and I4
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Invalid comparison between Unknown and I4
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Expected O, but got Unknown
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Invalid comparison between Unknown and I4
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Invalid comparison between Unknown and I4
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Invalid comparison between Unknown and I4
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Expected O, but got Unknown
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((SimulationBehaviour)__instance).HasStateAuthority && !NetworkBool.op_Implicit(__instance.IsDead))
			{
				PlayerCustom playerCustom = PlayerCustomRegistry.GetPlayer(__instance.Ref);
				PlayerController val = null;
				if (!((PlayerRef)(ref killer)).IsNone)
				{
					val = PlayerRegistry.GetPlayer(killer);
				}
				if (playerCustom.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Lover)
				{
					PlayerCustom playerCustom2 = playerCustom.FindLoverPartner();
					if ((Object)(object)playerCustom2 != (Object)null)
					{
						PlayerController playerController = playerCustom2.PlayerController;
						playerController.Killer = killer;
						playerCustom2.Stats.UpdateDeathType("LOVER_DEATH");
						playerCustom2.Stats.OnKilled(killer, ((Component)playerController).transform.position);
						playerController.IsDead = NetworkBool.op_Implicit(true);
					}
					else
					{
						Plugin.Logger.LogError((object)"Second lover not found or already dead!");
					}
				}
				if (playerCustom.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Kidnapper)
				{
					foreach (PlayerCustom item in PlayerCustomRegistry.Where((PlayerCustom o) => NetworkBool.op_Implicit(o.Kidnapped)))
					{
						item.Kidnapped = NetworkBool.op_Implicit(false);
					}
				}
				if (NetworkBool.op_Implicit(__instance.IsWolf) && playerCustom.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Possessor)
				{
					PlayerRef primaryRoleTargetRef = playerCustom.PrimaryRoleTargetRef;
					if (!((PlayerRef)(ref primaryRoleTargetRef)).IsNone && NetworkBool.op_Implicit(PlayerCustomRegistry.GetPlayer(playerCustom.PrimaryRoleTargetRef).Possessed))
					{
						PlayerController player = PlayerRegistry.GetPlayer(playerCustom.PrimaryRoleTargetRef);
						player.CharacterMovementHandler.TeleportData = new NetworkTeleportData(((Component)playerCustom.PlayerController).transform.position, ((Component)playerCustom.PlayerController).transform.rotation, true);
						Effect val2 = player.PlayerEffectManager.GetActiveEffects().FirstOrDefault((Effect o) => o is PossessedEffect);
						if ((Object)(object)val2 != (Object)null)
						{
							player.PlayerEffectManager.RemoveEffect(((SimulationBehaviour)val2).Object.Id);
						}
					}
				}
				if (!NetworkBool.op_Implicit(playerCustom.NoDeadRole) && !NetworkBool.op_Implicit(GameManager.Instance.BattleRoyale))
				{
					if ((int)__instance.Role != 1 && playerCustom.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.None)
					{
						List<PlayerCustom.PlayerPrimaryRolePower> list = new List<PlayerCustom.PlayerPrimaryRolePower>();
						if (PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Angel) < Plugin.CustomConfig.GuardianAngelsCount)
						{
							list.Add(PlayerCustom.PlayerPrimaryRolePower.Angel);
						}
						if (PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Ghost) + GameManagerCustom.Instance.GhostsDestroyed < Plugin.CustomConfig.GhostsCount && (int)GameManager.LocalGameState != 4 && (killer == PlayerRef.None || (float)PlayerCustomRegistry.GetPlayer(killer).TransformationTimer.ElapsedMilliseconds >= 15000f))
						{
							list.Add(PlayerCustom.PlayerPrimaryRolePower.Ghost);
						}
						if (list.Any())
						{
							PlayerCustom.PlayerPrimaryRolePower playerPrimaryRolePower = CollectionsUtil.Grab<PlayerCustom.PlayerPrimaryRolePower>(list, 1).First();
							playerCustom.GiveSecondaryRole(PlayerCustom.PlayerSecondaryRole.None);
							playerCustom.GivePrimaryRolePower(playerPrimaryRolePower);
							switch (playerPrimaryRolePower)
							{
							case PlayerCustom.PlayerPrimaryRolePower.Angel:
								if ((int)GameManager.LocalGameState == 2)
								{
									playerCustom.PrimaryRolePowerCooldownTimer = TickTimer.CreateFromSeconds(((SimulationBehaviour)__instance).Runner, 15f);
								}
								else
								{
									playerCustom.PrimaryRolePowerRemainingUses = 1;
								}
								break;
							case PlayerCustom.PlayerPrimaryRolePower.Ghost:
							{
								NetworkPrefabId networkObject = NetworkObjectService.Instance.GetNetworkObject("LycansNewRoles.GameObjectSummonedSpirit");
								Vector3 position = ((Component)playerCustom.PlayerController).transform.position;
								NetworkObject val3 = ((SimulationBehaviour)__instance).Runner.Spawn(networkObject, (Vector3?)position, (Quaternion?)Quaternion.identity, (PlayerRef?)null, (OnBeforeSpawned)delegate(NetworkRunner _, NetworkObject no)
								{
									//IL_0008: Unknown result type (might be due to invalid IL or missing references)
									((Component)no).transform.position = position;
								}, (NetworkObjectPredictionKey?)null, true, (NetworkObject)null);
								((Component)val3).transform.position = position;
								((Component)val3).GetComponent<PlayerSummonedSpiritComponent>().Init(playerCustom.Ref);
								playerCustom.NewPrimaryRoleUniqueBool = NetworkBool.op_Implicit(true);
								break;
							}
							}
						}
					}
					else if (((int)__instance.Role == 1 || playerCustom.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Traitor) && playerCustom.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Lover && !PlayerCustomRegistry.Any((PlayerCustom o) => o.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Necromancer && o.PrimaryRoleTargetRef == playerCustom.Ref) && PlayerCustomRegistry.CountWhere((PlayerCustom o) => o.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Specter) < Plugin.CustomConfig.SpectersCount)
					{
						playerCustom.GivePrimaryRolePower(PlayerCustom.PlayerPrimaryRolePower.Specter);
						playerCustom.NewPrimaryRoleUniqueBool = NetworkBool.op_Implicit(false);
						NetworkPrefabId networkObject2 = NetworkObjectService.Instance.GetNetworkObject("LycansNewRoles.GameObjectSpecter");
						Vector3 position2 = Traverse.Create((object)GameManager.Instance).Field<Transform[]>("mapSpawns").Value[GameManager.Instance.MapID - 1].position;
						NetworkObject val4 = ((SimulationBehaviour)__instance).Runner.Spawn(networkObject2, (Vector3?)position2, (Quaternion?)Quaternion.identity, (PlayerRef?)null, (OnBeforeSpawned)delegate(NetworkRunner _, NetworkObject no)
						{
							//IL_0008: Unknown result type (might be due to invalid IL or missing references)
							((Component)no).transform.position = position2;
						}, (NetworkObjectPredictionKey?)null, true, (NetworkObject)null);
						((Component)val4).transform.position = position2;
						((Component)val4).GetComponent<PlayerSummonedSpiritComponent>().Init(playerCustom.Ref);
					}
				}
				if (!((PlayerRef)(ref killer)).IsNone)
				{
					PlayerCustom player2 = PlayerCustomRegistry.GetPlayer(killer);
					PlayerCustom specificNewPrimaryRole = PlayerCustomRegistry.GetSpecificNewPrimaryRole(PlayerCustom.PlayerNewPrimaryRole.Scientist);
					if ((Object)(object)specificNewPrimaryRole != (Object)null && (int)GameManager.LocalGameState != 4 && NetworkBool.op_Implicit(player2.PlayerController.IsWolf))
					{
						PlayerController playerController2 = specificNewPrimaryRole.PlayerController;
						if (!NetworkBool.op_Implicit(playerController2.IsDead) && playerController2.Ref != __instance.Ref)
						{
							float num = Vector3.Distance(((Component)playerController2).transform.position, ((Component)val).transform.position);
							float num2 = 30f * BalancingValues.DistanceMultiplierByMap(GameManager.Instance.MapID);
							if (num <= num2)
							{
								float num3 = ScientistUtility.GetBasePower(specificNewPrimaryRole, val, num, num2) * 5f;
								if (LycansUtility.CanPlayerSeeOtherPlayer(specificNewPrimaryRole, player2, num2))
								{
									num3 *= 4f;
								}
								int amount = Mathf.RoundToInt(num3 * BalancingValues.SoloRoleDiminishingReturnsMultiplier(playerCustom.SoloRoleHalfDayProgress, 7f));
								specificNewPrimaryRole.AddSoloRoleProgress(amount, BalancingValues.ScientistGoal(PlayerCustomRegistry.Count));
							}
						}
					}
					if (playerCustom.InitialPower == PlayerCustom.PlayerPrimaryRolePower.Avatar && (int)player2.PlayerController.Role == 1 && !NetworkBool.op_Implicit(BeastManager.Instance.BeastActive))
					{
						player2.GainEmpoweredOnEachTransformation = true;
						if (NetworkBool.op_Implicit(player2.PlayerController.IsWolf))
						{
							PlayerCustom.ApplyEffectToPlayer(player2.PlayerController, "LycansNewRoles.EffectEmpowered", ((SimulationBehaviour)__instance).Runner, 1f, 600f);
						}
					}
					if (playerCustom.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.VillageIdiot && !NetworkBool.op_Implicit(playerCustom.PlayerController.IsWolf) && (int)player2.PlayerController.Role != 1 && player2.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.None)
					{
						player2.Stats.UpdateDeathType("KILLED_VILLAGE_IDIOT");
						player2.PlayerController.Rpc_Kill(PlayerRef.None);
					}
					__instance.Killer = killer;
					if (NetworkBool.op_Implicit(GameManager.Instance.BattleRoyale))
					{
						val.IsGunLoaded = NetworkBool.op_Implicit(true);
					}
				}
				if (playerCustom.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Beast && NetworkBool.op_Implicit(BeastManager.Instance.BeastActive))
				{
					BeastManager.Instance.BeastActive = NetworkBool.op_Implicit(false);
					GameManager.LightingManager.IsNight = NetworkBool.op_Implicit(true);
					GameManager.LightingManager.TimeOfDay = 6f;
					GameManager.Rpc_Transition(((SimulationBehaviour)__instance).Runner);
					GameManager.LightingManager.IsTransition = NetworkBool.op_Implicit(true);
				}
				if (NetworkBool.op_Implicit(playerCustom.PlayerController.IsWolf) && (int)playerCustom.PlayerController.Role != 1 && playerCustom.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Beast)
				{
					playerCustom.PlayerController.IsWolf = NetworkBool.op_Implicit(false);
				}
				if (!NetworkBool.op_Implicit(playerCustom.ResurrectedByNecromancer) && playerCustom.NewPrimaryRole != PlayerCustom.PlayerNewPrimaryRole.Zombie)
				{
					playerCustom.Stats.OnKilled(__instance.Killer, ((Component)__instance).transform.position);
				}
				__instance.IsDead = NetworkBool.op_Implicit(true);
				GameManager.Instance.CheckForEndGame();
			}
			return false;
		}
		catch (Exception ex)
		{
			Plugin.Logger.LogError((object)("RpcKillPatch error: " + ex));
			return true;
		}
	}
}
