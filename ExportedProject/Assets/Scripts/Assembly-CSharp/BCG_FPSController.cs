using UnityEngine;

public class BCG_FPSController : MonoBehaviour
{
	private bool canControl = true;

	public float speed = 10f;

	private float inputMovementY;

	private float inputMovementX;

	public Camera characterCamera;

	public float sensitivity = 5f;

	public float smoothing = 2f;

	private Vector2 mouseInputVector;

	private Vector2 smoothV;

	private void Start()
	{
		if (!characterCamera)
		{
			characterCamera = GetComponentInChildren<Camera>();
		}
	}

	private void Update()
	{
		canControl = GetComponent<BCG_EnterExitPlayer>().canControl;
		if (canControl)
		{
			characterCamera.gameObject.SetActive(value: true);
		}
		else
		{
			characterCamera.gameObject.SetActive(value: false);
		}
	}

	private void Inputs()
	{
		if (RCC_Settings.Instance.controllerType != RCC_Settings.ControllerType.Mobile)
		{
			inputMovementY = Input.GetAxis("Vertical") * speed * Time.deltaTime;
			inputMovementX = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
			Vector2 a = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
			a = Vector2.Scale(a, new Vector2(sensitivity * smoothing, sensitivity * smoothing));
			smoothV.x = Mathf.Lerp(smoothV.x, a.x, 1f / smoothing);
			smoothV.y = Mathf.Lerp(smoothV.y, a.y, 1f / smoothing);
			mouseInputVector += smoothV;
			mouseInputVector = new Vector3(mouseInputVector.x, Mathf.Clamp(mouseInputVector.y, -75f, 75f));
		}
		else
		{
			inputMovementY = BCG_MobileCharacterController.move.y * speed * Time.deltaTime;
			inputMovementX = BCG_MobileCharacterController.move.x * speed * Time.deltaTime;
			Vector2 a2 = new Vector2(BCG_MobileCharacterController.mouse.x, BCG_MobileCharacterController.mouse.y);
			a2 = Vector2.Scale(a2, new Vector2(sensitivity * smoothing, sensitivity * smoothing));
			smoothV.x = Mathf.Lerp(smoothV.x, a2.x, 1f / smoothing);
			smoothV.y = Mathf.Lerp(smoothV.y, a2.y, 1f / smoothing);
			mouseInputVector += smoothV;
			mouseInputVector = new Vector3(mouseInputVector.x, Mathf.Clamp(mouseInputVector.y, -75f, 75f));
		}
	}

	private void Controller()
	{
		base.transform.Translate(inputMovementX, 0f, inputMovementY);
		if (Input.GetKeyDown("escape"))
		{
			Cursor.lockState = CursorLockMode.None;
		}
	}

	private void Camera()
	{
		characterCamera.transform.localRotation = Quaternion.AngleAxis(0f - mouseInputVector.y, Vector3.right);
		base.transform.localRotation = Quaternion.AngleAxis(mouseInputVector.x, base.transform.up);
	}
}
