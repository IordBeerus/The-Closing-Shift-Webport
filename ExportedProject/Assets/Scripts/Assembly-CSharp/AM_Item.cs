using System.Collections;
using I2.Loc;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Localize), typeof(Collider))]
public class AM_Item : MonoBehaviour
{
	public delegate void Delegate_OnPickup(AM_Item item);

	public delegate void OnRepickup(AM_Item item);

	[HideInInspector]
	public PlayerController player;

	[HideInInspector]
	public Transform playerCam;

	[Space]
	public bool loadSave = true;

	public int numOfUses = 1;

	public bool billboard;

	public bool rotateItem;

	public bool rotateInventory = true;

	private float rotateSpd = 4f;

	[Space]
	public bool repeatPickupEvent;

	protected bool pickupEventActivated;

	public UnityEvent OnPickup;

	public Delegate_OnPickup delegateOnPickup;

	public OnRepickup onRepickup;

	[Header("Item Description")]
	public bool localize = true;

	private string itemDescNotif = "Add a I2Localize. 1st line = title, 2 = desc, 3 = equipmsg, 4 = faileduse";

	public string title;

	[TextArea]
	public string description;

	[Header("Events when equipped")]
	public bool localizeEquippedMsg = true;

	public string equippedMessage;

	public UnityEvent BringoutEvent;

	public bool toggleOnHold;

	public bool reqItemInInventory;

	public string reqItemName;

	public string reqItemFailMsg;

	public bool removeReqItemOnUse;

	public bool removeItemInHand;

	public UnityEvent OnUse;

	public UnityEvent OnEquiptUse;

	public UnityEvent OnEquiptReuse;

	public bool iconSettings;

	public float appearDis = 4f;

	public bool seeThroughWalls;

	public Vector3 posOffset = new Vector3(0f, 0.2f, 0f);

	public bool offsetSettings;

	public Vector3 inHandPos;

	public Vector3 inHandRot;

	public float inHandScale = 1f;

	public Vector3 inventoryPos;

	public Vector3 inventoryRot;

	public float inventoryScale = 1f;

	public float dropHeight;

	public Vector3 originalScale;

	public bool dontChangeOriginalScale;

	public bool pocketItem;

	public bool isInHand;

	public bool isInInventory;

	public bool isDropped;

	public bool clearIcons;

	public int inInventoryIndex;

	protected AM_Inventory inventory;

	private bool used;

	private bool broughtOut;

	private bool itemInfo;

	private bool noEquippedMsg;

	[HideInInspector]
	public GameObject plane;

	private Renderer planeRend;

	private Collider col;

	private float playerDist;

	private float distToPlayer;

	private GameObject iconParent;

	private InteractManager intManager;

	private Coroutine missingReqItemCo;

	private InputController input;

	private KeyCode ItemUseKey;

	private KeyCode InteractKey;

	private LayerMask ItemHandLayer;

	private string[] locList;

	[HideInInspector]
	public bool haveBeenPicked;

	public void GetInHandRotNPos()
	{
		inHandPos = base.transform.localPosition;
		inHandRot = base.transform.localEulerAngles;
		inHandScale = base.transform.localScale.x;
	}

	public void GetInventoryRotNPos()
	{
		inventoryPos = base.transform.localPosition;
		inventoryRot = base.transform.localEulerAngles;
		inventoryScale = base.transform.localScale.x;
	}

	public virtual void Start()
	{
		player = Singleton<PlayerController>.Instance;
		playerCam = Singleton<HFPS_GameManager>.Instance.PlayerCamera.transform;
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		col = GetComponent<Collider>();
		inventory = AM_Inventory.Instance;
		input = Singleton<InputController>.Instance;
		ItemHandLayer = LayerMask.NameToLayer(inventory.itemHandLayer);
		if (!dontChangeOriginalScale)
		{
			originalScale = base.transform.localScale;
		}
		if (localize)
		{
			string mTranslation = GetComponent<Localize>().mTranslation;
			locList = mTranslation.Split('\n');
			UpdateLocalization();
		}
		Load();
	}

	private string GetItemUniqueId()
	{
		return base.transform.position.x.ToString() + base.transform.position.y + base.transform.position.z + base.transform.name;
	}

