using System.Diagnostics;
using System.Linq;
using Fusion;
using HarmonyLib;
using LycansNewRoles.NewEffects;
using UnityEngine;

namespace LycansNewRoles;

public class KnockbackComponent : MonoBehaviour
{
	private Vector3? _knockback;

	private Vector3 _knockbackReductionPerSecond;

	private PlayerController _playerController;

	public Vector3? Knockback => _knockback;

	private void Awake()
	{
		_playerController = ((Component)this).GetComponent<PlayerController>();
	}

	public void Init(Vector3 direction, float power, float reductionPerSecond, int animationIndex = 9, bool heavyGravity = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Init(direction, power, new Vector3(reductionPerSecond, reductionPerSecond, reductionPerSecond), animationIndex, heavyGravity);
	}

	public void Init(Vector3 direction, float power, Vector3 reductionPerSecond, int animationIndex = 9, bool heavyGravity = true)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (_knockback.HasValue)
		{
			return;
		}
		PlayerCustom player = PlayerCustomRegistry.GetPlayer(_playerController.Ref);
		if (player.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Acrobat)
		{
			TickTimer primaryRoleActionTimer = player.PrimaryRoleActionTimer;
			if (((TickTimer)(ref primaryRoleActionTimer)).IsRunning)
			{
				return;
			}
		}
		Vector3 val = direction * power;
		_knockback = val;
		float num = Mathf.Abs(val.x) + Mathf.Abs(val.y) + Mathf.Abs(val.z);
		float num2 = Mathf.Abs(val.x) / num;
		float num3 = Mathf.Abs(val.y) / num;
		float num4 = Mathf.Abs(val.z) / num;
		_knockbackReductionPerSecond = new Vector3(reductionPerSecond.x * num2, reductionPerSecond.y * num3, reductionPerSecond.z * num4);
		if (animationIndex > -1)
		{
			PlayerCustom.Rpc_Play_Animation(((SimulationBehaviour)_playerController).Runner, _playerController.Index, animationIndex);
		}
		if (heavyGravity)
		{
			Traverse.Create((object)_playerController.CharacterMovementHandler).Field<NetworkCharacterControllerPrototypeCustom>("_networkCharacterControllerPrototypeCustom").Value.gravity = -400f * BalancingValues.GravityMultiplier(GameManager.Instance.MapID);
		}
	}

	public void StopKnockback()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		_knockback = null;
		PlayerCustom player = PlayerCustomRegistry.GetPlayer(_playerController.Ref);
		player.ResetGravity();
		Plugin.Logger.LogInfo((object)("StopKnockback with stacktrace: " + new StackTrace()?.ToString() + " and player position " + ((object)((Component)_playerController).transform.position/*cast due to constrained. prefix*/).ToString()));
	}

	public void Update()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		if (!_knockback.HasValue)
		{
			return;
		}
		if (!LycansUtility.GameActuallyInPlay)
		{
			StopKnockback();
			return;
		}
		float num = 0f;
		if (_knockback.Value.x > 0f)
		{
			num = Mathf.Max(0f, _knockback.Value.x - _knockbackReductionPerSecond.x * Time.deltaTime);
		}
		else if (_knockback.Value.x < 0f)
		{
			num = Mathf.Min(0f, _knockback.Value.x + _knockbackReductionPerSecond.x * Time.deltaTime);
		}
		float num2 = _knockback.Value.y;
		if (num2 > 0f && _knockbackReductionPerSecond.y > 0f)
		{
			num2 = Mathf.Max(0f, _knockback.Value.y - _knockbackReductionPerSecond.y * Time.deltaTime);
		}
		float num3 = 0f;
		if (_knockback.Value.z > 0f)
		{
			num3 = Mathf.Max(0f, _knockback.Value.z - _knockbackReductionPerSecond.z * Time.deltaTime);
		}
		else if (_knockback.Value.z < 0f)
		{
			num3 = Mathf.Min(0f, _knockback.Value.z + _knockbackReductionPerSecond.z * Time.deltaTime);
		}
		if (Mathf.Abs(num) <= 0.1f && Mathf.Abs(num2) <= 0.1f && Mathf.Abs(num3) <= 0.1f)
		{
			StopKnockback();
		}
		else
		{
			_knockback = new Vector3(num, num2, num3);
		}
		PlayerCustom player = PlayerCustomRegistry.GetPlayer(_playerController.Ref);
		if (!NetworkBool.op_Implicit(player.Jump) || !Traverse.Create((object)_playerController.CharacterMovementHandler).Field<NetworkCharacterControllerPrototypeCustom>("_networkCharacterControllerPrototypeCustom").Value.Controller.isGrounded)
		{
			return;
		}
		Effect val = _playerController.PlayerEffectManager.GetActiveEffects().FirstOrDefault((Effect o) => o is JumpEffect);
		if ((Object)(object)val != (Object)null)
		{
			CustomTickTimer effectTimer = val.EffectTimer;
			if (((CustomTickTimer)(ref effectTimer)).NormalizedValue(((SimulationBehaviour)_playerController).Runner) >= 0.25f)
			{
				_playerController.PlayerEffectManager.RemoveEffect(((SimulationBehaviour)val).Object.Id);
				PlayerCustom.ApplyEffectToPlayer(_playerController, "LycansNewRoles.EffectChasing", ((SimulationBehaviour)player).Runner, 1f, 4f);
			}
		}
	}
}
