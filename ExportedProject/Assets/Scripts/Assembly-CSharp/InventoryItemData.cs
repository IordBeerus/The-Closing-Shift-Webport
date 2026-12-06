using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItemData : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public Item item;

	public int itemID;

	public string itemTitle;

	public int m_amount;

	public int slotID;

	public int shortKey = -1;

	[HideInInspector]
	public bool selected;

	[HideInInspector]
	public bool isCombining;

	[HideInInspector]
	public bool isDisabled;

	[HideInInspector]
	public Text textAmount;

	private Inventory inventory;

	private Vector2 offset;

	private bool itemDrag;

	private void Start()
	{
		inventory = base.transform.root.GetComponent<HFPS_GameManager>().inventoryScript;
		base.transform.position = base.transform.parent.position;
	}

	private void Update()
	{
		textAmount = base.transform.parent.GetChild(0).GetChild(0).GetComponentInChildren<Text>();
		if ((bool)textAmount && !itemDrag)
		{
			if (item.itemType == ItemType.Bullets || item.itemType == ItemType.Weapon)
			{
				textAmount.text = m_amount.ToString();
			}
			else if (m_amount > 1)
			{
				textAmount.text = m_amount.ToString();
			}
			else if (m_amount == 1)
			{
				textAmount.text = "";
			}
			itemTitle = item.Title;
			itemID = item.ID;
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (item != null && !isDisabled)
		{
			itemDrag = true;
			offset = eventData.position - new Vector2(base.transform.position.x, base.transform.position.y);
			base.transform.SetParent(base.transform.parent.parent.parent);
			base.transform.position = eventData.position - offset;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			inventory.DeselectSelected();
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (item != null && !isDisabled)
		{
			base.transform.position = eventData.position;
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!isDisabled)
		{
			base.transform.SetParent(inventory.Slots[slotID].transform);
			base.transform.position = inventory.Slots[slotID].transform.position;
			GetComponent<CanvasGroup>().blocksRaycasts = true;
			itemDrag = false;
		}
	}

	private void OnDisable()
	{
		if (selected)
		{
			inventory.Deselect(slotID);
		}
	}
}
