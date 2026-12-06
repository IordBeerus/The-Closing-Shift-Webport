using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
	private AM_Inventory inventory;

	private InputController input;

	private KeyCode UseKey;

	private BatteryBar bar;

	[HideInInspector]
	public ConsumableSpawning spawnManager;

	[HideInInspector]
	public bool spawned;

	private bool showFullText;

	public bool dontSave;

	private void Start()
	{
		input = Singleton<InputController>.Instance;
		bar = BatteryBar.Instance;
		inventory = AM_Inventory.Instance;
		Load();
	}

	private string GetItemUniqueId()
	{
		return base.transform.position.x.ToString() + base.transform.position.y + base.transform.position.z + base.transform.name;
	}

	private void Load()
	{
		if (!spawned && ES3.KeyExists(GetItemUniqueId() + "BatteryPicked", SaveSystemManager.Instance.TempFile))
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Save()
	{
		if (!dontSave)
		{
			ES3.Save(GetItemUniqueId() + "BatteryPicked", value: true, SaveSystemManager.Instance.TempFile);
		}
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		if (InteractManager.InteractingObject == base.gameObject)
		{
			if (bar.batteryNum == bar.batteryIcons.Count)
			{
				showFullText = true;
				inventory.interactMessage.text = "Battery Full";
			}
			if (Input.GetKeyDown(UseKey) && bar.batteryNum != bar.batteryIcons.Count)
			{
				AudioSource.PlayClipAtPoint(inventory.pickupItem, base.transform.position);
				bar.GetBattery();
				if (spawnManager != null)
				{
					spawnManager.PickupItem(this);
				}
				Save();
				Object.Destroy(base.gameObject);
			}
		}
		else if (showFullText)
		{
			inventory.interactMessage.text = "";
			showFullText = false;
		}
	}
}
