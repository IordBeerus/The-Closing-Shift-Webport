using UnityEngine;

public class FlashlightSystem_Manager : MonoBehaviour
{
	public static FlashlightSystem_Manager Instance;

	public Transform TrackingPosition;

	private AM_Inventory inventory;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		inventory = AM_Inventory.Instance;
	}

	private void Update()
	{
		Flashlight();
	}

	private void Flashlight()
	{
		if (Input.GetKeyDown(inventory.LightKey))
		{
			if (inventory.ItemsInInventory.Count < 1)
			{
				return;
			}
			if (!inventory.isUsingFlashlight)
			{
				if (inventory.CheckIfItemExists("Flashlight") > -1)
				{
					inventory.selectedItem = inventory.CheckIfItemExists("Flashlight");
					inventory.EquipItem(muteSfx: false);
					inventory.isUsingFlashlight = true;
				}
			}
			else
			{
				inventory.isUsingFlashlight = false;
			}
		}
		if (Input.GetAxis("Mouse ScrollWheel") != 0f)
		{
			inventory.isUsingFlashlight = false;
		}
	}
}
