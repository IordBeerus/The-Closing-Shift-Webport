using System.Collections;
using UnityEngine;

public class DragRigidbody : MonoBehaviour
{
	private Camera playerCam;

	private HFPS_GameManager gameManager;

	private InteractManager interact;

	private InputController inputManager;

	private PlayerFunctions pfunc;

	private DelayEffect delay;

	private ItemSwitcher itemSwitcher;

	[Header("Main")]
	public LayerMask CullLayers;

	public string GrabLayerName = "Interact";

	public string GrabTag = "Grab";

	[Header("Settings")]
	public float ThrowStrength = 50f;

	public float DragSpeed = 10f;

	public float minDistanceZoom = 1.5f;

	public float maxDistanceZoom = 3f;

	public float maxDistanceGrab = 4f;

	public float spamWaitTime = 0.5f;

	private float PickupRange = 3f;

	private float distance;

	[Header("Other")]
	public float rotateSpeed = 10f;

	public float rotationDeadzone = 0.1f;

	public float objectZoomSpeed = 3f;

	[Space(7f)]
	public bool FreezeRotation = true;

	public bool enableObjectPull = true;

	public bool enableObjectRotation = true;

	public bool enableObjectZooming = true;

	public bool dragHideWeapon;

	public bool fixedHold;

	private Ray playerAim;

	private GameObject objectHeld;

	private GameObject objectRaycast;

	private bool GrabObject;

	private bool isObjectHeld;

	private bool isPressed;

	private bool throwPressed;

	private bool antiSpam;

	private Transform oldParent;

	private KeyCode rotateObject;

	private KeyCode GrabButton;

	private KeyCode ThrowButton;

	private void Awake()
	{
		delay = base.gameObject.transform.GetChild(0).GetChild(1).GetChild(0)
			.GetChild(0)
			.gameObject.GetComponent<DelayEffect>();
		interact = GetComponent<InteractManager>();
		inputManager = Singleton<InputController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		pfunc = GetComponent<PlayerFunctions>();
		playerCam = Camera.main;
		PickupRange = interact.RaycastRange;
	}

	private void Start()
	{
		itemSwitcher = GetComponent<ScriptManager>().GetScript<ItemSwitcher>();
		isObjectHeld = false;
		isPressed = false;
		objectHeld = null;
	}

