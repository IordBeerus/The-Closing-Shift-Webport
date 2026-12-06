using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Icons))]
public class SP_Item : MonoBehaviour
{
	[Tooltip("This only works when you run PickUp() via script")]
	public bool instantiate;

	public Vector3 posOffset;

	public Vector3 rotOffset;

	public UnityEvent pickupEvent;

	[Header("Drop offsets")]
	public Vector3 dropPos;

	public Vector3 dropRot;

	private Collider col;

	private Icons icon;

	private SP_Inventory inventory;

	private void Start()
	{
		icon = GetComponent<Icons>();
		inventory = SP_Inventory.Instance;
	}

	private void Update()
	{
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
		{
			if (inventory.HoldingItem == null)
			{
				PickUp();
			}
			else
			{
				inventory.InventoryFull();
			}
		}
	}

	public void PickUp()
	{
		if (icon == null)
		{
			GetComponent<Icons>();
		}
		if (icon != null)
		{
			icon.enabled = false;
		}
		if (inventory.PickupItemSound != null)
		{
			AudioSource.PlayClipAtPoint(inventory.PickupItemSound, base.transform.position);
		}
		col = GetComponent<Collider>();
		if (instantiate)
		{
			GameObject obj = Object.Instantiate(base.gameObject);
			obj.transform.parent = inventory.HoldPos.transform;
			obj.transform.localPosition = posOffset;
			obj.transform.localEulerAngles = rotOffset;
			obj.layer = 10;
			obj.name = base.name;
			obj.GetComponent<SP_Item>().instantiate = false;
			Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Default");
			}
		}
		else
		{
			base.transform.parent = inventory.HoldPos.transform;
			base.transform.localPosition = posOffset;
			base.transform.localEulerAngles = rotOffset;
			base.gameObject.layer = 10;
			Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Default");
			}
		}
		pickupEvent.Invoke();
		col.enabled = false;
	}

	public void DropItem()
	{
		if (col == null)
		{
			col = GetComponent<Collider>();
		}
		col.enabled = true;
		if (icon != null)
		{
			icon.enabled = true;
		}
		base.transform.parent = null;
		base.transform.position += dropPos;
		base.transform.eulerAngles = dropRot;
		base.gameObject.layer = 0;
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Default");
		}
	}

	public void GetItemPosNRot()
	{
		posOffset = base.transform.localPosition;
		rotOffset = base.transform.localEulerAngles;
	}
}
