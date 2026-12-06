using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ThunderWire.Helpers;
using ThunderWire.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Inventory : Singleton<Inventory>
{
	public class ShortcutModel
	{
		public Item item;

		public KeyCode shortcutKey;

		public ShortcutModel(Item item, KeyCode key)
		{
			this.item = item;
			shortcutKey = key;
		}
	}

	[HideInInspector]
	public HFPS_GameManager gameManager;

	private ItemSwitcher switcher;

	private InventoryContainer currentContainer;

	private ObjectiveManager objectives;

	private UIFader fader;

	[HideInInspector]
	public List<GameObject> Slots = new List<GameObject>();

	[HideInInspector]
	public List<ShortcutModel> Shortcuts = new List<ShortcutModel>();

	[HideInInspector]
	public List<ContainerItemData> FixedContainerData = new List<ContainerItemData>();

	[HideInInspector]
	public List<ContainerItem> ContainterItemsCache = new List<ContainerItem>();

	private List<Item> AllItems = new List<Item>();

	private List<Item> ItemsCache = new List<Item>();

	[Tooltip("Database of all inventory items.")]
	public InventoryScriptable inventoryDatabase;

	[Header("Panels")]
	public GameObject ContainterPanel;

	public GameObject ItemInfoPanel;

	[Header("Contents")]
	public GameObject SlotsContent;

	public GameObject ContainterContent;

	[Space(7f)]
	public Text ItemLabel;

	public Text ItemDescription;

	public Text ContainerNameText;

	public Text ContainerEmptyText;

	public Text ContainerCapacityText;

	public Image InventoryNotification;

	public Button TakeBackButton;

	[Header("Contex Menu")]
	public GameObject contexMenu;

	public Button contexUse;

	public Button contexCombine;

	public Button contexExamine;

	public Button contexDrop;

	public Button contexStore;

	public Button contexShortcut;

	[Header("Inventory Prefabs")]
	public GameObject inventorySlot;

	public GameObject inventoryItem;

	public GameObject containerItem;

	[Header("Slot Settings")]
	public Sprite slotsNormal;

	public Sprite slotWithItem;

	public Sprite slotItemSelect;

	public Sprite slotItemOutline;

	[Header("Inventory Items")]
	public int slotAmount;

	public int cornerSlot;

	public int maxSlots = 16;

	[Header("Inventory Settings")]
	public KeyCode TakeBackKey = KeyCode.Mouse0;

	public int itemDropStrenght = 10;

	public Color slotDisabled = Color.white;

	private bool notiFade;

	private bool isPressed;

	private bool isKeyUp;

	private bool isFixed;

	private bool shortcutBind;

	private int selectedBind;

	[HideInInspector]
	public bool isStoring;

	public int selectedID;

	[HideInInspector]
	public int selectedSwitcherID = -1;

	private InputController inputControl;

	[Header("AkaManto Settings")]
	public bool EquipOnGet;

	public bool directionalPadInventory;

	private KeyCode LeftKey;

	private KeyCode RightKey;

	private KeyCode EquipKey;

	private KeyCode DropKey;

	private PointerEventData eventData;

	private bool setSelector;

	private ContainerItem selectedCoItem;

	public Item equippedItem;

	private int i;

	private int checkAvailableSlot;

	public ItemSwitcher GetSwitcher()
	{
		return switcher;
	}

	private void Awake()
	{
		if (!inventoryDatabase)
		{
			Debug.LogError("Inventory Database does not set!");
			return;
		}
		for (int i = 0; i < inventoryDatabase.ItemDatabase.Count; i++)
		{
			AllItems.Add(new Item(i, inventoryDatabase.ItemDatabase[i]));
		}
		for (int j = 0; j < slotAmount; j++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(inventorySlot);
			Slots.Add(gameObject);
			gameObject.GetComponent<InventorySlot>().inventory = this;
			gameObject.GetComponent<InventorySlot>().id = j;
			gameObject.transform.SetParent(SlotsContent.transform);
			gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
	}

	private void Start()
	{
		inputControl = Singleton<InputController>.Instance;
		gameManager = GetComponent<HFPS_GameManager>();
		objectives = GetComponent<ObjectiveManager>();
		fader = new UIFader();
		ItemLabel.text = "";
		ItemDescription.text = "";
		ShowContexMenu(show: false);
		ItemInfoPanel.SetActive(value: false);
		TakeBackButton.gameObject.SetActive(value: false);
		selectedID = -1;
	}

	private void DirectionalPadInventory()
	{
		if (gameManager.inventoryOpen && CheckInventoryEmpty())
		{
			if (!setSelector)
			{
				if (Slots[i].transform.childCount > 1)
				{
					Slots[i].GetComponent<InventorySlot>().OnPointerClick(eventData);
					setSelector = true;
				}
				i++;
			}
		}
		else
		{
			setSelector = false;
			i = 0;
		}
		if (inputControl.HasInputs())
		{
			LeftKey = inputControl.GetInput("Left");
			RightKey = inputControl.GetInput("Right");
			EquipKey = inputControl.GetInput("Use");
			DropKey = inputControl.GetInput("Drop");
		}
		if (!gameManager.inventoryOpen)
		{
			return;
		}
		if (Input.GetKeyDown(LeftKey))
		{
			if (selectedID != 0)
			{
				if (Slots[selectedID - 1].transform.childCount > 1)
				{
					Slots[selectedID - 1].GetComponent<InventorySlot>().OnPointerClick(eventData);
				}
				else
				{
					Slots[selectedID - 1].GetComponent<InventorySlot>().OnPointerClick(eventData);
				}
			}
			else if (Slots[slotAmount - 1].transform.childCount > 1)
			{
				Slots[slotAmount - 1].GetComponent<InventorySlot>().OnPointerClick(eventData);
			}
			else
			{
				Slots[slotAmount - 1].GetComponent<InventorySlot>().OnPointerClick(eventData);
			}
		}
		if (Input.GetKeyDown(RightKey))
		{
			if (selectedID != slotAmount - 1)
			{
				Slots[selectedID + 1].GetComponent<InventorySlot>().OnPointerClick(eventData);
			}
			else
			{
				Slots[0].GetComponent<InventorySlot>().OnPointerClick(eventData);
			}
		}
		if (Input.GetKeyDown(EquipKey))
		{
			UseSelectedItem();
		}
		if (Input.GetKeyDown(DropKey))
		{
			int index = selectedID;
			DropItemGround();
			Slots[index].GetComponent<InventorySlot>().OnPointerClick(eventData);
		}
	}

	private void Update()
	{
		if (directionalPadInventory)
		{
			DirectionalPadInventory();
		}
		if (!switcher)
		{
			switcher = gameManager.scriptManager.GetScript<ItemSwitcher>();
		}
		else
		{
			selectedSwitcherID = switcher.currentItem;
		}
		if (!gameManager.TabButtonPanel.activeSelf)
		{
			ShowContexMenu(show: false);
			ItemInfoPanel.SetActive(value: false);
			isStoring = false;
			shortcutBind = false;
			fader.fadeOut = true;
			ContainerItem[] componentsInChildren = ContainterContent.GetComponentsInChildren<ContainerItem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				UnityEngine.Object.Destroy(componentsInChildren[i].gameObject);
			}
			if ((bool)currentContainer)
			{
				currentContainer.isOpened = false;
				currentContainer = null;
			}
			ContainterPanel.SetActive(value: false);
			TakeBackButton.gameObject.SetActive(value: false);
			objectives.ShowObjectives(show: true);
			foreach (GameObject slot in Slots)
			{
				slot.GetComponent<InventorySlot>().isCombining = false;
				slot.GetComponent<InventorySlot>().isCombinable = false;
				slot.GetComponent<InventorySlot>().contexVisible = false;
			}
			StopAllCoroutines();
			InventoryNotification.gameObject.SetActive(value: false);
			notiFade = false;
		}
		if (currentContainer != null || isFixed)
		{
			if (isFixed)
			{
				selectedCoItem = ContainterItemsCache.SingleOrDefault((ContainerItem item) => item.IsSelected());
			}
			else if (currentContainer.IsSelecting())
			{
				selectedCoItem = currentContainer.GetSelectedItem();
			}
			else
			{
				selectedCoItem = null;
			}
			if (selectedCoItem != null)
			{
				TakeBackButton.gameObject.SetActive(value: true);
				Vector3 position = TakeBackButton.transform.position;
				position.y = selectedCoItem.transform.position.y;
				TakeBackButton.transform.position = position;
				if (TakeBackKey != KeyCode.Mouse0)
				{
					isKeyUp = true;
				}
				if (Input.GetKeyUp(TakeBackKey) && !isKeyUp)
				{
					isKeyUp = true;
				}
				else if (isKeyUp)
				{
					if (Input.GetKeyDown(TakeBackKey) && !isPressed)
					{
						TakeBackToInventory();
						isPressed = true;
						isKeyUp = false;
					}
					else if (isPressed)
					{
						isPressed = false;
					}
				}
			}
			else
			{
				if (!TakeBackButton.gameObject.GetComponent<UIRaycastEvent>().pointerEnter)
				{
					TakeBackButton.gameObject.SetActive(value: false);
				}
				isKeyUp = false;
			}
			if (!isFixed)
			{
				if (currentContainer.GetContainerCount() < 1)
				{
					ContainerEmptyText.text = currentContainer.containerName.TitleCase() + " is Empty!";
					ContainerEmptyText.gameObject.SetActive(value: true);
				}
				ContainerCapacityText.text = $"Capacity {currentContainer.GetContainerCount()}/{currentContainer.containerSpace}";
			}
			else
			{
				if (FixedContainerData.Count < 1)
				{
					ContainerEmptyText.gameObject.SetActive(value: true);
				}
				ContainerCapacityText.text = $"Items Count: {FixedContainerData.Count}";
			}
		}
		if (shortcutBind && selectedBind == selectedID && selectedBind > -1)
		{
			foreach (KeyCode value in Enum.GetValues(typeof(KeyCode)))
			{
				if (Input.GetKeyDown(value) && (value == KeyCode.Alpha1 || value == KeyCode.Alpha2 || value == KeyCode.Alpha3 || value == KeyCode.Alpha4))
				{
					ShortcutBind(Slots[selectedID].GetComponentInChildren<InventoryItemData>().item, value);
				}
			}
		}
		else
		{
			if (Shortcuts.Count > 0)
			{
				for (int num = 0; num < Shortcuts.Count; num++)
				{
					if (!CheckItemInventory(Shortcuts[num].item.ID))
					{
						Shortcuts.RemoveAt(num);
						break;
					}
					if (Input.GetKeyDown(Shortcuts[num].shortcutKey))
					{
						UseItem(Shortcuts[num].item);
					}
				}
			}
			fader.fadeOut = true;
			shortcutBind = false;
			selectedBind = -1;
		}
		if (!fader.fadeCompleted && notiFade)
		{
			Color color = InventoryNotification.color;
			Color color2 = InventoryNotification.transform.GetComponentInChildren<Text>().color;
			color.a = fader.GetFadeAlpha();
			color2.a = fader.GetFadeAlpha();
			InventoryNotification.color = color;
			InventoryNotification.transform.GetComponentInChildren<Text>().color = color2;
		}
		else
		{
			InventoryNotification.gameObject.SetActive(value: false);
			notiFade = false;
		}
	}

	public void DeselectContainerItem()
	{
		if (currentContainer != null && currentContainer.IsSelecting())
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	public void TakeBackToInventory()
	{
		if (!isFixed)
		{
			currentContainer.TakeBack();
		}
		else if (CheckInventorySpace())
		{
			GameObject obj = selectedCoItem.gameObject;
			AddItem(selectedCoItem.item.ID, selectedCoItem.amount);
			FixedContainerData.RemoveAll((ContainerItemData x) => x.item.ID == selectedCoItem.item.ID);
			ContainterItemsCache.RemoveAll((ContainerItem x) => x.item.ID == selectedCoItem.item.ID);
			UnityEngine.Object.Destroy(obj);
		}
		else
		{
			DeselectSelected();
			ShowNotification("No Space in Inventory!");
		}
		TakeBackButton.gameObject.SetActive(value: false);
		TakeBackButton.gameObject.GetComponent<UIRaycastEvent>().pointerEnter = false;
	}

	public void ShowInventoryContainer(InventoryContainer container, ContainerItemData[] containerItems, string name = "CONTAINER")
	{
		if (!string.IsNullOrEmpty(name))
		{
			ContainerNameText.text = name.ToUpper();
		}
		else
		{
			ContainerNameText.text = "CONTAINER";
		}
		if (containerItems.Length != 0)
		{
			ContainerEmptyText.gameObject.SetActive(value: false);
			foreach (ContainerItemData containerItemData in containerItems)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(containerItem, ContainterContent.transform);
				new ContainerItemData(containerItemData.item, containerItemData.amount);
				gameObject.GetComponent<ContainerItem>().item = containerItemData.item;
				gameObject.GetComponent<ContainerItem>().amount = containerItemData.amount;
				gameObject.name = "CoItem_" + containerItemData.item.Title.Replace(" ", "");
				ContainterItemsCache.Add(gameObject.GetComponent<ContainerItem>());
			}
		}
		else
		{
			ContainerEmptyText.text = name.TitleCase() + " is Empty!";
			ContainerEmptyText.gameObject.SetActive(value: true);
		}
		isFixed = false;
		currentContainer = container;
		objectives.ShowObjectives(show: false);
		ContainterPanel.SetActive(value: true);
		gameManager.ShowInventory();
		isStoring = true;
	}

	public Dictionary<int, int> GetFixedContainerData()
	{
		return FixedContainerData.ToDictionary((ContainerItemData x) => x.item.ID, (ContainerItemData x) => x.amount);
	}

	public void ShowFixedInventoryContainer(string name = "CONTAINER")
	{
		if (!string.IsNullOrEmpty(name))
		{
			ContainerNameText.text = name.ToUpper();
		}
		else
		{
			ContainerNameText.text = "CONTAINER";
		}
		if (FixedContainerData.Count > 0)
		{
			ContainerEmptyText.gameObject.SetActive(value: false);
			foreach (ContainerItemData fixedContainerDatum in FixedContainerData)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(containerItem, ContainterContent.transform);
				new ContainerItemData(fixedContainerDatum.item, fixedContainerDatum.amount);
				gameObject.GetComponent<ContainerItem>().item = fixedContainerDatum.item;
				gameObject.GetComponent<ContainerItem>().amount = fixedContainerDatum.amount;
				gameObject.name = "CoItem_" + fixedContainerDatum.item.Title.Replace(" ", "");
				ContainterItemsCache.Add(gameObject.GetComponent<ContainerItem>());
			}
		}
		else
		{
			ContainerEmptyText.text = name.TitleCase() + " is Empty!";
			ContainerEmptyText.gameObject.SetActive(value: true);
		}
		isFixed = true;
		objectives.ShowObjectives(show: false);
		ContainterPanel.SetActive(value: true);
		gameManager.ShowInventory();
		isStoring = true;
	}

	public void StoreSelectedItem()
	{
		if (!isFixed)
		{
			if (selectedID == -1 || !(currentContainer != null))
			{
				return;
			}
			InventoryItemData componentInChildren = Slots[selectedID].GetComponentInChildren<InventoryItemData>();
			if (currentContainer.ContainsItemID(componentInChildren.item.ID) && componentInChildren.item.isStackable)
			{
				currentContainer.AddItemAmount(componentInChildren.item, componentInChildren.m_amount);
				RemoveItemAll(componentInChildren.item.ID);
			}
			else if (currentContainer.GetContainerCount() < currentContainer.containerSpace)
			{
				ContainerEmptyText.gameObject.SetActive(value: false);
				currentContainer.StoreItem(componentInChildren.item, componentInChildren.m_amount);
				if (switcher.currentItem == componentInChildren.item.useSwitcherID)
				{
					switcher.DeselectItems();
				}
				RemoveItemAll(componentInChildren.item.ID);
			}
			else
			{
				ShowNotification("No Space in Container!");
				DeselectSelected();
			}
		}
		else
		{
			if (selectedID == -1)
			{
				return;
			}
			InventoryItemData itemData = Slots[selectedID].GetComponentInChildren<InventoryItemData>();
			if (FixedContainerData.Any((ContainerItemData item) => item.item.ID == itemData.item.ID) && itemData.item.isStackable)
			{
				FixedContainerData.SingleOrDefault((ContainerItemData item) => item.item.ID == itemData.item.ID).amount += itemData.m_amount;
				RemoveItemAll(itemData.item.ID);
				return;
			}
			ContainerEmptyText.gameObject.SetActive(value: false);
			StoreFixedContainerItem(itemData.item, itemData.m_amount);
			if (switcher.currentItem == itemData.item.useSwitcherID)
			{
				switcher.DeselectItems();
			}
			RemoveItemAll(itemData.item.ID);
		}
	}

	private void StoreFixedContainerItem(Item item, int amount)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(containerItem, ContainterContent.transform);
		new ContainerItemData(item, amount);
		gameObject.GetComponent<ContainerItem>().inventoryContainer = null;
		gameObject.GetComponent<ContainerItem>().item = item;
		gameObject.GetComponent<ContainerItem>().amount = amount;
		gameObject.name = "CoItem_" + item.Title.Replace(" ", "");
		FixedContainerData.Add(new ContainerItemData(item, amount));
		ContainterItemsCache.Add(gameObject.GetComponent<ContainerItem>());
	}

	public void BindShortcutItem()
	{
		for (int i = 0; i < Slots.Count; i++)
		{
			Slots[i].GetComponent<InventorySlot>().isSelected = false;
			Slots[i].GetComponent<InventorySlot>().contexVisible = false;
		}
		ShowContexMenu(show: false);
		ShowNotificationFixed("Select 1, 2, 3, 4 to bind item to a shortcut key.");
		selectedBind = selectedID;
		shortcutBind = true;
	}

	public void ShortcutBind(Item item, KeyCode kcode)
	{
		if (Shortcuts.Count > 0)
		{
			if (Shortcuts.All((ShortcutModel s) => s.item.ID != item.ID && s.shortcutKey != kcode))
			{
				Shortcuts.Add(new ShortcutModel(item, kcode));
				GetItemData(item).shortKey = ShortcutKeyToInt(kcode);
			}
			else
			{
				for (int num = 0; num < Shortcuts.Count; num++)
				{
					if (Shortcuts[num].item.ID == item.ID)
					{
						if (Shortcuts.Any((ShortcutModel s) => s.shortcutKey == kcode))
						{
							ShortcutModel shortcutModel = Shortcuts.SingleOrDefault((ShortcutModel s) => s.shortcutKey == kcode);
							shortcutModel.shortcutKey = Shortcuts[num].shortcutKey;
							GetItemData(shortcutModel.item).shortKey = ShortcutKeyToInt(Shortcuts[num].shortcutKey);
						}
						Shortcuts[num].shortcutKey = kcode;
						GetItemData(Shortcuts[num].item).shortKey = ShortcutKeyToInt(Shortcuts[num].shortcutKey);
						break;
					}
					if (Shortcuts[num].shortcutKey == kcode)
					{
						GetItemData(Shortcuts[num].item).shortKey = -1;
						GetItemData(item).shortKey = ShortcutKeyToInt(kcode);
						Shortcuts[num].item = item;
						break;
					}
				}
			}
		}
		else
		{
			Shortcuts.Add(new ShortcutModel(item, kcode));
			GetItemData(item).shortKey = ShortcutKeyToInt(kcode);
		}
		DeselectSelected();
		fader.fadeOut = true;
		shortcutBind = false;
	}

	private int ShortcutKeyToInt(KeyCode kcode)
	{
		return kcode switch
		{
			KeyCode.Alpha1 => 1, 
			KeyCode.Alpha2 => 2, 
			KeyCode.Alpha3 => 3, 
			KeyCode.Alpha4 => 4, 
			_ => -1, 
		};
	}

	public Item GetItem(int ID)
	{
		return (from item in inventoryDatabase.ItemDatabase
			where item.ID == ID
			select new Item(item.ID, item)).SingleOrDefault();
	}

	public void AddItemSlot(int slotID, int itemID, int amount)
	{
		Item item = GetItem(itemID);
		if (!CheckInventorySpace() && !CheckItemInventory(itemID))
		{
			return;
		}
		for (int i = 0; i < Slots.Count; i++)
		{
			if (i == slotID)
			{
				ItemsCache.Add(item);
				GameObject obj = UnityEngine.Object.Instantiate(inventoryItem, Slots[i].transform);
				InventoryItemData component = obj.GetComponent<InventoryItemData>();
				component.item = item;
				component.m_amount = amount;
				component.slotID = i;
				Slots[i].GetComponent<InventorySlot>().slotItem = item;
				Slots[i].GetComponent<InventorySlot>().itemData = component;
				Slots[i].transform.GetChild(0).GetComponent<Image>().sprite = slotItemOutline;
				Slots[i].GetComponent<Image>().sprite = slotWithItem;
				Slots[i].GetComponent<Image>().enabled = true;
				obj.GetComponent<Image>().sprite = item.itemSprite;
				obj.GetComponent<RectTransform>().position = Vector2.zero;
				obj.name = item.Title;
				break;
			}
		}
	}

	public void AddItem(int itemID, int amount)
	{
		Item item = GetItem(itemID);
		if (!CheckInventorySpace() && !CheckItemInventory(itemID))
		{
			return;
		}
		if (item.isStackable && CheckItemInventory(item) && GetItemData(item) != null)
		{
			GetItemData(item).m_amount += amount;
			return;
		}
		for (int i = 0; i < Slots.Count; i++)
		{
			if (Slots[i].transform.childCount == 1)
			{
				ItemsCache.Add(item);
				GameObject obj = UnityEngine.Object.Instantiate(inventoryItem, Slots[i].transform);
				InventoryItemData component = obj.GetComponent<InventoryItemData>();
				component.item = item;
				component.m_amount = amount;
				component.slotID = i;
				Slots[i].GetComponent<InventorySlot>().slotItem = item;
				Slots[i].GetComponent<InventorySlot>().itemData = component;
				Slots[i].transform.GetChild(0).GetComponent<Image>().sprite = slotItemOutline;
				Slots[i].GetComponent<Image>().sprite = slotWithItem;
				Slots[i].GetComponent<Image>().enabled = true;
				obj.GetComponent<Image>().sprite = item.itemSprite;
				obj.GetComponent<RectTransform>().position = Vector2.zero;
				obj.name = item.Title;
				break;
			}
		}
	}

	public void RemoveItem(int id)
	{
		Item itemToRemove = GetItem(id);
		int itemSlotID = GetItemSlotID(itemToRemove);
		Debug.Log(id);
		if (itemToRemove.isStackable && CheckItemInventory(itemToRemove))
		{
			InventoryItemData componentInChildren = Slots[itemSlotID].GetComponentInChildren<InventoryItemData>();
			componentInChildren.m_amount--;
			componentInChildren.textAmount.text = componentInChildren.m_amount.ToString();
			if (componentInChildren.m_amount <= 0)
			{
				UnityEngine.Object.Destroy(Slots[itemSlotID].transform.GetChild(1).gameObject);
				ItemsCache.RemoveAll((Item x) => x.ID == itemToRemove.ID);
				DeselectSelected();
			}
			if (componentInChildren.m_amount == 1)
			{
				componentInChildren.textAmount.text = "";
			}
		}
		else
		{
			UnityEngine.Object.Destroy(Slots[itemSlotID].transform.GetChild(1).gameObject);
			Slots[itemSlotID].transform.GetChild(0).GetComponent<Image>().sprite = slotsNormal;
			Slots[itemSlotID].transform.GetChild(0).GetComponent<Image>().color = Color.white;
			Slots[itemSlotID].GetComponent<Image>().enabled = false;
			ItemsCache.RemoveAll((Item x) => x.ID == itemToRemove.ID);
		}
	}

	public void RemoveItemAll(int ID)
	{
		Item itemRemove = GetItem(ID);
		if (CheckItemInventory(itemRemove))
		{
			UnityEngine.Object.Destroy(Slots[GetItemSlotID(itemRemove)].GetComponentInChildren<InventoryItemData>().gameObject);
			ItemsCache.RemoveAll((Item x) => x.ID == itemRemove.ID);
			DeselectSelected();
		}
	}

	public void RemoveItemAmount(int ID, int Amount)
	{
		Item item = GetItem(ID);
		if (CheckItemInventory(item))
		{
			InventoryItemData componentInChildren = Slots[GetItemSlotID(item)].GetComponentInChildren<InventoryItemData>();
			if (componentInChildren.m_amount > Amount)
			{
				componentInChildren.m_amount -= Amount;
				componentInChildren.transform.parent.GetChild(0).GetChild(0).GetComponent<Text>()
					.text = componentInChildren.m_amount.ToString();
			}
			else
			{
				RemoveItemAll(ID);
			}
		}
	}

	public void UseSelectedItem()
	{
		UseItem();
	}

	public void UseItem(Item item = null)
	{
		if (Slots[selectedID].transform.childCount < 2)
		{
			return;
		}
		Item item2 = item;
		if (item2 == null)
		{
			item2 = Slots[selectedID].GetComponentInChildren<InventoryItemData>().item;
		}
		equippedItem = item2;
		if (GetItemAmount(item2.ID) < 2 || item2.useItemSwitcher)
		{
			ShowContexMenu(show: false);
			if (item2.useItemSwitcher)
			{
				DeselectSelected();
			}
		}
		if (item2.itemType == ItemType.Heal)
		{
			gameManager.healthManager.ApplyHeal(item2.healAmount);
			if (!gameManager.healthManager.isMaximum)
			{
				if ((bool)item2.useSound)
				{
					Tools.PlayOneShot2D(Tools.MainCamera().transform.position, item2.useSound, item2.soundVolume);
				}
				RemoveItem(item2.ID);
			}
		}
		if (item2.itemType == ItemType.Light)
		{
			switcher.currentLightObject = item2.useSwitcherID;
		}
		if (item2.itemType == ItemType.Weapon || item2.useItemSwitcher)
		{
			switcher.SelectItem(item2.useSwitcherID);
			switcher.weaponItem = item2.useSwitcherID;
		}
	}

	public void DropItemGround()
	{
		if (Slots[selectedID].transform.childCount < 2)
		{
			return;
		}
		equippedItem = null;
		Item item = Slots[selectedID].GetComponentInChildren<InventoryItemData>().item;
		Transform inventoryDropPos = Tools.MainCamera().transform.parent.parent.GetComponent<PlayerFunctions>().inventoryDropPos;
		GameObject dropObject = GetDropObject(item);
		if ((item.itemType == ItemType.Weapon || item.useItemSwitcher) && switcher.currentItem == item.useSwitcherID)
		{
			switcher.DisableItems();
		}
		if (item.itemType == ItemType.Light && switcher.currentLightObject == item.useSwitcherID)
		{
			switcher.currentLightObject = -1;
		}
		GameObject gameObject = null;
		if (GetItemAmount(item.ID) >= 2 && item.itemType != ItemType.Weapon)
		{
			gameObject = UnityEngine.Object.Instantiate(item.packDropObject, inventoryDropPos.position, inventoryDropPos.rotation);
			gameObject.name = "PackDrop_" + dropObject.name;
			InteractiveItem component = gameObject.GetComponent<InteractiveItem>();
			if (string.IsNullOrEmpty(component.ItemName))
			{
				component.ItemName = "Sack of " + item.Title;
			}
			if (component.messageType != InteractiveItem.MessageType.None && string.IsNullOrEmpty(component.Message))
			{
				component.Message = "Sack of " + item.Title;
			}
			component.ItemType = InteractiveItem.Type.InventoryItem;
			component.InventoryID = item.ID;
		}
		else if (GetItemAmount(item.ID) == 1 || item.itemType == ItemType.Weapon)
		{
			gameObject = UnityEngine.Object.Instantiate(dropObject, inventoryDropPos.position, inventoryDropPos.rotation);
			gameObject.name = "Drop_" + dropObject.name;
		}
		Physics.IgnoreCollision(gameObject.GetComponent<Collider>(), Tools.MainCamera().transform.root.GetComponent<Collider>());
		gameObject.GetComponent<Rigidbody>().AddForce(Tools.MainCamera().transform.forward * (itemDropStrenght * 10));
		gameObject.GetComponent<InteractiveItem>().disableType = InteractiveItem.DisableType.Destroy;
		if ((bool)gameObject.GetComponent<SaveObject>())
		{
			UnityEngine.Object.Destroy(gameObject.GetComponent<SaveObject>());
		}
		if (GetItemAmount(item.ID) < 2 || item.useItemSwitcher || item.itemType == ItemType.Bullets)
		{
			ShowContexMenu(show: false);
		}
		if (GetItemAmount(item.ID) > 1)
		{
			gameObject.GetComponent<InteractiveItem>().Amount = GetItemAmount(item.ID);
			RemoveItemAll(item.ID);
		}
		else
		{
			RemoveItem(item.ID);
		}
	}

	public void CombineItem()
	{
		for (int i = 0; i < Slots.Count; i++)
		{
			Slots[i].GetComponent<InventorySlot>().isCombining = true;
			if (!IsCombineSlot(i))
			{
				Slots[i].GetComponent<Image>().color = slotDisabled;
				Slots[i].GetComponent<InventorySlot>().isCombinable = false;
			}
			else
			{
				Slots[i].GetComponent<InventorySlot>().isCombinable = true;
			}
		}
		ShowContexMenu(show: false);
	}

	private bool IsCombineSlot(int slotID)
	{
		InventoryScriptable.ItemMapper.CombineSettings[] combineSettings = Slots[selectedID].GetComponentInChildren<InventoryItemData>().item.combineSettings;
		foreach (InventoryScriptable.ItemMapper.CombineSettings combineSettings2 in combineSettings)
		{
			if (Slots[slotID].GetComponent<InventorySlot>().itemData != null && Slots[slotID].GetComponent<InventorySlot>().itemData.item.ID == combineSettings2.combineWithID)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasCombinePartner(Item Item)
	{
		InventoryScriptable.ItemMapper.CombineSettings[] combineSettings = Item.combineSettings;
		return ItemsCache.Any((Item item) => combineSettings.Any((InventoryScriptable.ItemMapper.CombineSettings combineSettings2) => item.ID == combineSettings2.combineWithID));
	}

	public void CombineWith(Item SecondItem, int slotID)
	{
		if (slotID == selectedID)
		{
			return;
		}
		Item item = Slots[selectedID].GetComponentInChildren<InventoryItemData>().item;
		InventoryScriptable.ItemMapper.CombineSettings[] combineSettings = item.combineSettings;
		int num = -1;
		int num2 = -1;
		InventoryScriptable.ItemMapper.CombineSettings[] array = combineSettings;
		foreach (InventoryScriptable.ItemMapper.CombineSettings combineSettings2 in array)
		{
			if (combineSettings2.combineWithID == SecondItem.ID)
			{
				num = combineSettings2.resultCombineID;
				num2 = combineSettings2.combineSwitcherID;
			}
		}
		for (int j = 0; j < Slots.Count; j++)
		{
			Slots[j].GetComponent<InventorySlot>().isCombining = false;
			Slots[j].GetComponent<InventorySlot>().isCombinable = false;
			Slots[j].GetComponent<Image>().color = Color.white;
		}
		if ((bool)item.combineSound)
		{
			Tools.PlayOneShot2D(Tools.MainCamera().transform.position, item.combineSound, item.soundVolume);
		}
		else if ((bool)SecondItem.combineSound)
		{
			Tools.PlayOneShot2D(Tools.MainCamera().transform.position, SecondItem.combineSound, SecondItem.soundVolume);
		}
		if (item.itemType == ItemType.ItemPart && item.isCombinable)
		{
			int useSwitcherID = GetItem(item.combineSettings[0].combineWithID).useSwitcherID;
			GameObject gameObject = switcher.ItemList[useSwitcherID];
			MonoBehaviour monoBehaviour = gameObject.GetComponents<MonoBehaviour>().SingleOrDefault((MonoBehaviour sc) => sc.GetType().GetField("CanReload") != null);
			if (monoBehaviour.GetType().GetField("CanReload") != null)
			{
				if (Parser.Convert<bool>(monoBehaviour.GetType().InvokeMember("CanReload", BindingFlags.GetField, null, monoBehaviour, null).ToString()))
				{
					gameObject.SendMessage("Reload", SendMessageOptions.DontRequireReceiver);
					RemoveItem(item.ID);
				}
				else
				{
					gameManager.AddMessage("Cannot reload yet!");
					DeselectSelected();
				}
			}
			else
			{
				Debug.Log(gameObject.name + " object does not have script with CanReload property!");
			}
		}
		else
		{
			if (!item.isCombinable)
			{
				return;
			}
			if (item.combineGetSwItem && num2 != -1 && num2 != -1)
			{
				switcher.SelectItem(num2);
			}
			if (item.combineGetItem && num != -1)
			{
				int itemAmount = GetItemAmount(item.ID);
				int itemAmount2 = GetItemAmount(SecondItem.ID);
				if (itemAmount < 2 && itemAmount2 >= 2)
				{
					if (!item.combineNoRemove)
					{
						StartCoroutine(WaitForRemoveAddItem(item, num));
					}
					else
					{
						AddItem(num, 1);
					}
				}
				if (itemAmount >= 2 && itemAmount2 < 2)
				{
					if (!SecondItem.combineNoRemove)
					{
						StartCoroutine(WaitForRemoveAddItem(SecondItem, num));
					}
					else
					{
						AddItem(num, 1);
					}
				}
				if (itemAmount < 2 && itemAmount2 < 2)
				{
					if (!item.combineNoRemove)
					{
						StartCoroutine(WaitForRemoveAddItem(item, num));
					}
					else
					{
						AddItem(num, 1);
					}
				}
				if (itemAmount >= 2 && itemAmount2 >= 2)
				{
					AddItem(num, 1);
				}
			}
			if (!item.combineNoRemove)
			{
				RemoveItem(item.ID);
			}
			if (!SecondItem.combineNoRemove)
			{
				RemoveItem(SecondItem.ID);
			}
		}
	}

	public void ExamineItem()
	{
		Item item = Slots[selectedID].GetComponentInChildren<InventoryItemData>().item;
		gameManager.TabButtonPanel.SetActive(value: false);
		gameManager.ShowCursor(state: false);
		if ((bool)item.dropObject && (bool)item.dropObject.GetComponent<InteractiveItem>())
		{
			gameManager.scriptManager.gameObject.GetComponent<ExamineManager>().ExamineObject(UnityEngine.Object.Instantiate(GetDropObject(item)));
		}
	}

	public GameObject GetDropObject(Item item)
	{
		return (from x in AllItems
			where x.ID == item.ID
			select x.dropObject).SingleOrDefault();
	}

	public void SetItemAmount(int ID, int Amount)
	{
		for (int i = 0; i < Slots.Count; i++)
		{
			if (Slots[i].transform.childCount > 1 && Slots[i].GetComponentInChildren<InventoryItemData>().item.ID == ID)
			{
				Slots[i].GetComponentInChildren<InventoryItemData>().m_amount = Amount;
			}
		}
	}

	public void ExpandSlots(int SlotsAmount)
	{
		int num = slotAmount + SlotsAmount;
		if (num > maxSlots)
		{
			gameManager.WarningMessage("Cannot carry more backpacks");
			return;
		}
		for (int i = slotAmount; i < num; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(inventorySlot);
			Slots.Add(gameObject);
			gameObject.GetComponent<InventorySlot>().inventory = this;
			gameObject.GetComponent<InventorySlot>().id = i;
			gameObject.transform.SetParent(SlotsContent.transform);
			gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
		slotAmount = num;
	}

	public bool CheckInventorySpace()
	{
		return Slots.Any((GameObject x) => x.transform.childCount < 2);
	}

	public bool CheckInventoryEmpty()
	{
		return Slots.Any((GameObject x) => x.transform.childCount > 1);
	}

	public bool CheckItemInventory(Item item)
	{
		return ItemsCache.Any((Item x) => x.ID == item.ID);
	}

	public bool CheckItemInventory(int ID)
	{
		return ItemsCache.Any((Item x) => x.ID == ID);
	}

	public bool CheckSWIDInventory(int SwitcherID)
	{
		return ItemsCache.Any((Item x) => x.useSwitcherID == SwitcherID);
	}

	private InventoryItemData GetItemData(Item item)
	{
		if (CheckItemInventory(item))
		{
			foreach (GameObject slot in Slots)
			{
				if ((bool)slot.GetComponentInChildren<InventoryItemData>() && slot.GetComponentInChildren<InventoryItemData>().item.ID == item.ID)
				{
					return slot.GetComponentInChildren<InventoryItemData>();
				}
			}
		}
		return null;
	}

	private GameObject GetItemSlotGO(Item item)
	{
		foreach (GameObject slot in Slots)
		{
			if ((bool)slot.GetComponentInChildren<InventoryItemData>() && slot.GetComponentInChildren<InventoryItemData>().item.ID == item.ID)
			{
				return slot;
			}
		}
		return null;
	}

	private int GetItemSlotID(Item item)
	{
		for (int i = 0; i < Slots.Count; i++)
		{
			if ((bool)Slots[i].GetComponentInChildren<InventoryItemData>() && Slots[i].GetComponentInChildren<InventoryItemData>().item.ID == item.ID)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetItemSlotID(int ID)
	{
		for (int i = 0; i < Slots.Count; i++)
		{
			if ((bool)Slots[i].GetComponentInChildren<InventoryItemData>() && Slots[i].GetComponentInChildren<InventoryItemData>().item.ID == ID)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetItemAmount(int itemID)
	{
		for (int i = 0; i < Slots.Count; i++)
		{
			if ((bool)Slots[i].GetComponentInChildren<InventoryItemData>() && Slots[i].GetComponentInChildren<InventoryItemData>().item.ID == itemID)
			{
				return Slots[i].GetComponentInChildren<InventoryItemData>().m_amount;
			}
		}
		return -1;
	}

	private IEnumerator WaitForRemoveAddItem(Item item, int combinedID)
	{
		yield return new WaitUntil(() => !CheckItemInventory(item));
		AddItem(combinedID, 1);
	}

	public void Deselect(int id)
	{
		Slots[id].GetComponent<Image>().color = Color.white;
		if (Slots[id].transform.childCount > 1)
		{
			Slots[id].GetComponentInChildren<InventoryItemData>().selected = false;
		}
		ItemLabel.text = "";
		ItemDescription.text = "";
		ShowContexMenu(show: false);
		selectedID = -1;
	}

	public void DeselectSelected()
	{
		for (int i = 0; i < Slots.Count; i++)
		{
			Slots[i].GetComponent<InventorySlot>().isCombining = false;
			Slots[i].GetComponent<InventorySlot>().isCombinable = false;
			Slots[i].GetComponent<InventorySlot>().isSelected = false;
			Slots[i].GetComponent<InventorySlot>().contexVisible = false;
		}
		if (selectedID != -1)
		{
			if ((bool)Slots[selectedID].GetComponentInChildren<InventoryItemData>())
			{
				Slots[selectedID].GetComponentInChildren<InventoryItemData>().selected = false;
			}
			Slots[selectedID].GetComponent<Image>().color = Color.white;
			TakeBackButton.gameObject.SetActive(value: false);
			ShowContexMenu(show: false);
			ItemLabel.text = "";
			ItemDescription.text = "";
			selectedID = -1;
		}
		if (ContainterItemsCache.Count > 0)
		{
			foreach (ContainerItem item in ContainterItemsCache)
			{
				item.Deselect();
			}
		}
		ItemInfoPanel.SetActive(value: false);
	}

	public void ShowContexMenu(bool show, Item item = null, int slot = -1, bool ctx_use = true, bool ctx_combine = true, bool ctx_examine = true, bool ctx_drop = true, bool ctx_shortcut = false, bool ctx_store = false)
	{
		if (show && item != null && slot > -1)
		{
			Vector3[] array = new Vector3[4];
			Slots[slot].GetComponent<RectTransform>().GetWorldCorners(array);
			int[] source = (from x in Enumerable.Range(0, maxSlots + 1)
				where x % cornerSlot == 0
				select x).ToArray();
			int value = slot + 1;
			if (!source.Contains(value))
			{
				contexMenu.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
				contexMenu.transform.position = array[2];
			}
			else
			{
				contexMenu.GetComponent<RectTransform>().pivot = new Vector2(1f, 1f);
				contexMenu.transform.position = array[1];
			}
		}
		if (!show)
		{
			contexUse.gameObject.SetActive(value: false);
			contexCombine.gameObject.SetActive(value: false);
			contexExamine.gameObject.SetActive(value: false);
			contexDrop.gameObject.SetActive(value: false);
			contexShortcut.gameObject.SetActive(value: false);
			contexStore.gameObject.SetActive(value: false);
		}
		else
		{
			contexUse.gameObject.SetActive(item.isUsable & ctx_use);
			contexCombine.gameObject.SetActive(item.isCombinable & ctx_combine);
			contexExamine.gameObject.SetActive(item.canInspect & ctx_examine);
			contexDrop.gameObject.SetActive(item.isDroppable & ctx_drop);
			contexShortcut.gameObject.SetActive(item.canBindShortcut & ctx_shortcut);
			contexStore.gameObject.SetActive(ctx_store);
		}
		if (item != null)
		{
			if ((item.isUsable || item.isCombinable || item.canInspect || item.isDroppable) | ctx_store)
			{
				contexMenu.SetActive(value: true);
			}
			else
			{
				contexMenu.SetActive(value: false);
			}
		}
		else
		{
			contexMenu.SetActive(show);
		}
	}

	public void ShowNotification(string text)
	{
		InventoryNotification.transform.GetComponentInChildren<Text>().text = text;
		InventoryNotification.gameObject.SetActive(value: true);
		notiFade = true;
		StartCoroutine(fader.StartFadeIO(InventoryNotification.color.a, 1.2f, 0.8f, 3f, 4f, UIFader.FadeOutAfter.Time));
	}

	public void ShowNotificationFixed(string text)
	{
		InventoryNotification.transform.GetComponentInChildren<Text>().text = text;
		InventoryNotification.gameObject.SetActive(value: true);
		notiFade = true;
		fader.fadeOut = false;
		StartCoroutine(fader.StartFadeIO(InventoryNotification.color.a, 1.2f, 0.8f, 3f));
	}
}
