using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ExamineManager : MonoBehaviour
{
	public class RigidbodyExamine
	{
		public GameObject rbObject;

		public Rigidbody rigidbody;

		public RigidbodyExamine(GameObject obj, Rigidbody rb)
		{
			rbObject = obj;
			rigidbody = rb;
		}
	}

	public delegate void ActionDelegate(ExamineManager examine);

	private HFPS_GameManager gameManager;

	private InputController inputManager;

	private InteractManager interact;

	private PlayerFunctions pfunc;

	private FloatingIconManager floatingItem;

	private DelayEffect delay;

	private GameObject paperUI;

	private Text paperText;

	private List<RigidbodyExamine> ExamineRBs = new List<RigidbodyExamine>();

	[HideInInspector]
	public bool isExamining;

	[Header("Raycast")]
	public LayerMask CullLayers;

	public string InteractLayer = "Interact";

	public float pickupSpeed = 10f;

	public float rotationDeadzone = 0.1f;

	public float rotateSpeed = 10f;

	public float timeToExamine = 1f;

	public float spamWaitTime = 0.5f;

	private float pickupRange = 3f;

	[Header("Lighting")]
	public Light examineLight;

	[Header("Layering")]
	public LayerMask ExamineMainCamMask;

	public LayerMask ExamineArmsCamMask;

	private bool isPressedRead;

	private bool isReading;

	private bool isPaper;

	private bool antiSpam;

	private bool isPressed;

	private bool isObjectHeld;

	private bool tryExamine;

	private bool otherHeld;

	private bool isInspect;

	private bool cursorShown;

	private float distance;

	private Camera ArmsCam;

	private Camera PlayerCam;

	private Ray PlayerAim;

	private LayerMask DefaultMainCamMask;

	private LayerMask DefaultArmsCamMask;

	private GameObject objectRaycast;

	private GameObject objectHeld;

	private InteractiveItem firstExamine;

	private InteractiveItem secondExamine;

	private InteractiveItem priorityObject;

	private Transform oldSecondObjT;

	private Vector3 oldSecondObjPos;

	private Quaternion oldSecondRot;

	private Vector3 objectPosition;

	private Quaternion objectRotation;

	private KeyCode useKey;

	private KeyCode rotateKey;

	private KeyCode grabKey;

	public event ActionDelegate onDropObject;

	private void Start()
	{
		if ((bool)GetComponent<ScriptManager>() && (bool)GetComponent<InteractManager>() && (bool)GetComponent<PlayerFunctions>())
		{
			inputManager = Singleton<InputController>.Instance;
			gameManager = Singleton<HFPS_GameManager>.Instance;
			floatingItem = Singleton<FloatingIconManager>.Instance;
			interact = GetComponent<InteractManager>();
			pfunc = GetComponent<PlayerFunctions>();
			paperUI = gameManager.PaperTextUI;
			paperText = gameManager.PaperReadText;
			if ((bool)examineLight)
			{
				examineLight.enabled = false;
			}
			delay = base.gameObject.transform.GetChild(0).GetChild(1).GetChild(0)
				.GetChild(0)
				.gameObject.GetComponent<DelayEffect>();
			PlayerCam = GetComponent<ScriptManager>().MainCameraBlur.GetComponent<Camera>();
			DefaultMainCamMask = Camera.main.cullingMask;
			pickupRange = interact.RaycastRange;
		}
		else
		{
			Debug.LogError("Missing one or more scripts in " + base.gameObject.name);
		}
	}

	private void Update()
	{
		if (inputManager.HasInputs())
		{
			useKey = inputManager.GetInput("Use");
			grabKey = inputManager.GetInput("Pickup");
			rotateKey = inputManager.GetInput("Fire");
		}
		otherHeld = GetComponent<DragRigidbody>().CheckHold();
		if (gameManager.isPaused)
		{
			return;
		}
		if ((bool)objectRaycast && !antiSpam && (bool)firstExamine && firstExamine.examineType != InteractiveItem.ExamineType.None)
		{
			if (Input.GetKeyDown(grabKey) && !isPressed && !otherHeld)
			{
				isPressed = true;
				isExamining = !isExamining;
			}
			else if (isPressed)
			{
				isPressed = false;
			}
		}
		if (isExamining)
		{
			if (!isObjectHeld)
			{
				FirstPhase();
				tryExamine = true;
			}
			else
			{
				HoldObject();
			}
		}
		else if (isObjectHeld)
		{
			if (!secondExamine)
			{
				DropObject();
			}
			else
			{
				SecondExaminedObject(isExamined: false);
				isExamining = true;
			}
		}
		PlayerAim = PlayerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
		if (!isInspect)
		{
			if (Physics.Raycast(PlayerAim, out var hitInfo, pickupRange, CullLayers))
			{
				if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer(InteractLayer))
				{
					if ((bool)hitInfo.collider.gameObject.GetComponent<InteractiveItem>())
					{
						objectRaycast = hitInfo.collider.gameObject;
						firstExamine = objectRaycast.GetComponent<InteractiveItem>();
					}
					else if (!tryExamine)
					{
						objectRaycast = null;
						firstExamine = null;
					}
				}
				else if (!tryExamine)
				{
					objectRaycast = null;
					firstExamine = null;
				}
			}
			else if (!tryExamine)
			{
				objectRaycast = null;
				firstExamine = null;
			}
		}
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
		if (!priorityObject || !isObjectHeld)
		{
			return;
		}
		if (Input.GetKey(rotateKey) && !isReading && !cursorShown && priorityObject.examineRotate != InteractiveItem.ExamineRotate.None)
		{
			if (priorityObject.examineRotate == InteractiveItem.ExamineRotate.Both)
			{
				priorityObject.transform.Rotate(PlayerCam.transform.up, angle, Space.World);
				priorityObject.transform.Rotate(PlayerCam.transform.right, angle2, Space.World);
			}
			else if (priorityObject.examineRotate == InteractiveItem.ExamineRotate.Horizontal)
			{
				priorityObject.transform.Rotate(PlayerCam.transform.up, angle, Space.World);
			}
			else if (priorityObject.examineRotate == InteractiveItem.ExamineRotate.Vertical)
			{
				priorityObject.transform.Rotate(PlayerCam.transform.right, angle2, Space.World);
			}
		}
		if (isPaper)
		{
			if (Input.GetKeyDown(useKey) && !isPressedRead)
			{
				isPressedRead = true;
				isReading = !isReading;
			}
			else if (isPressedRead)
			{
				isPressedRead = false;
			}
			if (isReading)
			{
				paperText.text = priorityObject.paperReadText;
				paperText.fontSize = priorityObject.textSize;
				paperUI.SetActive(value: true);
			}
			else
			{
				paperUI.SetActive(value: false);
			}
		}
		else if (priorityObject.ItemType != InteractiveItem.Type.OnlyExamine && !isInspect)
		{
			if (Input.GetKeyDown(useKey) && !isPressed)
			{
				isPressed = true;
				TakeObject(secondExamine, priorityObject.gameObject);
			}
			else if (isPressed)
			{
				isPressed = false;
			}
		}
		if (priorityObject.enableCursor)
		{
			if (Input.GetMouseButtonDown(1) && !isPressed)
			{
				isPressed = true;
				cursorShown = !cursorShown;
				gameManager.ShowCursor(cursorShown);
			}
			else if (isPressed)
			{
				isPressed = false;
			}
		}
		else
		{
			cursorShown = false;
			gameManager.ShowCursor(cursorShown);
		}
		if (!cursorShown || !Input.GetMouseButtonDown(0) || !Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo2, 5f, CullLayers))
		{
			return;
		}
		if ((bool)hitInfo2.collider.GetComponent<InteractiveItem>() && hitInfo2.collider.GetComponent<InteractiveItem>().examineCollect)
		{
			interact.Interact(hitInfo2.collider.gameObject);
		}
		else if ((bool)hitInfo2.collider.GetComponent<ExamineObjectAnimation>() && hitInfo2.collider.GetComponent<ExamineObjectAnimation>().isEnabled)
		{
			hitInfo2.collider.GetComponent<ExamineObjectAnimation>().PlayAnimation();
		}
		else if ((bool)hitInfo2.collider.GetComponent<InteractiveItem>())
		{
			if (hitInfo2.collider.GetComponent<InteractiveItem>() != firstExamine && !secondExamine)
			{
				secondExamine = hitInfo2.collider.GetComponent<InteractiveItem>();
				SecondExaminedObject(isExamined: true);
			}
		}
		else
		{
			hitInfo2.collider.gameObject.SendMessage("Interact", SendMessageOptions.DontRequireReceiver);
		}
	}

	private void SecondExaminedObject(bool isExamined)
	{
		if ((bool)secondExamine)
		{
			MeshFilter[] componentsInChildren;
			if (isExamined)
			{
				priorityObject = secondExamine;
				ShowExamineUI(SecondItem: true);
				secondExamine.floatingIconEnabled = false;
				oldSecondObjT = secondExamine.transform.parent;
				oldSecondObjPos = secondExamine.transform.position;
				oldSecondRot = secondExamine.transform.rotation;
				secondExamine.transform.parent = null;
				if (secondExamine.faceToCamera)
				{
					Vector3 faceRotation = secondExamine.faceRotation;
					secondExamine.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward, Camera.main.transform.up) * Quaternion.Euler(faceRotation);
				}
				componentsInChildren = objectHeld.GetComponentsInChildren<MeshFilter>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Interact");
				}
				if (secondExamine.examineType != InteractiveItem.ExamineType.AdvancedObject)
				{
					return;
				}
				if (secondExamine.CollidersDisable.Length != 0)
				{
					Collider[] collidersDisable = secondExamine.CollidersDisable;
					for (int i = 0; i < collidersDisable.Length; i++)
					{
						collidersDisable[i].enabled = false;
					}
				}
				if (secondExamine.CollidersEnable.Length != 0)
				{
					Collider[] collidersDisable = secondExamine.CollidersEnable;
					for (int i = 0; i < collidersDisable.Length; i++)
					{
						collidersDisable[i].enabled = true;
					}
				}
				return;
			}
			priorityObject = firstExamine;
			ShowExamineUI();
			secondExamine.transform.SetParent(oldSecondObjT);
			secondExamine.transform.position = oldSecondObjPos;
			secondExamine.transform.rotation = oldSecondRot;
			secondExamine.floatingIconEnabled = true;
			if (secondExamine.examineType == InteractiveItem.ExamineType.AdvancedObject)
			{
				if (secondExamine.CollidersDisable.Length != 0)
				{
					Collider[] collidersDisable = secondExamine.CollidersDisable;
					for (int i = 0; i < collidersDisable.Length; i++)
					{
						collidersDisable[i].enabled = true;
					}
				}
				if (secondExamine.CollidersEnable.Length != 0)
				{
					Collider[] collidersDisable = secondExamine.CollidersEnable;
					for (int i = 0; i < collidersDisable.Length; i++)
					{
						collidersDisable[i].enabled = false;
					}
				}
			}
			secondExamine = null;
			componentsInChildren = objectHeld.GetComponentsInChildren<MeshFilter>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Examine");
			}
		}
		else
		{
			priorityObject = firstExamine;
			ShowExamineUI();
			MeshFilter[] componentsInChildren = objectHeld.GetComponentsInChildren<MeshFilter>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Examine");
			}
		}
	}

	private void ShowExamineUI(bool SecondItem = false)
	{
		if (!SecondItem)
		{
			if (priorityObject.ItemType != InteractiveItem.Type.OnlyExamine)
			{
				if (!isInspect)
				{
					gameManager.ShowExamineSprites(btn1: true, btn2: true, priorityObject.examineRotate != InteractiveItem.ExamineRotate.None, priorityObject.enableCursor);
				}
				else
				{
					gameManager.ShowExamineSprites(btn1: true, btn2: false, priorityObject.examineRotate != InteractiveItem.ExamineRotate.None, priorityObject.enableCursor, "Put Away");
				}
			}
			else
			{
				gameManager.ShowExamineSprites(btn1: true, btn2: false, priorityObject.examineRotate != InteractiveItem.ExamineRotate.None, priorityObject.enableCursor);
			}
		}
		else
		{
			InteractiveItem component = secondExamine.GetComponent<InteractiveItem>();
			gameManager.ShowExamineSprites(btn1: true, component.ItemType != InteractiveItem.Type.OnlyExamine, priorityObject.examineRotate != InteractiveItem.ExamineRotate.None, priorityObject.enableCursor, "Put Away");
		}
	}

	private void FirstPhase()
	{
		StartCoroutine(AntiSpam());
		distance = 0f;
		priorityObject = firstExamine;
		objectHeld = objectRaycast.gameObject;
		objectPosition = objectHeld.transform.position;
		objectRotation = objectHeld.transform.rotation;
		isPaper = firstExamine.examineType == InteractiveItem.ExamineType.Paper;
		if ((bool)examineLight)
		{
			examineLight.enabled = true;
		}
		if (isInspect)
		{
			firstExamine.isExamined = true;
		}
		if (!isPaper)
		{
			if (!string.IsNullOrEmpty(firstExamine.ItemName))
			{
				if (!firstExamine.isExamined)
				{
					ShowExamineText(firstExamine.ItemName);
				}
				else
				{
					gameManager.isExamining = true;
					gameManager.ShowExamineText(firstExamine.ItemName);
				}
			}
			ShowExamineUI();
		}
		else
		{
			gameManager.ShowExamineSprites(useKey, "Read");
		}
		if ((bool)firstExamine.ExamineSound)
		{
			AudioSource.PlayClipAtPoint(firstExamine.ExamineSound, objectHeld.transform.position, 0.75f);
		}
		MeshFilter[] componentsInChildren = objectHeld.GetComponentsInChildren<MeshFilter>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Examine");
		}
		MeshRenderer[] componentsInChildren2 = objectHeld.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].shadowCastingMode = ShadowCastingMode.Off;
		}
		Collider[] componentsInChildren3 = objectHeld.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren3)
		{
			if (collider.GetType() != typeof(MeshCollider))
			{
				collider.isTrigger = true;
			}
		}
		if (firstExamine.examineType == InteractiveItem.ExamineType.AdvancedObject)
		{
			if (firstExamine.CollidersDisable.Length != 0)
			{
				componentsInChildren3 = objectHeld.GetComponent<InteractiveItem>().CollidersDisable;
				for (int i = 0; i < componentsInChildren3.Length; i++)
				{
					componentsInChildren3[i].enabled = false;
				}
			}
			if (firstExamine.CollidersEnable.Length != 0)
			{
				componentsInChildren3 = objectHeld.GetComponent<InteractiveItem>().CollidersEnable;
				for (int i = 0; i < componentsInChildren3.Length; i++)
				{
					componentsInChildren3[i].enabled = true;
				}
			}
		}
		Rigidbody[] componentsInChildren4 = objectHeld.GetComponentsInChildren<Rigidbody>();
		foreach (Rigidbody rigidbody in componentsInChildren4)
		{
			ExamineRBs.Add(new RigidbodyExamine(rigidbody.gameObject, rigidbody));
		}
		componentsInChildren3 = objectHeld.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			Physics.IgnoreCollision(componentsInChildren3[i], Camera.main.transform.root.gameObject.GetComponent<CharacterController>(), ignore: true);
		}
		PlayerCam.cullingMask = ExamineMainCamMask;
		ArmsCam.cullingMask = ExamineArmsCamMask;
		if (firstExamine.faceToCamera)
		{
			Vector3 faceRotation = objectHeld.GetComponent<InteractiveItem>().faceRotation;
			objectHeld.transform.rotation = Quaternion.LookRotation(PlayerCam.transform.forward, PlayerCam.transform.up) * Quaternion.Euler(faceRotation);
		}
		SetFloatingIconsVisible(visible: false);
		delay.isEnabled = false;
		pfunc.enabled = false;
		gameManager.UIPreventOverlap(State: true);
		gameManager.HideSprites(hideType.Interact);
		gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false, 1, BlurEnable: true, ResetBlur: true, 1);
		GetComponent<ScriptManager>().ScriptEnabledGlobal = false;
		distance = firstExamine.ExamineDistance;
		isObjectHeld = true;
	}

	private void SetFloatingIconsVisible(bool visible)
	{
		GameObject gameObject = null;
		if (!firstExamine)
		{
			return;
		}
		if (firstExamine.examineType == InteractiveItem.ExamineType.AdvancedObject && objectHeld.GetComponentsInChildren<Transform>().Count((Transform obj) => floatingItem.ContainsFloatingIcon(obj.gameObject)) > 0)
		{
			Transform[] array = (from obj in objectHeld.GetComponentsInChildren<Transform>()
				where floatingItem.ContainsFloatingIcon(obj.gameObject)
				select obj).ToArray();
			foreach (Transform transform in array)
			{
				if ((bool)transform.GetComponent<InteractiveItem>())
				{
					transform.GetComponent<InteractiveItem>().floatingIconEnabled = !visible;
					gameObject = transform.gameObject;
				}
			}
		}
		foreach (FloatingIconManager.IconObjectPair item in floatingItem.FloatingIconCache)
		{
			if (item.FollowObject != gameObject && (bool)item.FollowObject.GetComponent<InteractiveItem>())
			{
				item.FollowObject.GetComponent<InteractiveItem>().floatingIconEnabled = visible;
			}
		}
	}

	private void HoldObject()
	{
		interact.CrosshairVisible(state: false);
		Vector3 b = PlayerCam.transform.position + PlayerAim.direction * distance;
		_ = objectHeld.transform.position;
		if ((bool)secondExamine)
		{
			Vector3 b2 = PlayerCam.transform.position + PlayerAim.direction * secondExamine.GetComponent<InteractiveItem>().ExamineDistance;
			secondExamine.transform.position = Vector3.Lerp(secondExamine.transform.position, b2, Time.deltaTime * pickupSpeed);
		}
		if ((bool)objectHeld.GetComponent<Rigidbody>())
		{
			objectHeld.GetComponent<Rigidbody>().collisionDetectionMode = CollisionDetectionMode.Discrete;
			objectHeld.GetComponent<Rigidbody>().isKinematic = true;
			objectHeld.GetComponent<Rigidbody>().useGravity = false;
		}
		objectHeld.transform.position = Vector3.Lerp(objectHeld.transform.position, b, Time.deltaTime * pickupSpeed);
	}

	public void ExamineObject(GameObject @object)
	{
		InteractiveItem interactiveItem = (priorityObject = (firstExamine = @object.GetComponent<InteractiveItem>()));
		float examineDistance = interactiveItem.ExamineDistance;
		Vector3 position = PlayerCam.transform.position + PlayerAim.direction * examineDistance;
		@object.name = "Inspect: " + interactiveItem.ItemName;
		if ((bool)@object.GetComponent<Rigidbody>())
		{
			@object.GetComponent<Rigidbody>().isKinematic = false;
			@object.GetComponent<Rigidbody>().useGravity = false;
		}
		@object.transform.position = position;
		if ((bool)@object.GetComponent<SaveObject>())
		{
			Object.Destroy(@object.GetComponent<SaveObject>());
		}
		Collider[] componentsInChildren = @object.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Physics.IgnoreCollision(componentsInChildren[i], Camera.main.transform.root.gameObject.GetComponent<CharacterController>(), ignore: true);
		}
		objectRaycast = @object;
		isExamining = true;
		isInspect = true;
	}

	public void CancelExamine()
	{
		isExamining = false;
		isPressed = false;
	}

	private void DropObject()
	{
		SetFloatingIconsVisible(visible: true);
		SecondExaminedObject(isExamined: false);
		distance = 0f;
		if ((bool)examineLight)
		{
			examineLight.enabled = false;
		}
		MeshFilter[] componentsInChildren = objectHeld.GetComponentsInChildren<MeshFilter>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("Interact");
		}
		MeshRenderer[] componentsInChildren2 = objectHeld.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].shadowCastingMode = ShadowCastingMode.On;
		}
		Collider[] componentsInChildren3 = objectHeld.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren3)
		{
			if (collider.GetType() != typeof(MeshCollider))
			{
				collider.isTrigger = false;
			}
		}
		if (firstExamine.examineType == InteractiveItem.ExamineType.AdvancedObject)
		{
			if (firstExamine.CollidersDisable.Length != 0)
			{
				componentsInChildren3 = objectHeld.GetComponent<InteractiveItem>().CollidersDisable;
				for (int i = 0; i < componentsInChildren3.Length; i++)
				{
					componentsInChildren3[i].enabled = true;
				}
			}
			if (firstExamine.CollidersEnable.Length != 0)
			{
				componentsInChildren3 = objectHeld.GetComponent<InteractiveItem>().CollidersEnable;
				for (int i = 0; i < componentsInChildren3.Length; i++)
				{
					componentsInChildren3[i].enabled = false;
				}
			}
		}
		if (!isInspect)
		{
			objectHeld.transform.position = objectPosition;
			objectHeld.transform.rotation = objectRotation;
		}
		else
		{
			Object.Destroy(objectHeld);
			isInspect = false;
		}
		foreach (RigidbodyExamine examineRB in ExamineRBs)
		{
			examineRB.rbObject.GetComponent<Rigidbody>().isKinematic = examineRB.rigidbody.isKinematic;
			examineRB.rbObject.GetComponent<Rigidbody>().useGravity = examineRB.rigidbody.useGravity;
		}
		if (!isPaper && objectHeld.GetComponent<Collider>().GetType() != typeof(MeshCollider))
		{
			objectHeld.GetComponent<Collider>().isTrigger = false;
		}
		StopAllCoroutines();
		GetComponent<ScriptManager>().ScriptEnabledGlobal = true;
		gameManager.UIPreventOverlap(State: false);
		gameManager.HideExamine();
		gameManager.HideSprites(hideType.Examine);
		floatingItem.SetAllIconsVisible(state: true);
		delay.isEnabled = true;
		PlayerCam.cullingMask = DefaultMainCamMask;
		ArmsCam.cullingMask = DefaultArmsCamMask;
		paperUI.SetActive(value: false);
		pfunc.enabled = true;
		isObjectHeld = false;
		isExamining = false;
		isReading = false;
		tryExamine = false;
		firstExamine = null;
		priorityObject = null;
		objectRaycast = null;
		objectHeld = null;
		ExamineRBs.Clear();
		onDropObject?.Invoke(this);
		StartCoroutine(AntiSpam());
		StartCoroutine(UnlockPlayer());
	}

	private void TakeObject(bool takeSecond, GameObject take)
	{
		SecondExaminedObject(isExamined: false);
		if (!takeSecond)
		{
			StopAllCoroutines();
			GetComponent<ScriptManager>().ScriptEnabledGlobal = true;
			gameManager.UIPreventOverlap(State: false);
			gameManager.HideExamine();
			gameManager.HideSprites(hideType.Examine);
			floatingItem.SetAllIconsVisible(state: true);
			delay.isEnabled = true;
			PlayerCam.cullingMask = DefaultMainCamMask;
			ArmsCam.cullingMask = DefaultArmsCamMask;
			paperUI.SetActive(value: false);
			pfunc.enabled = true;
			firstExamine = null;
			isObjectHeld = false;
			isExamining = false;
			isReading = false;
			tryExamine = false;
			objectRaycast = null;
			objectHeld = null;
			ExamineRBs.Clear();
			StartCoroutine(AntiSpam());
			StartCoroutine(UnlockPlayer());
		}
		interact.Interact(take);
	}

	private void ShowExamineText(string ExamineName)
	{
		gameManager.isExamining = true;
		StopCoroutine(DoExamine());
		StartCoroutine(DoExamine(ExamineName));
	}

	private IEnumerator DoExamine(string ExamineName = "")
	{
		InteractiveItem[] examineItems = (from i in Object.FindObjectsOfType<InteractiveItem>()
			where i.ItemName == ExamineName
			select i).ToArray();
		yield return new WaitForSeconds(timeToExamine);
		gameManager.ShowExamineText(ExamineName);
		InteractiveItem[] array = examineItems;
		for (int num = 0; num < array.Length; num++)
		{
			array[num].isExamined = true;
		}
	}

	private IEnumerator UnlockPlayer()
	{
		yield return new WaitForFixedUpdate();
		gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false, 1, BlurEnable: false, ResetBlur: false, 2);
		interact.CrosshairVisible(state: true);
	}

	private IEnumerator AntiSpam()
	{
		antiSpam = true;
		yield return new WaitForSeconds(spamWaitTime);
		antiSpam = false;
	}
}
