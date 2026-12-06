using UnityEngine;

public class HaraeSystemManager : MonoBehaviour
{
	private AM_Inventory inventory;

	private PlayerController playerCtrl;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
		playerCtrl = Singleton<PlayerController>.Instance;
	}

	private void Update()
	{
		Harae();
		CheckPlayerRun();
	}

	private void CheckPlayerRun()
	{
		if (playerCtrl.run && inventory.isUsingHarae)
		{
			inventory.UnequipItem();
		}
	}

	private void Harae()
	{
		if (playerCtrl.run)
		{
			CheckPlayerRun();
			return;
		}
		if (Input.GetKeyDown(inventory.HaraeKey))
		{
			if (inventory.ItemsInInventory.Count < 1)
			{
				return;
			}
			if (!inventory.isUsingHarae)
			{
				if (inventory.CheckIfItemExists("Harae") > -1)
				{
					inventory.selectedItem = inventory.CheckIfItemExists("Harae");
					inventory.EquipItem(muteSfx: false);
					inventory.isUsingHarae = true;
				}
			}
			else
			{
				inventory.isUsingHarae = false;
			}
		}
		if (Input.GetAxis("Mouse ScrollWheel") != 0f)
		{
			inventory.isUsingHarae = false;
		}
	}
}
