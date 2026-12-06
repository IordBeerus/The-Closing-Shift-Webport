using UnityEngine;
using UnityEngine.Events;

public class SP_UseItem : MonoBehaviour
{
	public string ItemName;

	public bool removeFromInventory = true;

	public bool repeatable;

	public bool disableDiaTgr = true;

	public AudioClip sfx;

	public UnityEvent UseEvent;

	private bool activated;

	private Icons icon;

	private DialogueTrigger diaTrigger;

	private void Start()
	{
		icon = GetComponent<Icons>();
		diaTrigger = GetComponent<DialogueTrigger>();
	}

	private void Update()
	{
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
		{
			UseItem();
		}
	}

	public void UseItem()
	{
		if (SP_Inventory.Instance.HoldingItem != null && SP_Inventory.Instance.HoldingItem == ItemName && !activated)
		{
			if (!repeatable)
			{
				activated = true;
			}
			if (sfx != null)
			{
				AudioSource.PlayClipAtPoint(sfx, base.transform.position);
			}
			UseEvent.Invoke();
			if (removeFromInventory)
			{
				Object.Destroy(SP_Inventory.Instance.HoldPos.transform.GetChild(0).gameObject);
			}
			if (icon != null)
			{
				icon.enabled = false;
			}
			if (diaTrigger != null && disableDiaTgr)
			{
				diaTrigger.enabled = false;
			}
		}
	}
}
