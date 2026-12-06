using UnityEngine;

public class Item
{
	public int ID { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public ItemType itemType { get; set; }

	public Sprite itemSprite { get; set; }

	public GameObject dropObject { get; set; }

	public GameObject packDropObject { get; set; }

	public bool isStackable { get; set; }

	public bool isUsable { get; set; }

	public bool isCombinable { get; set; }

	public bool isDroppable { get; set; }

	public bool canInspect { get; set; }

	public bool canBindShortcut { get; set; }

	public bool combineGetItem { get; set; }

	public bool combineNoRemove { get; set; }

	public bool combineGetSwItem { get; set; }

	public bool useItemSwitcher { get; set; }

	public AudioClip useSound { get; set; }

	public AudioClip combineSound { get; set; }

	public float soundVolume { get; set; }

	public int maxItemCount { get; set; }

	public int useSwitcherID { get; set; }

	public int healAmount { get; set; }

	public InventoryScriptable.ItemMapper.CombineSettings[] combineSettings { get; set; }

	public Item()
	{
		ID = 0;
	}

	public Item(int itemId, InventoryScriptable.ItemMapper mapper)
	{
		ID = itemId;
		Title = mapper.Title;
		Description = mapper.Description;
		itemType = mapper.itemType;
		itemSprite = mapper.itemSprite;
		dropObject = mapper.dropObject;
		packDropObject = mapper.packDropObject;
		isStackable = mapper.itemToggles.isStackable;
		isUsable = mapper.itemToggles.isUsable;
		isCombinable = mapper.itemToggles.isCombinable;
		isDroppable = mapper.itemToggles.isDroppable;
		canInspect = mapper.itemToggles.canInspect;
		canBindShortcut = mapper.itemToggles.canBindShortcut;
		combineGetItem = mapper.itemToggles.CombineGetItem;
		combineNoRemove = mapper.itemToggles.CombineNoRemove;
		combineGetSwItem = mapper.itemToggles.CombineGetSwItem;
		useItemSwitcher = mapper.itemToggles.UseItemSwitcher;
		useSound = mapper.itemSounds.useSound;
		combineSound = mapper.itemSounds.combineSound;
		soundVolume = mapper.itemSounds.soundVolume;
		maxItemCount = mapper.itemSettings.maxItemCount;
		useSwitcherID = mapper.itemSettings.useSwitcherID;
		healAmount = mapper.itemSettings.healAmount;
		combineSettings = mapper.combineSettings;
	}
}
