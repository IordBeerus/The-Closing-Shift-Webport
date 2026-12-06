using UnityEngine;
using UnityEngine.Events;

public class AM_ItemInstantiator : MonoBehaviour
{
	public bool onInteract = true;

	public AM_Item itemToInstantiate;

	private AM_Inventory inventory;

	public UnityEvent onActivate;

	public AudioClip sfx;

	public bool locked;

	private void Start()
	{
		inventory = AM_Inventory.Instance;
	}

	private void Update()
	{
		if (!locked && onInteract && InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
		{
			Activation();
		}
	}

	public void Activation()
	{
		if (inventory.CheckInventorySpace() && inventory.CheckInventorySpace())
		{
			AM_Item aM_Item = Object.Instantiate(itemToInstantiate);
			aM_Item.name = itemToInstantiate.name;
			aM_Item.PickUpItem();
			onActivate?.Invoke();
			if (sfx != null)
			{
				AudioSource.PlayClipAtPoint(sfx, base.transform.position);
			}
		}
	}
}
