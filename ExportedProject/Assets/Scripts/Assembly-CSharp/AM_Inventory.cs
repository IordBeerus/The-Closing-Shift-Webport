using System.Collections;
using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class AM_Inventory : MonoBehaviour
{
	public delegate void UnequipItemDel();

	[Header("Player")]
	public PlayerController player;

	public MouseLook playerCam;

	[Space]
	public Camera inventoryCam;

	public Transform playerHand;

	public Transform refRot;

	public int SlotCount = 4;

	public List<GameObject> ItemSlots;

	public GameObject ItemSlotIcon;

	public List<GameObject> ItemSlotsIcons;

	public Text interactMessage;

	public string itemHandLayer = "Examine";

	public string itemInventoryLayer = "UI";

	public string itemDroppedLayer = "Interact";

	[Header("UI")]
	public CanvasGroup InventoryCanvasGroup;

	public CanvasGroup InventoryCanvasGroup2;

	public Text UITitle;

	public Text UIDescription;

	[Header("Audio")]
	public AudioClip dropItem;

	public AudioClip OpenNClose;

	public AudioClip rotateInventory;

	public AudioClip pickupItem;

	public AudioClip reqItemMissing;

	public AudioClip reqItemCombine;

	[Header("Misc")]
	public string inventoryFullText = "Pocket Full";

	[Header("Extra functions")]
	public bool isUsingFlashlight;

	public bool isUsingHarae;

	[Header("Inputs")]
	public KeyCode LeftKey;

	public KeyCode RightKey;

	public KeyCode InteractKey;

	public KeyCode DropKey;

	public KeyCode InventoryKey;

	public KeyCode LightKey;

	public KeyCode HaraeKey;

	public float TurnSpeed = 300f;

	[Header("Debug")]
	public AM_Item itemInHand;

	public int selectedItem;

	public bool InventoryIsOpen;

	public AM_Item lastDroppedItem;

	public bool isOpen;

	private bool isPressed;

	public bool isInventoryKeyLocked;

	public List<AM_Item> ItemsInInventory = new List<AM_Item>();

	public static AM_Inventory Instance;

	private Coroutine mashCo;

	private GameObject revolver;

	private Collider playerCol;

	private AudioSource AS;

	private HealthManager playerHealth;

	private DialogueManager diaManager;

	private InteractManager intManager;

	private ReadingMaterialsManager readMatManager;

	private HFPS_GameManager gameManager;

	private InputController input;

	public UnequipItemDel unequipItemDel;

	private bool inventoryFullTextShowing;

	private Quaternion _targetRotation = Quaternion.identity;

	public void SetBlendedEulerAngles(Vector3 angles)
	{
		_targetRotation = Quaternion.Euler(angles);
	}

	private void Awake()
	{
		AS = base.gameObject.AddComponent<AudioSource>();
		Instance = this;
		revolver = base.transform.GetChild(0).gameObject;
		for (int i = 0; i < SlotCount; i++)
		{
			InstantiateCircle(i, revolver.transform.position, 0.15f);
			SetupSlotIcons(i);
		}
	}

	private void InstantiateCircle(int i, Vector3 point, float radius)
	{
		float num = 360f / (float)SlotCount;
		Vector3 vector = Quaternion.AngleAxis((float)i * (0f - num), Vector3.up) * -base.transform.forward;
		Vector3 position = point + vector * radius;
		GameObject gameObject = new GameObject("Slot (" + i + ")");
		gameObject.transform.parent = revolver.transform;
		gameObject.transform.position = position;
		ItemSlots.Add(gameObject);
	}

	private void SetupSlotIcons(int i)
	{
		Transform transform = Object.Instantiate(ItemSlotIcon).transform;
		transform.SetParent(InventoryCanvasGroup.transform.GetChild(0));
		transform.position = ItemSlotIcon.transform.position;
		transform.rotation = ItemSlotIcon.transform.rotation;
		transform.localScale = ItemSlotIcon.transform.localScale;
		transform.gameObject.AddComponent<AM_ItemSlot>().slotIndex = i;
		ItemSlotsIcons.Add(transform.gameObject);
	}

	public void HoldItemGOChange(GameObject holdItemPos)
	{
		playerHand = holdItemPos.transform;
	}

	private void Start()
	{
		playerCol = player.GetComponent<Collider>();
		playerHealth = player.GetComponent<HealthManager>();
		diaManager = DialogueManager.Instance;
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		readMatManager = ReadingMaterialsManager.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		input = Singleton<InputController>.Instance;
		inventoryFullText = GetComponent<Localize>().mTranslation;
	}

	private void Update()
	{
		if (!CheckPlayerState())
		{
			return;
		}
		if (input.HasInputs())
		{
			LeftKey = input.GetInput("Left");
			RightKey = input.GetInput("Right");
			InteractKey = input.GetInput("Interact");
			DropKey = input.GetInput("Drop");
			InventoryKey = input.GetInput("Inventory");
			LightKey = input.GetInput("Light");
			HaraeKey = input.GetInput("Harae");
		}
		if (Input.GetKeyDown(InventoryKey) && !isPressed)
		{
			if (isInventoryKeyLocked)
			{
				return;
			}
			if (isOpen)
			{
				InventoryClose();
			}
			else
			{
				InventoryOpen();
			}
			isPressed = true;
		}
		else if (isPressed)
		{
			isPressed = false;
		}
		if (playerHealth.isDead && (bool)itemInHand)
		{
			UnequipItem();
		}
		revolver.transform.rotation = Quaternion.RotateTowards(revolver.transform.rotation, refRot.transform.rotation, TurnSpeed * Time.deltaTime);
		ItemDescription();
		if (InventoryIsOpen)
		{
			CanvasGroupShow(active: true);
			if (Input.GetKey(RightKey))
			{
				CounterClockWise(muteSfx: false);
			}
			if (Input.GetKey(LeftKey))
			{
				ClockWise(muteSfx: false);
			}
			if (Input.GetKeyDown(InteractKey) && !isPressed)
			{
				EquipItem(muteSfx: false);
				isPressed = true;
			}
			else if (isPressed)
			{
				isPressed = false;
			}
			if (Input.GetKeyDown(DropKey))
			{
				AM_Item component = ItemSlots[selectedItem].transform.GetChild(0).GetComponent<AM_Item>();
				Vector3 pos = player.transform.position + new Vector3(0f, 0.2f + component.dropHeight, 0f);
				DropItem(pos, Quaternion.identity);
			}
		}
		else
		{
			CanvasGroupShow(active: false);
			if (Input.GetKeyDown(DropKey))
			{
				Vector3 pos2 = player.transform.position + new Vector3(0f, 0.2f + itemInHand.dropHeight, 0f);
				DropItem(pos2, Quaternion.identity);
			}
			if (!gameManager.isPaused && !Input.GetKey(InteractManager.interactKey))
			{
				if (Input.GetAxis("Mouse ScrollWheel") > 0f)
				{
					ClockWise(muteSfx: true);
					EquipItem(muteSfx: true);
				}
				else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
				{
					CounterClockWise(muteSfx: true);
					EquipItem(muteSfx: true);
				}
			}
		}
		InventoryFull();
	}

	private void InventoryFull()
	{
		if (InteractManager.InteractingObject == null && inventoryFullTextShowing)
		{
			interactMessage.text = "";
			inventoryFullTextShowing = false;
		}
	}

	public void OnInventoryFull()
	{
		inventoryFullTextShowing = true;
		interactMessage.text = inventoryFullText;
		Debug.Log("showing full inventory");
	}

	public int CheckIfItemExists(string name)
	{
		if (ItemsInInventory.Count < 1)
		{
			return -1;
		}
		int result = -1;
		for (int i = 0; i < ItemsInInventory.Count; i++)
		{
			if (ItemsInInventory[i].name == name)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void DestroyFlashlight()
	{
		if (CheckIfItemExists("Flashlight") > -1)
		{
			RemoveItemFromInventoryByName("Flashlight", unequip: false);
		}
	}

	private void CanvasGroupShow(bool active)
	{
		InventoryCanvasGroup.gameObject.SetActive(active);
		InventoryCanvasGroup2.gameObject.SetActive(active);
		revolver.SetActive(active);
		playerHand.gameObject.SetActive(!active);
		diaManager.dialogueText.gameObject.SetActive(!active);
	}

	private bool CheckPlayerState()
	{
		if (gameManager.isPaused || readMatManager.reading || diaManager.dialogueShown || gameManager.isPlayerLocked)
		{
			if (gameManager.isPlayerLocked)
			{
				if (isOpen)
				{
					return true;
				}
				return false;
			}
			if (InventoryIsOpen)
			{
				InventoryClose();
			}
			return false;
		}
		return true;
	}

	public void LockInventory(bool lockInventory)
	{
		isInventoryKeyLocked = lockInventory;
	}

	public void InventoryClose()
	{
		isOpen = false;
		InventoryIsOpen = false;
		revolver.SetActive(value: false);
		UITitle.gameObject.SetActive(value: false);
		gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		AS.PlayOneShot(OpenNClose, 0.7f);
	}

	public void InventoryOpen()
	{
		gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
		interactMessage.text = "";
		isOpen = true;
		InventoryIsOpen = true;
		revolver.SetActive(value: true);
		UITitle.gameObject.SetActive(value: true);
		AS.PlayOneShot(OpenNClose, 0.7f);
		ReadjustSelectedItem();
	}

	private void ReadjustSelectedItem()
	{
		bool flag = false;
		if (ItemSlots[selectedItem].transform.childCount >= 1)
		{
			return;
		}
		for (int i = 0; i < ItemSlots.Count; i++)
		{
			if (ItemSlots[i].transform.childCount > 0)
			{
				flag = true;
				selectedItem = i;
				refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
				break;
			}
		}
		if (!flag)
		{
			selectedItem = 0;
			refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
		}
	}

	public void RemoveItemFromInventory(int index, bool unequipItem)
	{
		if (unequipItem)
		{
			UnequipItem();
		}
		if (ItemSlots[index].transform.childCount < 1)
		{
			return;
		}
		for (int i = 0; i < ItemsInInventory.Count; i++)
		{
			if (ItemsInInventory[i].inInventoryIndex == index)
			{
				ItemsInInventory.RemoveAt(i);
			}
		}
		Object.Destroy(ItemSlots[index].transform.GetChild(0).gameObject);
		ItemManager.Instance.Save();
	}

	public void DropItem(Vector3 pos, Quaternion rot)
	{
		AM_Item aM_Item = null;
		aM_Item = (lastDroppedItem = ((!InventoryIsOpen) ? itemInHand : ItemSlots[selectedItem].transform.GetChild(0).GetComponent<AM_Item>()));
		aM_Item.transform.parent = null;
		aM_Item.transform.position = pos;
		aM_Item.transform.rotation = rot;
		aM_Item.transform.localEulerAngles = aM_Item.inHandRot;
		aM_Item.transform.localScale = aM_Item.originalScale;
		aM_Item.SetLayerRecursively(aM_Item.gameObject, LayerMask.NameToLayer(itemDroppedLayer));
		aM_Item.pocketItem = false;
		aM_Item.rotateItem = false;
		aM_Item.isInHand = false;
		aM_Item.isInInventory = false;
		aM_Item.isDropped = true;
		aM_Item.clearIcons = false;
		RemoveItemFromInventory(aM_Item.inInventoryIndex, unequipItem: false);
		itemInHand = null;
		AudioSource.PlayClipAtPoint(dropItem, player.transform.position);
	}

	public void RemoveItemFromInventoryByName(string itemName, bool unequip)
	{
		for (int i = 0; i < ItemSlots.Count; i++)
		{
			if (ItemSlots[i].transform.childCount > 0 && ItemSlots[i].transform.GetChild(0).name == itemName)
			{
				RemoveItemFromInventory(i, unequip);
				break;
			}
		}
		ItemManager.Instance.Save();
	}

	public void RemoveItemFromInventoryByName(string itemName)
	{
		for (int i = 0; i < ItemSlots.Count; i++)
		{
			if (ItemSlots[i].transform.childCount > 0 && ItemSlots[i].transform.GetChild(0).name == itemName)
			{
				RemoveItemFromInventory(i, unequipItem: true);
				break;
			}
		}
		ItemManager.Instance.Save();
	}

	public int FindItemInInventory(string itemName)
	{
		for (int i = 0; i < ItemSlots.Count; i++)
		{
			if (ItemSlots[i].transform.childCount > 0 && ItemSlots[i].transform.GetChild(0).name == itemName)
			{
				return i;
			}
		}
		return -1;
	}

	public AM_Item GetItemWithIndex(int index)
	{
		if (ItemSlots[index].transform.childCount < 1)
		{
			return null;
		}
		return ItemSlots[index].transform.GetChild(0).GetComponent<AM_Item>();
	}

	public void UnequipItem()
	{
		if ((bool)itemInHand)
		{
			if (unequipItemDel != null)
			{
				unequipItemDel();
			}
			Object.Destroy(itemInHand.gameObject);
		}
	}

	public void EquipItem(bool muteSfx)
	{
		UnequipItem();
		InventoryClose();
		if (ItemSlots[selectedItem].transform.childCount > 0)
		{
			Transform child = ItemSlots[selectedItem].transform.GetChild(0);
			child.GetComponent<AM_Item>().SetLayerRecursively(child.gameObject, LayerMask.NameToLayer(itemInventoryLayer));
			child.gameObject.layer = LayerMask.NameToLayer(itemInventoryLayer);
			AM_Item component = Object.Instantiate(ItemSlots[selectedItem].transform.GetChild(0).gameObject, playerHand).GetComponent<AM_Item>();
			component.name = ItemSlots[selectedItem].transform.GetChild(0).name;
			component.transform.parent = playerHand.transform;
			component.transform.localPosition = component.inHandPos;
			component.transform.localEulerAngles = component.inHandRot;
			component.transform.localScale = component.inHandScale * Vector3.one;
			component.pocketItem = true;
			component.isInHand = true;
			component.isInInventory = false;
			itemInHand = component;
		}
		else if (!muteSfx)
		{
			AS.PlayOneShot(rotateInventory);
		}
	}

	private void CounterClockWise(bool muteSfx)
	{
		if (ItemsInInventory.Count < 1 || mashCo != null)
		{
			return;
		}
		if (!muteSfx)
		{
			AS.PlayOneShot(rotateInventory);
		}
		mashCo = StartCoroutine(ButtonDelay());
		if (ItemSlots.Count - 1 == selectedItem)
		{
			selectedItem = 0;
			refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
		}
		else
		{
			selectedItem++;
			refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
		}
		while (ItemSlots[selectedItem].transform.childCount < 1)
		{
			if (ItemSlots.Count - 1 == selectedItem)
			{
				selectedItem = 0;
				refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
			}
			else
			{
				selectedItem++;
				refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
			}
		}
	}

	private void ClockWise(bool muteSfx)
	{
		if (ItemsInInventory.Count < 1 || mashCo != null)
		{
			return;
		}
		if (!muteSfx)
		{
			AS.PlayOneShot(rotateInventory);
		}
		mashCo = StartCoroutine(ButtonDelay());
		if (selectedItem == 0)
		{
			selectedItem = ItemSlots.Count - 1;
			refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
		}
		else
		{
			selectedItem--;
			refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
		}
		while (ItemSlots[selectedItem].transform.childCount < 1)
		{
			if (selectedItem == 0)
			{
				selectedItem = ItemSlots.Count - 1;
				refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
			}
			else
			{
				selectedItem--;
				refRot.transform.localEulerAngles = new Vector3(0f, selectedItem * (360 / ItemSlots.Count), 0f);
			}
		}
	}

	private IEnumerator ButtonDelay()
	{
		yield return new WaitForSeconds(0.12f);
		mashCo = null;
	}

	private void ItemDescription()
	{
		if (ItemSlots[selectedItem].transform.childCount > 0)
		{
			AM_Item component = ItemSlots[selectedItem].transform.GetChild(0).GetComponent<AM_Item>();
			if (component != null)
			{
				UITitle.text = component.title;
				UIDescription.text = component.description;
			}
			else
			{
				UITitle.text = null;
				UIDescription.text = null;
			}
		}
		else
		{
			UITitle.text = null;
			UIDescription.text = null;
		}
	}

	public bool CheckInventorySpace()
	{
		bool num = ItemSlots.Any((GameObject x) => x.transform.childCount < 1);
		if (!num)
		{
			OnInventoryFull();
		}
		return num;
	}

	public void CloneNPickUp(AM_Item newItem)
	{
		string text = newItem.name;
		GameObject obj = Object.Instantiate(newItem.gameObject);
		obj.name = text;
		obj.GetComponent<AM_Item>().PickUpItem();
	}
}
