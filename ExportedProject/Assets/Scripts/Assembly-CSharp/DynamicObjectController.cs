using UnityEngine;

public class DynamicObjectController : MonoBehaviour
{
	private InputController inputController;

	private HFPS_GameManager gameManager;

	private ScriptManager scriptManager;

	private DynamicObject dynamicObj;

	[Header("Raycast")]
	public LayerMask CullLayers;

	public float MaxHoldDistance;

	private float RayLength;

	[Header("Dynamic Settings")]
	public float doorMoveSpeed;

	public float drawerMoveSpeed;

	public float leverMoveSpeed;

	private string InteractLayer;

	private KeyCode UseKey;

	private GameObject raycastObject;

	private float mouseX;

	private float mouseY;

	private bool isOutOfDistance;

	private bool isHolding;

	private bool isDynamic;

	private bool firstPass;

	private bool alrLock;

	private void Awake()
	{
		scriptManager = GetComponent<ScriptManager>();
	}

	private void Start()
	{
		inputController = Singleton<InputController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		InteractLayer = GetComponent<InteractManager>().InteractLayer;
		RayLength = GetComponent<InteractManager>().RaycastRange;
	}

	private void Update()
	{
		if (inputController.HasInputs())
		{
			UseKey = inputController.GetInput("Interact");
		}
		if ((bool)raycastObject && isDynamic && !isOutOfDistance)
		{
			if (Input.GetKey(UseKey))
			{
				if (!firstPass)
				{
					FirstPass();
				}
				else
				{
					UseDynamicObject(dynamicObj.dynamicType);
					isHolding = true;
				}
			}
			else if (isHolding)
			{
				ReleaseObject();
				isHolding = false;
			}
		}
		if (isHolding)
		{
			gameManager.LockScript<MouseLook>(state: false);
			alrLock = false;
			if ((bool)raycastObject && (bool)raycastObject.GetComponent<DynamicObject>())
			{
				raycastObject.GetComponent<DynamicObject>().isHolding = true;
			}
			isOutOfDistance = Vector3.Distance(raycastObject.transform.position, base.transform.root.position) >= MaxHoldDistance;
		}
		else
		{
			if (!alrLock)
			{
				gameManager.LockScript<MouseLook>(state: true);
				alrLock = true;
			}
			if ((bool)raycastObject && (bool)raycastObject.GetComponent<DynamicObject>())
			{
				raycastObject.GetComponent<DynamicObject>().isHolding = false;
			}
		}
		if (isOutOfDistance)
		{
			ReleaseObject();
		}
		if (Camera.main == null)
		{
			return;
		}
		if (Physics.Raycast(Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out var hitInfo, RayLength, CullLayers) && !isHolding)
		{
			if (IsDynamicObject(hitInfo))
			{
				raycastObject = hitInfo.collider.gameObject;
				dynamicObj = raycastObject.GetComponent<DynamicObject>();
				isDynamic = true;
			}
			else if ((bool)raycastObject && !isHolding)
			{
				raycastObject = null;
				isDynamic = false;
			}
		}
		else if ((bool)raycastObject && !isHolding)
		{
			raycastObject = null;
		}
		mouseX = Input.GetAxis("Mouse X");
		mouseY = Input.GetAxis("Mouse Y");
	}

	private bool IsDynamicObject(RaycastHit hit)
	{
		GameObject gameObject = hit.collider.gameObject;
		if (hit.collider.gameObject.layer == LayerMask.NameToLayer(InteractLayer))
		{
			return gameObject.GetComponent<DynamicObject>();
		}
		return false;
	}

	private void ReleaseObject()
	{
		StopAllCoroutines();
		isHolding = false;
		isOutOfDistance = false;
		firstPass = false;
		dynamicObj = null;
		raycastObject = null;
		gameManager.DisableValveSlider();
	}

	private void FirstPass()
	{
		if (dynamicObj.dynamicType == Type_Dynamic.Valve)
		{
			ValvePass();
		}
		firstPass = true;
	}

	private void UseDynamicObject(Type_Dynamic DynamicType)
	{
		switch (DynamicType)
		{
		case Type_Dynamic.Door:
			IsDoor();
			break;
		case Type_Dynamic.Drawer:
			IsDrawer();
			break;
		case Type_Dynamic.Lever:
			IsLever();
			break;
		case Type_Dynamic.Valve:
			IsValve();
			break;
		case Type_Dynamic.MovableInteract:
			IsDrawer();
			break;
		}
	}

	private void IsDoor()
	{
		if (GetDynamicUseType() && dynamicObj.interactType == Type_Interact.Mouse)
		{
			HingeJoint component = raycastObject.GetComponent<HingeJoint>();
			JointMotor motor = component.motor;
			float num = mouseX;
			motor.targetVelocity = num * (doorMoveSpeed * 10f);
			motor.force = doorMoveSpeed * 10f;
			component.motor = motor;
			component.useMotor = true;
		}
	}

	private void IsDrawer()
	{
		if (GetDynamicUseType() && dynamicObj.interactType == Type_Interact.Mouse)
		{
			if (dynamicObj.reverseMove)
			{
				mouseY = 0f - mouseY;
			}
			mouseY *= drawerMoveSpeed;
			if (!dynamicObj.moveWithX)
			{
				Vector3 localPosition = raycastObject.transform.localPosition;
				localPosition.z += mouseY * 0.1f;
				raycastObject.transform.localPosition = new Vector3(localPosition.x, localPosition.y, Mathf.Clamp(localPosition.z, dynamicObj.minMaxMove.x, dynamicObj.minMaxMove.y));
			}
			else
			{
				Vector3 localPosition2 = raycastObject.transform.localPosition;
				localPosition2.x += mouseY * 0.1f;
				raycastObject.transform.localPosition = new Vector3(Mathf.Clamp(localPosition2.x, dynamicObj.minMaxMove.x, dynamicObj.minMaxMove.y), localPosition2.y, localPosition2.z);
			}
		}
	}

	private void IsLever()
	{
		if (dynamicObj.interactType == Type_Interact.Mouse)
		{
			HingeJoint component = raycastObject.GetComponent<HingeJoint>();
			JointMotor motor = component.motor;
			motor.targetVelocity = mouseY * (leverMoveSpeed * 10f);
			motor.force = leverMoveSpeed * 10f;
			component.motor = motor;
			component.useMotor = true;
		}
	}

	private void IsValve()
	{
		if (!(dynamicObj.rotateValue >= 1f))
		{
			float valveTurnSpeed = dynamicObj.valveTurnSpeed;
			Vector3 eulers = new Vector3(0f, 0f, 0f - valveTurnSpeed);
			raycastObject.transform.Rotate(eulers);
			dynamicObj.rotateValue = gameManager.ValveSlider.value;
		}
	}

	private void ValvePass()
	{
		if (!(dynamicObj.rotateValue >= 1f))
		{
			gameManager.NewValveSlider(dynamicObj.rotateValue, dynamicObj.valveTurnTime);
		}
	}

	private bool GetDynamicUseType()
	{
		if ((bool)dynamicObj && !dynamicObj.hasKey && (dynamicObj.useType == Type_Use.Locked || dynamicObj.useType == Type_Use.Jammed))
		{
			if (!string.IsNullOrEmpty(dynamicObj.customText))
			{
				gameManager.ShowHint(dynamicObj.customText);
			}
			return false;
		}
		return true;
	}
}
