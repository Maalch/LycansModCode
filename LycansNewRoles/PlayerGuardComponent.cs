using UnityEngine;

namespace LycansNewRoles;

public class PlayerGuardComponent : MonoBehaviour
{
	public static GameObject GuardIconPrefab;

	private GameObject _guardIcon;

	private void Awake()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		_guardIcon = Object.Instantiate<GameObject>(GuardIconPrefab, ((Component)((Component)this).GetComponent<PlayerController>()).transform);
		_guardIcon.SetActive(true);
		_guardIcon.transform.position = new Vector3(_guardIcon.transform.position.x, _guardIcon.transform.position.y + 2f, _guardIcon.transform.position.z);
		_guardIcon.SetActive(false);
	}

	private void Update()
	{
		if (_guardIcon.activeSelf)
		{
			_guardIcon.transform.Rotate(0f, Time.deltaTime * 256f, 0f);
		}
	}

	public void SetVisible(bool visible)
	{
		GameObject guardIcon = _guardIcon;
		if (guardIcon != null)
		{
			guardIcon.SetActive(visible);
		}
	}
}
