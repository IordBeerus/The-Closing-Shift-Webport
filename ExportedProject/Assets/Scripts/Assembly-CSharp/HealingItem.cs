using UnityEngine;

public class HealingItem : MonoBehaviour
{
	public float HealAmout;

	public AudioClip HealSound;

	public AudioClip FullHpSound;

	private HealthManager hm;

	private AM_Inventory inventory;

	private void Start()
	{
		hm = Camera.main.transform.root.gameObject.GetComponent<HealthManager>();
		inventory = AM_Inventory.Instance;
	}

	public void UseHealingItem()
	{
		if (hm.Health == 100f)
		{
			AudioSource.PlayClipAtPoint(FullHpSound, base.transform.position);
			return;
		}
		hm.ApplyHeal(HealAmout);
		inventory.RemoveItemFromInventoryByName("Bandage", unequip: true);
	}
}
