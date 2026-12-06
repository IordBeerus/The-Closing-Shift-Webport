using System.Linq;
using ThunderWire.Utility;
using UnityEngine;
using UnityEngine.UI;

public class InteractManager : MonoBehaviour
{
	public enum InteractType
	{
		FirstPerson = 0,
		ThirdPerson = 1
	}

	private InputController inputManager;

	private HFPS_GameManager gameManager;

	private ItemSwitcher itemSelector;

	private Inventory inventory;

	private Camera playerCam;

	private DynamicObject dynamicObj;

	private InteractiveItem interactItem;

	private UIObjectInfo objectInfo;

	public InteractType interactType;

	[Header("Raycast")]
	public float RaycastRange = 3f;

	public LayerMask cullLayers;

	public string InteractLayer;

	[Header("Crosshair")]
	private Image CrosshairUI;

	public int crosshairSize = 5;

	public int interactSize = 10;

	[Header("Icons")]
	public float size = 0.2f;

	public Material iconMat;

	[Header("Texts")]
	[Tooltip("Make sure you have included \"{0}\" to string")]
	public string PickupHintFormat = "You have taken a {0}";

	public string TakeText = "Take";

	public string UseText = "Use";

	public string UnlockText = "Unlock";

	public string GrabText = "Grab";

	public string DragText = "Drag";

	public string ExamineText = "Examine";

	public string RemoveText = "Remove";

	[HideInInspector]
	public bool isHeld;

	public bool inUse;

	[HideInInspector]
	public Ray playerAim;

	[HideInInspector]
	public GameObject RaycastObject;

	private GameObject LastRaycastObject;

	public KeyCode FireKey;

	public KeyCode PickupKey;

	public KeyCode InventoryKey;

	public static KeyCode interactKey;

	private string RaycastTag;

	private bool isPressed;

	private bool correctLayer;

	[Header("Debug")]
	public static GameObject InteractingObject;

	public bool hittingObj;

	public static InteractManager Instance;

	private CapsuleCollider playerCapsuleCol;

