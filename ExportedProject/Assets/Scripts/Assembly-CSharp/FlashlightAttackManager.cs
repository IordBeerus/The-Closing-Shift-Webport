using UnityEngine;

public class FlashlightAttackManager : MonoBehaviour
{
	public LayerMask atkRayMask;

	public static FlashlightAttackManager Instance;

	public FlashlightAttack curWeapon;

	public GameObject affectedObject;

	public GameObject affectedObjJustInTrg;

	private void Awake()
	{
		Instance = this;
	}
}
