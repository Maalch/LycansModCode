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
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_playerCustom == (Object)null) && NetworkBool.op_Implicit(_playerCustom.Polymorph))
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
			if (NetworkBool.op_Implicit(_playerCustom.PlayerController.IsTalking) && (!_sheepSoundCooldown.IsRunning || _sheepSoundCooldown.ElapsedMilliseconds >= 3000))
			{
				string text = CollectionsUtil.Grab<string>(SheepSoundNames, 1).First();
				GameManager.Rpc_BroadcastFollowSound(((SimulationBehaviour)_playerCustom).Runner, NetworkString<_16>.op_Implicit(text), ((Component)_playerCustom.PlayerController).transform.position, 10f, 1f);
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
