using UnityEngine;

public class Heal : MonoBehaviour
{
	public float HealAmout;

	public AudioClip HealSound;

	private HealthManager hm;

	private AM_Inventory inventory;

	private void Start()
	{
		hm = Camera.main.transform.root.gameObject.GetComponent<HealthManager>();
		inventory = AM_Inventory.Instance;
	}

	public void UseHealingItem()
	{
		hm.ApplyHeal(HealAmout);
		inventory.RemoveItemFromInventoryByName("Bandage", unequip: true);
		Debug.Log("healing");
	}
}