	private AnxietySystem anxietySystem;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		anxietySystem = AnxietySystem.Instance;
		inputManager = Singleton<InputController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		itemSelector = GetComponent<ScriptManager>().GetScript<ItemSwitcher>();
		playerCam = Camera.main;
		RaycastObject = null;
		dynamicObj = null;
		playerCapsuleCol = gameManager.Player.GetComponent<CapsuleCollider>();
	}

	private void Update()
	{
		if (inputManager.HasInputs())
		{
			FireKey = inputManager.GetInput("Interact");
			PickupKey = inputManager.GetInput("Pickup");
			InventoryKey = inputManager.GetInput("Inventory");
			interactKey = inputManager.GetInput("Interact");
		}
		InteractingObject = RaycastObject;
		if (InteractingObject == null)
		{
			hittingObj = false;
		}
		if (gameManager.PauseGamePanel.activeSelf || gameManager.PlayerDeadPanel.activeSelf || gameManager.isCamLocked)
		{
			hittingObj = false;
			RaycastObject = null;
			InteractingObject = null;
			return;
		}
		inventory = GetComponent<ScriptManager>().GetScript<Inventory>();
		if (Input.GetKey(FireKey) && (bool)RaycastObject && !isPressed && !isHeld && !inUse && !gameManager.inventoryOpen)
		{
			Interact(RaycastObject);
			isPressed = true;
		}
		if (Input.GetKeyUp(FireKey) && isPressed)
		{
			isPressed = false;
		}
		if (Input.GetKey(InventoryKey) && !isPressed)
		{
			isPressed = true;
		}
		if (Input.GetKeyUp(InventoryKey) && isPressed)
		{
			isPressed = false;
		}
		InteractTypes();
		if (!correctLayer)
		{
			gameManager.HideSprites(hideType.Interact);
			interactItem = null;
			RaycastObject = null;
			dynamicObj = null;
		}
		if (!RaycastObject)
		{
			gameManager.HideSprites(hideType.Interact);
			dynamicObj = null;
		}
	}

	private void InteractTypes()
	{
		if (interactType == InteractType.FirstPerson)
		{
			if (Physics.Raycast(playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out var hitInfo, RaycastRange, cullLayers))
			{
				ObjectHit(hitInfo);
			}
			else if ((bool)RaycastObject)
			{
				correctLayer = false;
			}
		}
		if (interactType == InteractType.ThirdPerson)
		{
			if (Physics.CapsuleCast(playerCapsuleCol.bounds.center + gameManager.Player.transform.up * playerCapsuleCol.height / 2f, playerCapsuleCol.bounds.center - gameManager.Player.transform.up * playerCapsuleCol.height / 2f, playerCapsuleCol.radius, gameManager.Player.transform.forward, out var hitInfo2, RaycastRange, cullLayers))
			{
				ObjectHit(hitInfo2);
			}
			else if ((bool)RaycastObject)
			{
				correctLayer = false;
			}
		}
	}

	private void ObjectHit(RaycastHit hit)
	{
		hittingObj = true;
		if (hit.collider.gameObject != RaycastObject)
		{
			gameManager.HideSprites(hideType.Interact);
		}
		RaycastObject = hit.collider.gameObject;
		RaycastTag = hit.collider.tag;
		correctLayer = true;
		if ((bool)RaycastObject.GetComponent<InteractiveItem>())
		{
			interactItem = RaycastObject.GetComponent<InteractiveItem>();
		}
		else
		{
			interactItem = null;
		}
		if ((bool)RaycastObject.GetComponent<DynamicObject>())
		{
			dynamicObj = RaycastObject.GetComponent<DynamicObject>();
		}
		else
		{
			dynamicObj = null;
		}
		if ((bool)RaycastObject.GetComponent<UIObjectInfo>())
		{
			objectInfo = RaycastObject.GetComponent<UIObjectInfo>();
		}
		else
		{
			objectInfo = null;
		}
		if ((bool)LastRaycastObject)
		{
			_ = LastRaycastObject == RaycastObject;
		}
		LastRaycastObject = RaycastObject;
		if ((bool)objectInfo && !string.IsNullOrEmpty(objectInfo.objectTitle))
		{
			gameManager.ShowInteractInfo(objectInfo.objectTitle);
		}
		if (!inUse)
		{
			if ((bool)dynamicObj)
			{
				if (dynamicObj.useType == Type_Use.Locked)
				{
					if (dynamicObj.CheckHasKey())
					{
						gameManager.ShowInteractSprite(1, UnlockText, FireKey);
					}
					else if (dynamicObj.interactType == Type_Interact.Mouse)
					{
						gameManager.ShowInteractSprite(1, DragText, FireKey);
					}
					else
					{
						gameManager.ShowInteractSprite(1, UseText, FireKey);
					}
				}
				else if (dynamicObj.interactType == Type_Interact.Mouse)
				{
					gameManager.ShowInteractSprite(1, DragText, FireKey);
				}
				else
				{
					gameManager.ShowInteractSprite(1, UseText, FireKey);
				}
			}
			else if ((bool)interactItem)
			{
				if (interactItem.showItemName && !string.IsNullOrEmpty(interactItem.ItemName))
				{
					gameManager.ShowInteractInfo(interactItem.ItemName);
				}
				if (RaycastTag != "GrabUse")
				{
					if (interactItem.ItemType == InteractiveItem.Type.OnlyExamine)
					{
						gameManager.ShowInteractSprite(1, ExamineText, PickupKey);
					}
					else if (interactItem.ItemType == InteractiveItem.Type.GenericItem)
					{
						if (interactItem.examineType != InteractiveItem.ExamineType.None)
						{
							gameManager.ShowInteractSprite(1, UseText, FireKey);
							gameManager.ShowInteractSprite(2, ExamineText, PickupKey);
						}
						else
						{
							gameManager.ShowInteractSprite(1, UseText, FireKey);
						}
					}
					else if (interactItem.examineType != InteractiveItem.ExamineType.None && interactItem.ItemType != InteractiveItem.Type.GenericItem)
					{
						gameManager.ShowInteractSprite(1, TakeText, FireKey);
						gameManager.ShowInteractSprite(2, ExamineText, PickupKey);
					}
					else if (interactItem.examineType == InteractiveItem.ExamineType.Paper)
					{
						gameManager.ShowInteractSprite(1, ExamineText, PickupKey);
					}
					else
					{
						gameManager.ShowInteractSprite(1, TakeText, FireKey);
					}
				}
				else if (interactItem.ItemType != InteractiveItem.Type.OnlyExamine)
				{
					gameManager.ShowInteractSprite(1, TakeText, FireKey);
					gameManager.ShowInteractSprite(2, GrabText, PickupKey);
				}
			}
			else if ((bool)RaycastObject.GetComponent<DynamicObjectPlank>())
			{
				gameManager.ShowInteractSprite(1, RemoveText, FireKey);
			}
			else if (RaycastTag == "Grab")
			{
				gameManager.ShowInteractSprite(1, GrabText, PickupKey);
			}
			else if ((bool)objectInfo)
			{
				gameManager.ShowInteractSprite(1, objectInfo.useText, FireKey);
			}
			else
			{
				gameManager.ShowInteractSprite(1, UseText, FireKey);
			}
		}
		if (anxietySystem != null && anxietySystem.inPanic)
		{
			RaycastObject = null;
			InteractingObject = null;
		}
	}

	public void CrosshairVisible(bool state)
	{
		if (state)
		{
			CrosshairUI.enabled = true;
		}
		else
		{
			CrosshairUI.enabled = false;
		}
	}

	public bool GetInteractBool()
	{
		if ((bool)RaycastObject)
		{
			return true;
		}
		return false;
	}

	public void Interact(GameObject InteractObject)
	{
		InteractiveItem component = interactItem;
		if (!interactItem && !component && (bool)InteractObject.GetComponent<InteractiveItem>())
		{
			component = InteractObject.GetComponent<InteractiveItem>();
		}
		if ((bool)component && component.ItemType == InteractiveItem.Type.OnlyExamine)
		{
			return;
		}
		if ((bool)InteractObject.GetComponent<Message>())
		{
			Message component2 = InteractObject.GetComponent<Message>();
			if (component2.messageType == Message.MessageType.Hint)
			{
				char[] source = component2.message.ToCharArray();
				if (source.Contains('{') && source.Contains('}'))
				{
					string replace = inputManager.GetInput(component2.message.GetBetween('{', '}')).ToString();
					component2.message = component2.message.ReplacePart('{', '}', replace);
				}
				gameManager.ShowHint(component2.message, component2.messageTime);
			}
			else if (component2.messageType == Message.MessageType.PickupHint)
			{
				gameManager.ShowHint(string.Format(PickupHintFormat, component2.message), component2.messageTime);
			}
			else if (component2.messageType == Message.MessageType.Message)
			{
				gameManager.AddMessage(component2.message);
			}
			else if (component2.messageType == Message.MessageType.ItemName)
			{
				gameManager.AddPickupMessage(component2.message);
			}
		}
		if ((bool)component)
		{
			Item item = new Item();
			bool flag = true;
			if (component.ItemType == InteractiveItem.Type.InventoryItem)
			{
				item = inventory.GetItem(component.InventoryID);
			}
			if (component.markLightObject)
			{
				itemSelector.currentLightObject = item.useSwitcherID;
			}
			if (component.ItemType == InteractiveItem.Type.GenericItem)
			{
				InteractEvent(InteractObject);
			}
			else if (component.ItemType == InteractiveItem.Type.BackpackExpand)
			{
				inventory.ExpandSlots(component.BackpackExpand);
				InteractEvent(InteractObject);
			}
			else if (component.ItemType == InteractiveItem.Type.InventoryItem)
			{
				if (inventory.CheckInventorySpace() || inventory.CheckItemInventory(component.InventoryID))
				{
					if (inventory.GetItemAmount(item.ID) < item.maxItemCount || item.maxItemCount == 0)
					{
						inventory.AddItem(component.InventoryID, component.Amount);
						InteractEvent(InteractObject);
						if (inventory.EquipOnGet)
						{
							InteractObject.GetComponent<InteractiveItem>();
							inventory.selectedID = inventory.GetItemSlotID(component.InventoryID);
							Debug.Log(inventory.GetItemSlotID(component.InventoryID).ToString());
							inventory.UseItem();
						}
					}
					else if (inventory.GetItemAmount(item.ID) >= item.maxItemCount)
					{
						gameManager.AddSingleMessage("You cannot carry more " + item.Title, "MaxItemCount");
						flag = false;
					}
				}
				else
				{
					gameManager.AddSingleMessage("No Inventory Space!", "NoSpace");
					flag = false;
				}
			}
			else if (component.ItemType == InteractiveItem.Type.ArmsItem)
			{
				if (inventory.CheckInventorySpace() || inventory.CheckItemInventory(component.InventoryID))
				{
					if (inventory.GetItemAmount(item.ID) < item.maxItemCount || item.maxItemCount == 0)
					{
						inventory.AddItem(component.InventoryID, component.Amount);
						if (component.pickupSwitch)
						{
							itemSelector.SelectItem(component.WeaponID);
						}
						if (item.itemType == ItemType.Weapon)
						{
							itemSelector.weaponItem = component.WeaponID;
						}
						InteractEvent(InteractObject);
					}
					else if (inventory.GetItemAmount(item.ID) >= item.maxItemCount)
					{
						gameManager.AddSingleMessage("You cannot carry more " + item.Title, "MaxItemCount");
						flag = false;
					}
				}
				else
				{
					gameManager.AddSingleMessage("No Inventory Space!", "NoSpace");
					flag = false;
				}
			}
			if (flag)
			{
				if (component.messageType == InteractiveItem.MessageType.Hint)
				{
					char[] source2 = component.Message.ToCharArray();
					if (source2.Contains('{') && source2.Contains('}'))
					{
						string replace2 = inputManager.GetInput(component.Message.GetBetween('{', '}')).ToString();
						component.Message = component.Message.ReplacePart('{', '}', replace2);
					}
					gameManager.ShowHint(component.Message, component.MessageTime, component.MessageTips);
				}
				if (component.messageType == InteractiveItem.MessageType.PickupHint)
				{
					gameManager.ShowHint(string.Format(PickupHintFormat, component.Message), component.MessageTime, component.MessageTips);
				}
				if (component.messageType == InteractiveItem.MessageType.Message)
				{
					gameManager.AddMessage(component.Message);
				}
				if (component.messageType == InteractiveItem.MessageType.ItemName)
				{
					gameManager.AddPickupMessage(component.Message);
				}
			}
		}
		else
		{
			InteractEvent(InteractObject);
		}
		component = null;
	}

	private void InteractEvent(GameObject InteractObject)
	{
		gameManager.HideSprites(hideType.Interact);
		InteractObject.SendMessage("UseObject", SendMessageOptions.DontRequireReceiver);
	}
}