	private void Update()
	{
		if ((bool)inputManager && inputManager.HasInputs())
		{
			GrabButton = inputManager.GetInput("Pickup");
			ThrowButton = inputManager.GetInput("Throw");
			rotateObject = inputManager.GetInput("Fire");
		}
		gameManager.isHeld = objectHeld;
		interact.isHeld = objectHeld;
		if (gameManager.isPaused)
		{
			return;
		}
		if ((bool)objectRaycast && !antiSpam)
		{
			if (Input.GetKeyDown(GrabButton) && !isPressed)
			{
				isPressed = true;
				GrabObject = !GrabObject;
			}
			else if (isPressed)
			{
				isPressed = false;
			}
		}
		if (GrabObject)
		{
			if (!isObjectHeld)
			{
				TryPickObject();
			}
			else
			{
				HoldObject();
			}
		}
		else if (isObjectHeld)
		{
			DropObject();
		}
		if (Input.GetKey(ThrowButton))
		{
			if ((bool)objectHeld)
			{
				throwPressed = true;
				isObjectHeld = false;
				ThrowObject();
			}
		}
		else if (throwPressed)
		{
			pfunc.zoomEnabled = true;
			throwPressed = false;
		}
		Ray ray = playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
		float angle = 0f;
		float angle2 = 0f;
		float axis = Input.GetAxis("Mouse X");
		float axis2 = Input.GetAxis("Mouse Y");
		if (Mathf.Abs(axis) > rotationDeadzone)
		{
			angle = 0f - axis * rotateSpeed;
		}
		if (Mathf.Abs(axis2) > rotationDeadzone)
		{
			angle2 = axis2 * rotateSpeed;
		}
		if (Physics.Raycast(ray, out var hitInfo, PickupRange, CullLayers))
		{
			if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer(GrabLayerName))
			{
				if (hitInfo.collider.tag == GrabTag)
				{
					objectRaycast = hitInfo.collider.gameObject;
					gameManager.canGrab = true;
				}
			}
			else if (!isObjectHeld)
			{
				objectRaycast = null;
				gameManager.canGrab = false;
			}
			if (!objectHeld)
			{
				return;
			}
			if (Input.GetKey(rotateObject) && enableObjectRotation)
			{
				gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
				objectHeld.GetComponent<Rigidbody>().freezeRotation = true;
				objectHeld.transform.Rotate(playerCam.transform.up, angle, Space.World);
				objectHeld.transform.Rotate(playerCam.transform.right, angle2, Space.World);
			}
			else
			{
				gameManager.LockPlayerControls(Controller: true, Interact: false, CursorVisible: false);
			}
			if (enableObjectZooming)
			{
				distance = Mathf.Clamp(distance, minDistanceZoom, maxDistanceZoom);
				float num = Input.GetAxis("Mouse ScrollWheel") * objectZoomSpeed;
				if (num > 0f && distance < maxDistanceZoom)
				{
					distance += num;
				}
				else if (num < 0f && distance > minDistanceZoom)
				{
					distance += num;
				}
			}
		}
		else if (!isObjectHeld)
		{
			objectRaycast = null;
			gameManager.canGrab = false;
		}
	}

	private void TryPickObject()
	{
		StartCoroutine(AntiSpam());
		if ((bool)objectRaycast && !objectRaycast.GetComponent<Rigidbody>())
		{
			Debug.LogError("[DragRigidbody] " + objectRaycast.name + " does not contains a Rigidbody component!");
			GrabObject = false;
			return;
		}
		objectHeld = objectRaycast;
		if (enableObjectPull)
		{
			if (!objectHeld.GetComponent<DragDistance>())
			{
				float num = Vector3.Distance(base.transform.position, objectHeld.transform.position);
				if (num > maxDistanceZoom - 1f)
				{
					distance = minDistanceZoom + 0.25f;
				}
				else
				{
					distance = num;
				}
			}
			else
			{
				distance = objectHeld.GetComponent<DragDistance>().dragDistance;
			}
		}
		objectHeld.GetComponent<Rigidbody>().useGravity = false;
		if (objectHeld.GetComponent<Rigidbody>().isKinematic)
		{
			objectHeld.GetComponent<Rigidbody>().isKinematic = false;
		}
		if (FreezeRotation)
		{
			objectHeld.GetComponent<Rigidbody>().freezeRotation = true;
		}
		else
		{
			objectHeld.GetComponent<Rigidbody>().freezeRotation = false;
		}
		if (fixedHold)
		{
			oldParent = objectHeld.transform.parent;
			objectHeld.transform.SetParent(Camera.main.transform);
		}
		if (dragHideWeapon)
		{
			itemSwitcher.FreeHands(free: true);
		}
		delay.isEnabled = false;
		gameManager.UIPreventOverlap(State: true);
		gameManager.ShowGrabSprites();
		gameManager.HideSprites(hideType.Examine);
		gameManager.isGrabbed = true;
		interact.CrosshairVisible(state: false);
		pfunc.zoomEnabled = false;
		GetComponent<ScriptManager>().ScriptEnabledGlobal = false;
		Physics.IgnoreCollision(objectHeld.GetComponent<Collider>(), base.transform.root.GetComponent<Collider>(), ignore: true);
		objectHeld.SendMessage("OnRigidbodyDrag", SendMessageOptions.DontRequireReceiver);
		StartCoroutine(DropDistance());
		isObjectHeld = true;
	}

	private void HoldObject()
	{
		gameManager.HideSprites(hideType.Interact);
		Ray ray = playerCam.GetComponent<Camera>().ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
		Vector3 vector = playerCam.transform.position + ray.direction * distance;
		Vector3 position = objectHeld.transform.position;
		objectHeld.GetComponent<Rigidbody>().velocity = (vector - position) * DragSpeed;
	}

	private IEnumerator DropDistance()
	{
		yield return new WaitForSeconds(1f);
		while ((bool)objectHeld)
		{
			if (Vector3.Distance(objectHeld.transform.position, playerCam.transform.position) > maxDistanceGrab)
			{
				DropObject();
			}
			yield return null;
		}
	}

	public bool CheckHold()
	{
		return isObjectHeld;
	}

	private void DropObject()
	{
		gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		gameManager.UIPreventOverlap(State: false);
		gameManager.HideSprites(hideType.Grab);
		gameManager.isGrabbed = false;
		interact.CrosshairVisible(state: true);
		objectHeld.GetComponent<Rigidbody>().useGravity = true;
		objectHeld.GetComponent<Rigidbody>().freezeRotation = false;
		Physics.IgnoreCollision(objectHeld.GetComponent<Collider>(), base.transform.root.GetComponent<Collider>(), ignore: false);
		objectHeld.SendMessage("OnRigidbodyRelease", SendMessageOptions.DontRequireReceiver);
		GetComponent<ScriptManager>().ScriptEnabledGlobal = true;
		if (fixedHold)
		{
			objectHeld.transform.parent = oldParent;
		}
		if (dragHideWeapon)
		{
			itemSwitcher.FreeHands(free: false);
		}
		delay.isEnabled = true;
		pfunc.zoomEnabled = true;
		objectRaycast = null;
		objectHeld = null;
		isObjectHeld = false;
		GrabObject = false;
		isPressed = false;
	}

	private void ThrowObject()
	{
		if (fixedHold)
		{
			objectHeld.transform.parent = oldParent;
		}
		if (dragHideWeapon)
		{
			itemSwitcher.FreeHands(free: false);
		}
		gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		gameManager.HideSprites(hideType.Grab);
		gameManager.UIPreventOverlap(State: false);
		gameManager.isGrabbed = false;
		interact.CrosshairVisible(state: true);
		objectHeld.GetComponent<Rigidbody>().useGravity = true;
		objectHeld.GetComponent<Rigidbody>().AddForce(playerCam.transform.forward * ThrowStrength * 20f, ForceMode.Impulse);
		objectHeld.GetComponent<Rigidbody>().freezeRotation = false;
		Physics.IgnoreCollision(objectHeld.GetComponent<Collider>(), base.transform.root.GetComponent<Collider>(), ignore: false);
		objectHeld.SendMessage("OnRigidbodyRelease", SendMessageOptions.DontRequireReceiver);
		GetComponent<ScriptManager>().ScriptEnabledGlobal = true;
		delay.isEnabled = true;
		objectRaycast = null;
		objectHeld = null;
		GrabObject = false;
		isPressed = false;
	}

	private IEnumerator AntiSpam()
	{
		antiSpam = true;
		yield return new WaitForSeconds(spamWaitTime);
		antiSpam = false;
	}
}
