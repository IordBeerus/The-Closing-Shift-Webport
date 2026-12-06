using UnityEngine;

public class BCG_TPSController : MonoBehaviour
{
	public float speed = 10f;

	private float inputMovementX;

	private float inputMovementY;

	public Camera characterCamera;

	private Quaternion wantedRotation = Quaternion.identity;

	private Quaternion orbitRotation = Quaternion.identity;

	private Vector3 targetPosition = Vector3.zero;

	internal float orbitX;

	internal float orbitY;

	public float minOrbitY = -20f;

	public float maxOrbitY = 80f;

	public float distance = 5f;

	public float height = 1.5f;

	public float sensitivity = 5f;

	public float smoothing = 2f;

	private void Start()
	{
	}

	private void Update()
	{
		Inputs();
		Controller();
		Camera();
	}

	private void Inputs()
	{
		if (RCC_Settings.Instance.controllerType != RCC_Settings.ControllerType.Mobile)
		{
			inputMovementY = Input.GetAxis("Vertical") * speed * Time.deltaTime;
			inputMovementX = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
			orbitX += Input.GetAxisRaw("Mouse X") * 100f * 0.02f;
			orbitY -= Input.GetAxisRaw("Mouse Y") * 100f * 0.02f;
			orbitY = Mathf.Clamp(orbitY, minOrbitY, maxOrbitY);
			if (orbitX < -360f)
			{
				orbitX += 360f;
			}
			if (orbitX > 360f)
			{
				orbitX -= 360f;
			}
		}
		else
		{
			inputMovementY = BCG_MobileCharacterController.move.y * speed * Time.deltaTime;
			inputMovementX = BCG_MobileCharacterController.move.x * speed * Time.deltaTime;
			orbitX += BCG_MobileCharacterController.mouse.x * 100f * 0.02f;
			orbitY -= BCG_MobileCharacterController.mouse.y * 100f * 0.02f;
			orbitY = Mathf.Clamp(orbitY, minOrbitY, maxOrbitY);
			if (orbitX < -360f)
			{
				orbitX += 360f;
			}
			if (orbitX > 360f)
			{
				orbitX -= 360f;
			}
		}
	}

	private void Controller()
	{
		base.transform.Translate(inputMovementX, 0f, inputMovementY, characterCamera.transform);
		base.transform.rotation = Quaternion.AngleAxis(orbitX, base.transform.up);
		if (Input.GetKeyDown("escape"))
		{
			Cursor.lockState = CursorLockMode.None;
		}
	}

	private void Camera()
	{
		orbitRotation = Quaternion.Lerp(orbitRotation, Quaternion.Euler(orbitY, 0f, 0f), 50f * Time.deltaTime);
		wantedRotation = base.transform.rotation;
		targetPosition = base.transform.position;
		targetPosition -= wantedRotation * orbitRotation * Vector3.forward * distance;
		targetPosition += Vector3.up * height;
		characterCamera.transform.position = targetPosition;
		characterCamera.transform.LookAt(base.transform);
	}
}
