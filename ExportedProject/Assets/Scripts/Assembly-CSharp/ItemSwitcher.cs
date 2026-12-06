using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSwitcher : MonoBehaviour
{
	private Inventory inventory;

	private HFPS_GameManager gameManager;

	public List<GameObject> ItemList = new List<GameObject>();

	public int currentItem = -1;

	public Animation WallDetectAnim;

	public string HideAnim;

	public string ShowAnim;

	[Header("Item On Start")]
	public bool startWithCurrentItem;

	public bool startWithoutAnimation;

	[Tooltip("The ItemID in Inventory Database. Keep -1 if it's not an Inventory Item.")]
	public int startingItemID = -1;

	[Header("Misc")]
	[Tooltip("ID must be always light object which you currently using!")]
	public int currentLightObject;

	[HideInInspector]
	public int weaponItem = -1;

	private bool hit;

	private bool handsFree;

	private bool switchItem;

	private bool isPressed;

	private int newItem;

	private bool antiSpam;

	private bool spam;

	private void Start()
	{
		inventory = base.transform.root.gameObject.GetComponentInChildren<ScriptManager>().GetScript<Inventory>();
		gameManager = base.transform.root.gameObject.GetComponentInChildren<ScriptManager>().GetScript<HFPS_GameManager>();
		if (startWithCurrentItem)
		{
			if (startingItemID > -1)
			{
				inventory.AddItem(startingItemID, 1);
			}
			if (!startWithoutAnimation)
			{
				SelectItem(currentItem);
			}
			else
			{
				ActivateItem(currentItem);
			}
		}
	}

	public void SelectItem(int id)
	{
		if (id != currentItem)
		{
			newItem = id;
			if (!CheckActiveItem())
			{
				SelectItem();
			}
			else
			{
				StartCoroutine(SwitchItem());
			}
		}
		else
		{
			DeselectItems();
		}
	}

	public void DeselectItems()
	{
		if (currentItem != -1)
		{
			ItemList[currentItem].GetComponent<ISwitcher>().Deselect();
		}
	}

	public void DisableItems()
	{
		if (currentItem != -1)
		{
			ItemList[currentItem].GetComponent<ISwitcher>().Disable();
		}
	}

	public int GetIDByObject(GameObject switcherObject)
	{
		return ItemList.IndexOf(switcherObject);
	}

	public GameObject GetCurrentItem()
	{
		if (currentItem != -1)
		{
			return ItemList[currentItem];
		}
		return null;
	}

	public bool IsBusy()
	{
		if (!base.transform.root.gameObject.GetComponentInChildren<ExamineManager>().isExamining)
		{
			return base.transform.root.gameObject.GetComponentInChildren<DragRigidbody>().CheckHold();
		}
		return true;
	}

	private bool CheckActiveItem()
	{
		for (int i = 0; i < ItemList.Count; i++)
		{
			if (ItemList[i].transform.GetChild(0).gameObject.activeSelf)
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerator SwitchItem()
	{
		switchItem = true;
		ItemList[currentItem].GetComponent<ISwitcher>().Deselect();
		yield return new WaitUntil(() => !ItemList[currentItem].transform.GetChild(0).gameObject.activeSelf);
		ItemList[newItem].GetComponent<ISwitcher>().Select();
		currentItem = newItem;
		switchItem = false;
	}

	private void SelectItem()
	{
		switchItem = true;
		ItemList[newItem].GetComponent<ISwitcher>().Select();
		currentItem = newItem;
		switchItem = false;
	}

	private void Update()
	{
		if (!gameManager.scriptManager.ScriptGlobalState)
		{
			return;
		}
		if (!gameManager.isGrabbed)
		{
			if (!antiSpam)
			{
				if (Input.GetAxis("Mouse ScrollWheel") < 0f && currentItem != -1)
				{
					DeselectItems();
				}
				if (Input.GetAxis("Mouse ScrollWheel") > 0f && weaponItem != -1)
				{
					MouseWHSelectWeapon();
				}
			}
			else if (!spam)
			{
				StartCoroutine(AntiSwitchSpam());
				spam = true;
			}
		}
		else
		{
			antiSpam = true;
		}
	}

	private void MouseWHSelectWeapon()
	{
		if (currentItem != weaponItem && (bool)ItemList[weaponItem].GetComponent<WeaponController>() && inventory.CheckSWIDInventory(weaponItem))
		{
			SelectItem(weaponItem);
		}
	}

	private IEnumerator AntiSwitchSpam()
	{
		antiSpam = true;
		yield return new WaitForSeconds(1f);
		antiSpam = false;
		spam = false;
	}

	private void FixedUpdate()
	{
		if (!CheckActiveItem() && !switchItem)
		{
			currentItem = -1;
		}
		if (!inventory.CheckSWIDInventory(weaponItem))
		{
			weaponItem = -1;
		}
	}

	private bool GetItemsActive()
	{
		bool result = true;
		for (int i = 0; i < ItemList.Count; i++)
		{
			if (ItemList[i].transform.GetChild(0).gameObject.activeSelf)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void ActivateItem(int switchID)
	{
		switchItem = true;
		ItemList[switchID].GetComponent<ISwitcher>().EnableItem();
		currentItem = switchID;
		newItem = switchID;
		switchItem = false;
	}

	public void FreeHands(bool free)
	{
		if (currentItem == -1)
		{
			return;
		}
		if (free && !handsFree)
		{
			WallDetectAnim.wrapMode = WrapMode.Once;
			WallDetectAnim.Play(HideAnim);
			if (ItemList[currentItem].GetComponent<ISwitcherWallHit>() != null)
			{
				ItemList[currentItem].GetComponent<ISwitcherWallHit>().OnWallHit(Hit: true);
			}
			handsFree = true;
		}
		else if (!free && handsFree)
		{
			WallDetectAnim.wrapMode = WrapMode.Once;
			WallDetectAnim.Play(ShowAnim);
			if (ItemList[currentItem].GetComponent<ISwitcherWallHit>() != null)
			{
				ItemList[currentItem].GetComponent<ISwitcherWallHit>().OnWallHit(Hit: false);
			}
			handsFree = false;
		}
	}

	private void OnDrawGizmosSelected()
	{
	}
}