	private void Load()
	{
		if (loadSave && !isDropped)
		{
			StartCoroutine(DelayAFrame());
		}
	}

	private IEnumerator DelayAFrame()
	{
		yield return 0;
		if (!isInHand && !isInInventory)
		{
			if (ES3.KeyExists(GetItemUniqueId() + "ItemPicked", SaveSystemManager.Instance.TempFile))
			{
				bool flag = ES3.Load<bool>(GetItemUniqueId() + "ItemPicked", SaveSystemManager.Instance.TempFile);
				base.gameObject.SetActive(!flag);
				Debug.Log("Item loaded: " + !ES3.Load<bool>(GetItemUniqueId() + "ItemPicked") + GetItemUniqueId());
				numOfUses = ES3.Load(GetItemUniqueId() + "NumberOfUses", SaveSystemManager.Instance.TempFile, numOfUses);
				Save(ES3.Load<bool>(GetItemUniqueId() + "ItemPicked", SaveSystemManager.Instance.TempFile));
			}
			else if (ES3.KeyExists(GetItemUniqueId() + "ItemPicked", SaveSystemManager.Instance.CurrentFile))
			{
				bool flag2 = ES3.Load<bool>(GetItemUniqueId() + "ItemPicked", SaveSystemManager.Instance.CurrentFile);
				base.gameObject.SetActive(!flag2);
				numOfUses = ES3.Load(GetItemUniqueId() + "NumberOfUses", SaveSystemManager.Instance.CurrentFile, numOfUses);
				Save(ES3.Load<bool>(GetItemUniqueId() + "ItemPicked", SaveSystemManager.Instance.CurrentFile));
			}
			if (!base.gameObject.activeSelf)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	public void Save(bool pickedUpItem)
	{
		ES3.Save(GetItemUniqueId() + "ItemPicked", pickedUpItem, SaveSystemManager.Instance.TempFile);
		ItemManager.Instance.Save();
	}

	private void UpdateLocalization()
	{
		title = locList[0];
		if (locList.Length > 1)
		{
			description = locList[1];
			if (equippedMessage != "" && localizeEquippedMsg)
			{
				equippedMessage = locList[2];
			}
			if (reqItemFailMsg != "" && localizeEquippedMsg)
			{
				reqItemFailMsg = locList[3];
			}
		}
	}

	private void ChangeObjectLayer()
	{
		if (isInHand && base.gameObject.layer != (int)ItemHandLayer)
		{
			SetLayerRecursively(base.gameObject, ItemHandLayer);
		}
	}

	private void Update()
	{
		ChangeObjectLayer();
		RotateObject();
		if (input.HasInputs())
		{
			ItemUseKey = input.GetInput("Use Item");
			InteractKey = input.GetInput("Interact");
		}
		if (billboard && !pocketItem)
		{
			base.transform.LookAt(player.transform.position);
		}
		else if (billboard && pocketItem && isInInventory)
		{
			base.transform.LookAt(inventory.inventoryCam.transform.position);
		}
		IconUpdate();
		UseItemWhenEquiped();
		if (InteractManager.InteractingObject == base.gameObject)
		{
			if (!pocketItem)
			{
				if (title != "" && inventory.interactMessage.text == "")
				{
					itemInfo = true;
					inventory.interactMessage.text = title;
				}
				if (Input.GetKeyDown(InteractKey) && inventory.CheckInventorySpace())
				{
					PickUpItem();
				}
			}
		}
		else
		{
			if (itemInfo)
			{
				inventory.interactMessage.text = "";
				itemInfo = false;
			}
			if ((inventory.interactMessage.text == "" || inventory.interactMessage.text == reqItemFailMsg) && missingReqItemCo == null && equippedMessage != "" && pocketItem && !used && !noEquippedMsg && inventory.playerHand.gameObject.activeSelf)
			{
				inventory.interactMessage.text = equippedMessage;
			}
		}
	}

	private bool IsBlocked()
	{
		Vector3 direction = playerCam.transform.position - col.bounds.center;
		if (playerDist < appearDis)
		{
			if (Physics.Raycast(col.bounds.center, direction, playerDist, intManager.cullLayers))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private void IconUpdate()
	{
		if (iconParent != null)
		{
			iconParent.transform.position = col.bounds.center + posOffset;
		}
		playerDist = Vector3.Distance(col.bounds.center, playerCam.transform.position);
		if (!clearIcons && !pocketItem && !isInInventory && !isInHand)
		{
			if (!seeThroughWalls)
			{
				if (!IsBlocked() && playerDist < appearDis)
				{
					CreateIcon();
					if (plane != null)
					{
						iconParent.transform.LookAt(playerCam.transform.position);
					}
				}
				else
				{
					DestroyIcon();
				}
			}
			else
			{
				if (playerDist < appearDis)
				{
					CreateIcon();
				}
				else
				{
					DestroyIcon();
				}
				if (plane != null)
				{
					iconParent.transform.LookAt(playerCam.transform.position);
				}
			}
		}
		else
		{
			DestroyIcon();
		}
		if (!col.enabled)
		{
			DestroyIcon();
		}
		if (plane != null && iconParent != null)
		{
			iconParent.transform.localScale = intManager.size * playerDist * Vector3.one;
		}
	}

	protected void DestroyIcon()
	{
		if (plane != null)
		{
			Object.Destroy(iconParent);
			planeRend = null;
		}
	}

	private void CreateIcon()
	{
		if (iconParent == null)
		{
			iconParent = new GameObject("IconParent");
			iconParent.transform.position = base.transform.position;
			iconParent.transform.position = col.bounds.center + posOffset;
			plane = IconCreator.CreatePlane(intManager.size, intManager.size, collider: false, intManager.iconMat);
			plane.transform.parent = iconParent.transform;
			plane.transform.localPosition = Vector3.zero;
			planeRend = plane.GetComponent<MeshRenderer>();
			plane.transform.localPosition = new Vector3(0f - intManager.size / 2f, 0f - intManager.size / 2f, -0.05f);
			plane.layer = LayerMask.NameToLayer("Icon");
		}
	}

	private void OnDisable()
	{
		if (plane != null)
		{
			plane.SetActive(value: false);
		}
		if (inventory != null)
		{
			inventory.interactMessage.text = "";
		}
	}

	private void OnEnable()
	{
		if (plane != null)
		{
			plane.SetActive(value: true);
		}
	}

	private void RotateObject()
	{
		if (rotateItem && pocketItem)
		{
			Transform transform = inventory.ItemSlots[inventory.selectedItem].transform;
			if (rotateInventory)
			{
				transform.Rotate(0f, rotateSpd * Time.deltaTime * 9f, 0f, Space.Self);
			}
		}
		else if (rotateItem && !pocketItem)
		{
			base.transform.Rotate(0f, rotateSpd * Time.deltaTime * 9f, 0f, Space.World);
		}
	}

	public virtual void PickUpItem()
	{
		if (delegateOnPickup != null)
		{
			delegateOnPickup(this);
		}
		if (inventory == null)
		{
			Start();
		}
		if (inventory.CheckInventorySpace())
		{
			if (equippedMessage != "")
			{
				inventory.interactMessage.text = equippedMessage;
			}
			if (!pickupEventActivated)
			{
				OnPickup?.Invoke();
			}
			if (!repeatPickupEvent)
			{
				pickupEventActivated = true;
			}
			if (onRepickup != null)
			{
				onRepickup(this);
			}
			DestroyIcon();
			clearIcons = true;
			haveBeenPicked = true;
			isDropped = false;
			AudioSource.PlayClipAtPoint(inventory.pickupItem, player.transform.position);
			StoreItemInInventory(this);
			EquipItem(this);
			Save(pickedUpItem: true);
		}
	}

	public void UseItem(bool itemPlaced)
	{
		OnUse?.Invoke();
		numOfUses--;
		ES3.Save(GetItemUniqueId() + "NumberOfUses", numOfUses, SaveSystemManager.Instance.TempFile);
		if (numOfUses < 1)
		{
			inventory.RemoveItemFromInventory(inInventoryIndex, unequipItem: true);
		}
	}

	protected void EquipItem(AM_Item item)
	{
		inventory.UnequipItem();
		GameObject obj = Object.Instantiate(item.gameObject, inventory.playerHand.transform);
		obj.transform.localPosition = inHandPos;
		obj.transform.localEulerAngles = inHandRot;
		obj.transform.localScale = inHandScale * Vector3.one;
		obj.name = item.name;
		AM_Item component = obj.GetComponent<AM_Item>();
		component.isInHand = true;
		component.isInInventory = false;
		component.rotateItem = false;
		component.pocketItem = true;
		inventory.itemInHand = component;
	}

	protected void StoreItemInInventory(AM_Item item)
	{
		inventory.ItemsInInventory.Add(item);
		for (int i = 0; i < inventory.ItemSlots.Count; i++)
		{
			if (!pocketItem && inventory.ItemSlots[i].transform.childCount < 1)
			{
				item.transform.parent = inventory.ItemSlots[i].transform;
				SetLayerRecursively(item.gameObject, LayerMask.NameToLayer(inventory.itemInventoryLayer));
				item.dontChangeOriginalScale = true;
				item.pocketItem = true;
				item.isInInventory = true;
				item.isInHand = false;
				item.rotateItem = true;
				item.transform.localEulerAngles = inventoryRot;
				item.transform.localPosition = inventoryPos;
				item.transform.localScale = inventoryScale * Vector3.one;
				item.inInventoryIndex = i;
				inInventoryIndex = i;
				pocketItem = true;
			}
		}
	}

	public void DisableEquippedMsg()
	{
		noEquippedMsg = true;
	}

	public void EnableEquippedMsg()
	{
		noEquippedMsg = false;
	}

	private void UseItemWhenEquiped()
	{
		if ((bool)inventory.itemInHand)
		{
			if (!(base.transform == inventory.itemInHand.transform))
			{
				return;
			}
			if (Input.GetKeyDown(ItemUseKey))
			{
				if (!used)
				{
					if (reqItemInInventory)
					{
						if (inventory.interactMessage.text != equippedMessage)
						{
							return;
						}
						UseItemInInventory();
					}
					else
					{
						OnEquiptUse?.Invoke();
						if (equippedMessage != "")
						{
							inventory.interactMessage.text = "";
						}
						used = true;
					}
				}
				else
				{
					OnEquiptReuse?.Invoke();
					used = false;
				}
			}
			if (Input.GetKeyUp(ItemUseKey) && toggleOnHold)
			{
				OnEquiptReuse?.Invoke();
				used = false;
			}
			if (!broughtOut)
			{
				broughtOut = true;
				BringoutEvent?.Invoke();
			}
		}
		else
		{
			broughtOut = false;
			used = false;
		}
	}

	private IEnumerator ReqItemMissingText()
	{
		inventory.interactMessage.text = reqItemFailMsg;
		yield return new WaitForSeconds(4f);
		missingReqItemCo = null;
		if (inventory.interactMessage.text == reqItemFailMsg)
		{
			inventory.interactMessage.text = equippedMessage;
		}
	}

	public void UseItemInInventory()
	{
		if (inventory.FindItemInInventory(reqItemName) == -1)
		{
			AudioSource.PlayClipAtPoint(inventory.reqItemMissing, base.transform.position);
			if (missingReqItemCo == null)
			{
				missingReqItemCo = StartCoroutine(ReqItemMissingText());
				return;
			}
			StopCoroutine(missingReqItemCo);
			missingReqItemCo = StartCoroutine(ReqItemMissingText());
		}
		else
		{
			if (removeReqItemOnUse)
			{
				inventory.RemoveItemFromInventory(inInventoryIndex, unequipItem: false);
			}
			StartCoroutine(WaitForNextFrame());
		}
	}

	private IEnumerator WaitForNextFrame()
	{
		yield return new WaitForSeconds(0f);
		OnEquiptUse?.Invoke();
		used = true;
		if (equippedMessage != "")
		{
			inventory.interactMessage.text = "";
		}
		if (removeItemInHand)
		{
			inventory.RemoveItemFromInventory(inInventoryIndex, unequipItem: true);
		}
		AudioSource.PlayClipAtPoint(inventory.reqItemCombine, base.transform.position);
	}

	public void SetLayerRecursively(GameObject go, int layerNumber)
	{
		go.layer = layerNumber;
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layerNumber;
		}
	}
}
