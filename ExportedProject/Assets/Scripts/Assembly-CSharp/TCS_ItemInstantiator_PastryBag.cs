using UnityEngine;

public class TCS_ItemInstantiator_PastryBag : MonoBehaviour
{
	public TCS_Pastry itemToInstantiate;

	private AM_Inventory inventory;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
	}

	public void Activation(TCS_Pastry pastry)
	{
		if (inventory.CheckInventorySpace())
		{
			TCS_Pastry tCS_Pastry = Object.Instantiate(itemToInstantiate);
			tCS_Pastry.name = itemToInstantiate.name;
			AM_Item component = tCS_Pastry.gameObject.GetComponent<AM_Item>();
			component.description = pastry.item.description;
			component.PickUpItem();
		}
	}
}
