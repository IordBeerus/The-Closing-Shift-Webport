using UnityEngine;

public class FixedRotateCamera : MonoBehaviour
{
	public Transform camGO;

	public Transform camPos;

	public Vector2 clampAmountV = new Vector2(-30f, 60f);

	public Vector2 clampAmountH = new Vector2(-90f, 90f);

	public float speedV = 2f;

	public float speedH = 2f;

	private float rotationX;

	private float rotationY;

	private bool activated;

	private MouseLook look;

	private HFPS_GameManager gameManager;

	private Transform camParCache;

	private void Start()
	{
		look = MouseLook.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void Update()
	{
		if (activated)
		{
			rotationY += speedV * Input.GetAxis("Mouse X");
			rotationX -= speedH * Input.GetAxis("Mouse Y");
			rotationX = Mathf.Clamp(rotationX, clampAmountV.x, clampAmountV.y);
			rotationY = Mathf.Clamp(rotationY, clampAmountH.x, clampAmountH.y);
			camGO.transform.localEulerAngles = new Vector3(rotationX, rotationY, 0f);
		}
	}

	public void Enable()
	{
		camParCache = camGO.parent;
		activated = true;
		camGO.transform.SetParent(camPos);
		camGO.transform.localPosition = Vector3.zero;
		camGO.transform.localRotation = Quaternion.identity;
		look.SetRotation(Vector2.zero);
		gameManager.LockPlayerMovementOnly();
	}

	public void Disable()
	{
		activated = false;
		camGO.transform.SetParent(camParCache);
		camGO.transform.localPosition = Vector3.zero;
		camGO.transform.localRotation = Quaternion.identity;
		look.SetRotation(Vector2.zero);
		gameManager.LockPlayerControls(Controller: true);
	}
}
