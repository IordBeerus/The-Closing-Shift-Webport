using UnityEngine;

public class AM_ItemSlot : MonoBehaviour
{
	private AM_Inventory inventory;

	public int slotIndex;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
	}

	private void Update()
	{
		base.transform.position = inventory.ItemSlots[slotIndex].transform.position;
		EnableIconWhenItemSelected();
	}

	private void EnableIconWhenItemSelected()
	{
		if (inventory.selectedItem == slotIndex)
		{
			base.transform.GetChild(0).gameObject.SetActive(value: true);
		}
		else
		{
			base.transform.GetChild(0).gameObject.SetActive(value: false);
		}
	}

	private void EnableIconWhenItemPresent()
	{
		if (inventory.ItemSlots[slotIndex].transform.childCount > 0)
		{
			base.transform.GetChild(0).gameObject.SetActive(value: true);
		}
		else
		{
			base.transform.GetChild(0).gameObject.SetActive(value: false);
		}
	}
}
