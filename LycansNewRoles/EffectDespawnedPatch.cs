using Fusion;
using HarmonyLib;
using LycansNewRoles.NewEffects;
using UnityEngine;

namespace LycansNewRoles;

[HarmonyPatch(typeof(Effect), "Despawned")]
internal class EffectDespawnedPatch
{
	private static void Postfix(Effect __instance)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)PlayerCustomRegistry.Instance == (Object)null)
		{
			return;
		}
		PlayerCustom player = PlayerCustomRegistry.GetPlayer(__instance.EffectPlayer);
		if (!(__instance is MidasEffect) && !(__instance is VampireEffect) && !(__instance is SpeedEffect) && !(__instance is HauntedEffect) && !(__instance is AsleepEffect) && !(__instance is SpiritResistanceEffect) && !(__instance is ResistanceEffect) && !(__instance is SneakyEffect) && !(__instance is DetectedEffect) && !(__instance is ClairvoyanceEffect) && !(__instance is PoisonEffect) && !(__instance is ConfusedEffect) && !(__instance is NightVision))
		{
			if (!(__instance is CapturedEffect) && !(__instance is BanishedEffect))
			{
				if (!(__instance is SpotterEffect))
				{
					if (!(__instance is JumpEffect))
					{
						if (!(__instance is BlindEffect))
						{
							if (__instance is TransformationEffect && ((SimulationBehaviour)GameManager.Instance).Runner.IsServer && !NetworkBool.op_Implicit(player.PlayerController.IsWolf) && !player.IsOutOfTheWorld)
							{
								PlayerCustom.Rpc_Effect_On_Player(((SimulationBehaviour)GameManager.Instance).Runner, player.Index, 16);
							}
						}
						else if (player.IsCurrentlyPlayedOrObserved)
						{
							ColorAdjustmentManager.UpdateColorAdjustment();
						}
					}
					else
					{
						((Component)player.PlayerController).gameObject.layer = 3;
						player.ResetGravity();
						((Component)player.PlayerController).GetComponent<KnockbackComponent>().StopKnockback();
						player.UpdateCanMoveAnimation();
					}
				}
				else if (player.IsCurrentlyPlayedOrObserved)
				{
					foreach (PlayerCustom item in PlayerCustomRegistry.Where((PlayerCustom o) => NetworkBool.op_Implicit(o.PlayerController.IsWolf)))
					{
						item.UpdateVisibility();
						((Component)item.PlayerController).GetComponent<PlayerSpotterLightComponent>().UpdateState();
					}
				}
			}
			else
			{
				player.UpdateVisibility();
				player.UpdateCanMoveAnimation();
				if (player.IsCurrentlyPlayedOrObserved)
				{
					ColorAdjustmentManager.UpdateColorAdjustment();
				}
			}
		}
		else
		{
			player.UpdateVisibility();
		}
		if (!(__instance is SprintEffect) && !(__instance is DisorientedEffect) && !(__instance is DiseasedEffect) && !(__instance is WoundedEffect) && !(__instance is EmpoweredEffect) && !(__instance is NauseatedEffect) && !(__instance is PanicEffect) && !(__instance is FleeingEffect) && !(__instance is SleepyEffect) && !(__instance is PortalEffect) && !(__instance is EscapingEffect) && !(__instance is TenacityEffect) && !(__instance is HubrisEffect) && !(__instance is SneakyEffect) && !(__instance is StrenghtenedEffect))
		{
			if (!(__instance is BurningEffect) && !(__instance is PurifierBurnEffect) && !(__instance is SanctuaryEffect))
			{
				if (__instance is PolymorphEffect)
				{
					player.UpdateMoveSpeed();
					player.UpdateVisibility();
					if (player.IsCurrentlyPlayedOrObserved)
					{
						player.PlayerController.UpdateCameraAnchorOffset();
					}
				}
			}
			else
			{
				player.UpdateMoveSpeed();
				player.UpdateVisibility();
			}
		}
		else
		{
			player.UpdateMoveSpeed();
		}
	}
}
