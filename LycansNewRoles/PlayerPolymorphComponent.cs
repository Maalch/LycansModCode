using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Fusion;
using Helpers.Collections;
using UnityEngine;

namespace LycansNewRoles;

public class PlayerPolymorphComponent : MonoBehaviour
{
	public static Shader DefaultSheepShader;

	public static GameObject PolymorphEffectPrefab;

	public static GameObject PolymorphSheepPrefab;

	private PlayerCustom _playerCustom;

	private GameObject _sheepObject;

	private Animator _animator;

	public static List<string> SheepSoundNames = new List<string>();

	private Stopwatch _sheepSoundCooldown = new Stopwatch();

	public void Init(PlayerCustom playerCustom)
	{
		_playerCustom = playerCustom;
		Transform val = _playerCustom.PlayerController.FindPlayerBody();
		_sheepObject = Object.Instantiate<GameObject>(PolymorphSheepPrefab, val);
		_sheepObject.SetActive(false);
		_animator = _sheepObject.GetComponent<Animator>();
	}

	private void Update()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)PlayerController.Local.LocalCameraHandler.PovPlayer == (Object)null)
		{
			return;
		}
		PlayerController povPlayer = PlayerController.Local.LocalCameraHandler.PovPlayer;
		PlayerCustom player = PlayerCustomRegistry.GetPlayer(povPlayer.Ref);
		if ((Object)(object)_playerCustom != (Object)null && (NetworkBool.op_Implicit(_playerCustom.Polymorph) || (NetworkBool.op_Implicit(povPlayer.IsWolf) && player.PrimaryRolePower == PlayerCustom.PlayerPrimaryRolePower.Enraged && _playerCustom.Ref != povPlayer.Ref)))
		{
			switch (_playerCustom.PlayerController.MovementAction)
			{
			case 0:
			case 1:
				_animator.SetBool("run", false);
				_animator.SetBool("walk", NetworkBool.op_Implicit(_playerCustom.PlayerController.IsMoving));
				break;
			case 2:
				_animator.SetBool("run", true);
				_animator.SetBool("walk", false);
				break;
			}
			if (NetworkBool.op_Implicit(_playerCustom.PlayerController.IsTalking) && !NetworkBool.op_Implicit(_playerCustom.PlayerController.IsDead) && !_playerCustom.IsOutOfTheWorld && (!_sheepSoundCooldown.IsRunning || _sheepSoundCooldown.ElapsedMilliseconds >= 3000))
			{
				string text = CollectionsUtil.Grab<string>(SheepSoundNames, 1).First();
				AudioManager.PlayAndFollow(text, ((Component)_playerCustom.PlayerController).transform, (MixerTarget)2, 10f, 0.6f);
				_sheepSoundCooldown.Restart();
			}
		}
	}

	public void SetActive(bool active)
	{
		_sheepObject.SetActive(active);
	}

	public void UpdateShader(Shader shader)
	{
		SkinnedMeshRenderer[] componentsInChildren = _sheepObject.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		SkinnedMeshRenderer[] array = componentsInChildren;
		foreach (SkinnedMeshRenderer val in array)
		{
			((Renderer)val).material.shader = shader;
		}
	}
}
