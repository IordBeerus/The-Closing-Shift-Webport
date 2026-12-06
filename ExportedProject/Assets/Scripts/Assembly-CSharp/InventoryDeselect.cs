using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryDeselect : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private Inventory inventory;

	private void Awake()
	{
		inventory = base.transform.root.GetComponentInChildren<Inventory>();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		inventory.DeselectSelected();
	}
}
