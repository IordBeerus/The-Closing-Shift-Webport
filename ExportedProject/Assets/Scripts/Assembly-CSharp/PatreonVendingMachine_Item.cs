using UnityEngine;

public class PatreonVendingMachine_Item : MonoBehaviour
{
	private AM_Item item;

	private PatreonVendingMachine manager;

	private void Start()
	{
		item = GetComponent<AM_Item>();
		manager = PatreonVendingMachine.Instance;
	}

	private void Update()
	{
		if (item.isInHand || item.isInInventory)
		{
			base.name = "Food";
		}
	}
}
