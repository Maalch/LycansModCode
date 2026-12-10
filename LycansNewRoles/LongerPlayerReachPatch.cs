using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using HarmonyLib;
using Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LycansNewRoles;

[HarmonyPatch(typeof(PlayerController), "CheckPlayerRayCast")]
internal class LongerPlayerReachPatch
{
	private static bool Prefix(PlayerController targetPlayer, float distance, ref bool __result, PlayerController __instance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Invalid comparison between Unknown and I4
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Invalid comparison between Unknown and I4
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Invalid comparison between Unknown and I4
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			__result = false;
			PlayerCustom player = PlayerCustomRegistry.GetPlayer(targetPlayer.Ref);
			if ((Object)(object)player != (Object)null && (NetworkBool.op_Implicit(player.Disappeared) || NetworkBool.op_Implicit(player.Phasing)))
			{
				return false;
			}
			PlayerCustom player2 = PlayerCustomRegistry.GetPlayer(PlayerController.Local.Ref);
			if (NetworkBool.op_Implicit(player2.Tiny) || NetworkBool.op_Implicit(player2.Phasing) || (NetworkBool.op_Implicit(player.Isolation) && !NetworkBool.op_Implicit(__instance.IsWolf)) || (NetworkBool.op_Implicit(player2.Isolation) && !NetworkBool.op_Implicit(targetPlayer.IsWolf)))
			{
				return false;
			}
			if (player2.Ref == player.Ref)
			{
				return false;
			}
			if (PlayerCustom.Local.IsOutOfTheWorld)
			{
				return false;
			}
			if (distance < 10f)
			{
				PlayerController povPlayer = PlayerController.Local.LocalCameraHandler.PovPlayer;
				PlayerCustom player3 = PlayerCustomRegistry.GetPlayer(povPlayer.Ref);
				GameUI gameUI = GameManager.Instance.gameUI;
				Color color = Color.white;
				float? num = null;
				if (NetworkBool.op_Implicit(player.Hidden) && NetworkBool.op_Implicit(__instance.IsWolf))
				{
					num = 2f;
				}
				else if (NetworkBool.op_Implicit(targetPlayer.PlayerEffectManager.Invisible) || NetworkBool.op_Implicit(player.Sneaky) || player.CamouflageLevelForPovPlayer > 0 || (NetworkBool.op_Implicit(player.Sanctuary) && NetworkBool.op_Implicit(povPlayer.IsWolf)))
				{
					num = 3.5f;
				}
				string text;
				if (num.HasValue)
				{
					text = ((!(distance < num.Value)) ? "" : "???");
				}
				else if (NetworkBool.op_Implicit(targetPlayer.IsWolf) || NetworkBool.op_Implicit(povPlayer.PlayerEffectManager.Paranoia) || NetworkBool.op_Implicit(player.Polymorph) || player.IsSeenAsSheepByPlayer(player3))
				{
					text = "???";
				}
				else if (NetworkBool.op_Implicit(player2.Confused))
				{
					text = ((object)player2.PlayerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString();
				}
				else
				{
					PlayerRef illusionTarget = player.IllusionTarget;
					if (!((PlayerRef)(ref illusionTarget)).IsNone && !NetworkBool.op_Implicit(__instance.PlayerEffectManager.NightVision))
					{
						PlayerController player4 = PlayerRegistry.GetPlayer(player.IllusionTarget);
						text = ((object)player4.PlayerData.Username/*cast due to constrained. prefix*/).ToString();
					}
					else
					{
						text = ((object)targetPlayer.PlayerData.Username/*cast due to constrained. prefix*/).ToString();
						if ((int)GameManager.LocalGameState == 2)
						{
							if (player2.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Agent)
							{
								if ((int)targetPlayer.Role == 1 || player.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.VillageIdiot)
								{
									text += TranslationManager.Instance.GetTranslation("NALES_ROLE_TOOLTIP_WOLF");
									color = Color.red;
								}
								else if (player.NewPrimaryRole == PlayerCustom.PlayerNewPrimaryRole.Agent)
								{
									text += TranslationManager.Instance.GetTranslation("NALES_ROLE_TOOLTIP_AGENT");
									color = Color.magenta;
								}
								else
								{
									text += TranslationManager.Instance.GetTranslation("NALES_ROLE_TOOLTIP_VILLAGER");
								}
							}
							else if (player2.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Tracker && PlayerCustom.IsPrimaryRolePowerForEliteVillagers(player.PrimaryRolePower))
							{
								text += TranslationManager.Instance.GetTranslation("NALES_ROLE_TOOLTIP_ELITE");
								color = PlayerCustom.EliteRoleColor;
							}
						}
					}
				}
				gameUI.UpdateUsername(text);
				GameManager.Instance.gameUI.ShowUsername(true);
				((Graphic)Traverse.Create((object)gameUI).Field<TextMeshProUGUI>("usernameText").Value).color = color;
			}
			if ((int)GameManager.LocalGameState == 2)
			{
				if ((Object)(object)PlayerCustom.Local.AstralSpirit != (Object)null || (Object.op_Implicit((Object)(object)PlayerCustom.Local.SummonedSpirit) && NetworkBool.op_Implicit(PlayerCustom.Local.SummonedSpirit.HasFocus)))
				{
					return false;
				}
				if (NetworkBool.op_Implicit(PlayerCustom.Local.Polymorph))
				{
					__result = false;
					return false;
				}
				SingleInteraction interaction = InteractionsManager.GetInteraction(SingleInteraction.SingleInteractionType.NormalInteraction, __instance, player2, targetPlayer, player, distance);
				SingleInteraction interaction2 = InteractionsManager.GetInteraction(SingleInteraction.SingleInteractionType.SecondaryRoleInteraction, __instance, player2, targetPlayer, player, distance);
				SingleInteraction interaction3 = InteractionsManager.GetInteraction(SingleInteraction.SingleInteractionType.ItemInteraction, __instance, player2, targetPlayer, player, distance);
				SingleInteraction interaction4 = InteractionsManager.GetInteraction(SingleInteraction.SingleInteractionType.SecondaryItemInteraction, __instance, player2, targetPlayer, player, distance);
				SingleInteraction interaction5 = InteractionsManager.GetInteraction(SingleInteraction.SingleInteractionType.AccessoryInteraction, __instance, player2, targetPlayer, player, distance);
				List<SingleInteraction> list = new List<SingleInteraction>();
				if (interaction != null)
				{
					list.Add(interaction);
				}
				if (interaction2 != null)
				{
					list.Add(interaction2);
				}
				if (interaction3 != null)
				{
					list.Add(interaction3);
				}
				if (interaction4 != null)
				{
					list.Add(interaction4);
				}
				if (interaction5 != null)
				{
					list.Add(interaction5);
				}
				if (list.Any())
				{
					InteractionsManager.UpdateWithInteractions(list);
					__result = true;
					return false;
				}
				GameManager.Instance.gameUI.HideInteraction();
				__result = false;
				return false;
			}
			if (!NetworkBool.op_Implicit(__instance.IsWolf) && NetworkBool.op_Implicit(GameManager.Instance.CanVote) && !NetworkBool.op_Implicit(targetPlayer.IsDead))
			{
				string item = ((object)targetPlayer.PlayerData.Username/*cast due to constrained. prefix*/).ToString();
				if (NetworkBool.op_Implicit(__instance.PlayerEffectManager.Paranoia))
				{
					item = "???";
				}
				else if (NetworkBool.op_Implicit(player2.Confused))
				{
					item = ((object)player2.PlayerController.PlayerData.Username/*cast due to constrained. prefix*/).ToString();
				}
				bool flag = __instance.IdVoted == -1;
				int num2;
				if (NetworkBool.op_Implicit(Plugin.CustomConfig.AllowMayor) && !NetworkBool.op_Implicit(__instance.PlayerEffectManager.Paranoia))
				{
					if (!(GameManagerCustom.Instance.CurrentMayor != PlayerController.Local.Ref))
					{
						TickTimer mayorActionCooldownTimer = GameManagerCustom.Instance.MayorActionCooldownTimer;
						num2 = ((!((TickTimer)(ref mayorActionCooldownTimer)).IsRunning) ? 1 : 0);
					}
					else
					{
						num2 = 1;
					}
				}
				else
				{
					num2 = 0;
				}
				bool flag2 = (byte)num2 != 0;
				List<object> list2 = new List<object>();
				if (flag && !flag2)
				{
					string text2 = "NALES_MAYOR_VOTE_FOR_ELIMINATION";
					list2.Add(item);
					GameManager.Instance.gameUI.UpdateInteraction(text2, Color.white, (InputActionName)4, list2.ToArray());
					__result = true;
				}
				else if (!flag && flag2)
				{
					string text2;
					if (GameManagerCustom.Instance.CurrentMayor == PlayerController.Local.Ref)
					{
						switch (GameManagerCustom.Instance.MayorActionIndex)
						{
						case 0:
							text2 = "NALES_MAYOR_ACTION_STUN_WITHOUT_ELIMINATION";
							list2.Add(item);
							break;
						case 1:
							text2 = "NALES_MAYOR_ACTION_LISTEN_WITHOUT_ELIMINATION";
							list2.Add(item);
							break;
						case 2:
							text2 = "NALES_MAYOR_ACTION_SPEECH_WITHOUT_ELIMINATION";
							break;
						case 3:
							text2 = "NALES_MAYOR_ACTION_NEW_MAYOR_WITHOUT_ELIMINATION";
							list2.Add(item);
							break;
						default:
							text2 = "";
							break;
						}
					}
					else if (targetPlayer.Ref == GameManagerCustom.Instance.CurrentMayor)
					{
						text2 = "NALES_MAYOR_VOTE_FOR_DESTITUTION_WITHOUT_ELIMINATION";
						list2.Add(item);
					}
					else
					{
						text2 = "NALES_MAYOR_VOTE_FOR_NEW_MAYOR_WITHOUT_ELIMINATION";
						list2.Add(item);
					}
					InteractionsManager.UpdateInteraction(text2, Color.white, new List<string> { "MAYORACTION" }, list2.ToArray());
					__result = true;
				}
				else if (flag && flag2)
				{
					string text2;
					if (GameManagerCustom.Instance.CurrentMayor == PlayerController.Local.Ref)
					{
						switch (GameManagerCustom.Instance.MayorActionIndex)
						{
						case 0:
							text2 = "NALES_MAYOR_ACTION_STUN_WITH_ELIMINATION";
							list2.Add(item);
							list2.Add(item);
							break;
						case 1:
							text2 = "NALES_MAYOR_ACTION_LISTEN_WITH_ELIMINATION";
							list2.Add(item);
							list2.Add(item);
							break;
						case 2:
							text2 = "NALES_MAYOR_ACTION_SPEECH_WITH_ELIMINATION";
							list2.Add(item);
							break;
						case 3:
							text2 = "NALES_MAYOR_ACTION_NEW_MAYOR_WITH_ELIMINATION";
							list2.Add(item);
							list2.Add(item);
							break;
						default:
							text2 = "";
							break;
						}
					}
					else if (targetPlayer.Ref == GameManagerCustom.Instance.CurrentMayor)
					{
						text2 = "NALES_MAYOR_VOTE_FOR_DESTITUTION_WITH_ELIMINATION";
						list2.Add(item);
						list2.Add(item);
					}
					else
					{
						text2 = "NALES_MAYOR_VOTE_FOR_NEW_MAYOR_WITH_ELIMINATION";
						list2.Add(item);
						list2.Add(item);
					}
					InteractionsManager.UpdateInteraction(text2, Color.white, new List<string>
					{
						((object)(InputActionName)4/*cast due to constrained. prefix*/).ToString(),
						"MAYORACTION"
					}, list2.ToArray());
					__result = true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			Plugin.Logger.LogError((object)("LongerPlayerReachPatch error: " + ex));
			return true;
		}
	}
}
