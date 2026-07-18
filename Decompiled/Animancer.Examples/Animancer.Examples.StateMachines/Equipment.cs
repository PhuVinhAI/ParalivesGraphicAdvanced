using UnityEngine;

namespace Animancer.Examples.StateMachines;

[AddComponentMenu("Animancer/Examples/Weapons - Equipment")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.StateMachines/Equipment")]
public sealed class Equipment : MonoBehaviour
{
	[SerializeField]
	private Transform _WeaponHolder;

	[SerializeField]
	private Weapon _Weapon;

	public Weapon Weapon
	{
		get
		{
			return _Weapon;
		}
		set
		{
			DetachWeapon();
			_Weapon = value;
			AttachWeapon();
		}
	}

	private void Awake()
	{
		AttachWeapon();
	}

	private void AttachWeapon()
	{
		if (!(_Weapon == null))
		{
			Transform obj = _Weapon.transform;
			obj.parent = _WeaponHolder;
			obj.localPosition = Vector3.zero;
			obj.localRotation = Quaternion.identity;
			obj.localScale = Vector3.one;
			_Weapon.gameObject.SetActive(value: true);
		}
	}

	private void DetachWeapon()
	{
		if (!(_Weapon == null))
		{
			_Weapon.transform.parent = base.transform;
			_Weapon.gameObject.SetActive(value: false);
		}
	}
}
