using UnityEngine;

public class PlayerFunctions : MonoBehaviour
{
	public enum LeanDirections
	{
		Normal = 0,
		Left = 1,
		Right = 2
	}

	private InputController inputManager;

	[Header("Player Lean")]
	public LayerMask LeanMask;

	public float LeanRay;

	public float LeanAngle;

	public float LeanPos;

	public float LeanSpeed;

	public float LeanBackSpeed;

	public float LeanBackDistance;

	[Header("Zoom Effects")]
	public Camera WeaponCamera;

	public float ZoomSpeed = 5f;

	public float NormalFOV;

	public float ZoomFOV;

	[Header("Other")]
	public Transform inventoryDropPos;

	private KeyCode ZoomKey;

	private KeyCode LeanRight;

	private KeyCode LeanLeft;

	private Camera MainCamera;

	private RaycastHit hit;

	[HideInInspector]
	public bool zoomEnabled = true;

	private void Start()
	{
		MainCamera = Camera.main;
		inputManager = GetComponent<ScriptManager>().GetScript<InputController>();
	}

	private void Update()
	{
		if (inputManager.HasInputs())
		{
			LeanLeft = inputManager.GetInput("LeanLeft");
			LeanRight = inputManager.GetInput("LeanRight");
			ZoomKey = inputManager.GetInput("Zoom");
		}
		LeanUpdate();
	}

	private void Lean(LeanDirections Direction)
	{
		switch (Direction)
		{
		case LeanDirections.Normal:
			MainCamera.transform.localRotation = Quaternion.Slerp(MainCamera.transform.localRotation, Quaternion.Euler(0f, 0f, 0f), Time.deltaTime * LeanBackSpeed);
			MainCamera.transform.localPosition = Vector3.Lerp(MainCamera.transform.localPosition, new Vector3(0f, 0f, 0f), Time.deltaTime * LeanSpeed);
			break;
		case LeanDirections.Right:
		{
			float z = 0f - LeanAngle;
			MainCamera.transform.localRotation = Quaternion.Slerp(MainCamera.transform.localRotation, Quaternion.Euler(0f, 0f, z), Time.deltaTime * LeanSpeed);
			MainCamera.transform.localPosition = Vector3.Lerp(MainCamera.transform.localPosition, new Vector3(LeanPos, 0f, 0f), Time.deltaTime * LeanSpeed);
			break;
		}
		case LeanDirections.Left:
		{
			float x = 0f - LeanPos;
			MainCamera.transform.localRotation = Quaternion.Slerp(MainCamera.transform.localRotation, Quaternion.Euler(0f, 0f, LeanAngle), Time.deltaTime * LeanSpeed);
			MainCamera.transform.localPosition = Vector3.Lerp(MainCamera.transform.localPosition, new Vector3(x, 0f, 0f), Time.deltaTime * LeanSpeed);
			break;
		}
		}
	}

	private void LeanUpdate()
	{
		RaycastHit hitInfo;
		if (Input.GetKey(LeanRight))
		{
			if (Physics.Raycast(Camera.main.transform.parent.position, Camera.main.transform.parent.TransformDirection(Vector3.right * 1f), out hitInfo, LeanRay, LeanMask))
			{
				if (Vector3.Distance(hitInfo.point, Camera.main.transform.parent.position) > LeanBackDistance)
				{
					Lean(LeanDirections.Right);
				}
				else
				{
					Lean(LeanDirections.Normal);
				}
			}
			else
			{
				Lean(LeanDirections.Right);
			}
		}
		else
		{
			Lean(LeanDirections.Normal);
		}
		if (Input.GetKey(LeanLeft))
		{
			if (Physics.Raycast(Camera.main.transform.parent.position, Camera.main.transform.parent.TransformDirection(Vector3.left * 1f), out hitInfo, LeanRay, LeanMask))
			{
				float num = Vector3.Distance(hitInfo.point, Camera.main.transform.parent.position);
				Debug.Log(num);
				if (num > LeanBackDistance)
				{
					Lean(LeanDirections.Left);
				}
				else
				{
					Lean(LeanDirections.Normal);
				}
			}
			else
			{
				Lean(LeanDirections.Left);
			}
		}
		else
		{
			Lean(LeanDirections.Normal);
		}
	}
}
