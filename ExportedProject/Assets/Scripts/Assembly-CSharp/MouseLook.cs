using UnityEngine;

[AddComponentMenu("Camera-Control/Mouse Look")]
public class MouseLook : MonoBehaviour
{
	public enum RotationAxes
	{
		MouseXAndY = 0,
		MouseX = 1,
		MouseY = 2
	}

	private ConfigHandler configHandler;

	public GameObject player;

	public RotationAxes axes;

	public bool isLocalCamera;

	public bool smoothLook;

	public float smoothTime = 5f;

	public float sensitivityX = 15f;

	public float sensitivityY = 15f;

	public float minimumX = -60f;

	public float maximumX = 60f;

	public float minimumY = -60f;

	public float maximumY = 60f;

	public float offsetY;

	public float offsetX;

	public float rotationX;

	public float rotationY;

	[HideInInspector]
	public GameObject cmra;

	private Quaternion originalRotation;

	private Quaternion playerOriginalRotation;

	public static MouseLook Instance;

	private void Awake()
	{
		Instance = this;
		if (!isLocalCamera)
		{
			cmra = GameObject.FindWithTag("MainCamera");
			return;
		}
		cmra = base.gameObject;
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
	}

	private void Start()
	{
		configHandler = GameObject.Find("GAMEMANAGER").GetComponent<ConfigHandler>();
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
		originalRotation = base.transform.localRotation;
		playerOriginalRotation = player.transform.localRotation;
	}

	private void Update()
	{
		if ((bool)configHandler && configHandler.ContainsSection("Game") && configHandler.ContainsSectionKey("Game", "Sensitivity"))
		{
			float num = float.Parse(configHandler.Deserialize("Game", "Sensitivity"));
			if (num != 0f)
			{
				if (sensitivityX != 0f)
				{
					sensitivityX = num;
				}
				if (sensitivityY != 0f)
				{
					sensitivityY = num;
				}
			}
		}
		if (Cursor.lockState == CursorLockMode.None)
		{
			return;
		}
		if (axes == RotationAxes.MouseXAndY)
		{
			rotationX += Input.GetAxis("Mouse X") * sensitivityX / 30f * cmra.GetComponent<Camera>().fieldOfView + offsetX;
			rotationY += Input.GetAxis("Mouse Y") * sensitivityY / 30f * cmra.GetComponent<Camera>().fieldOfView + offsetY;
			rotationX = ClampAngle(rotationX, minimumX, maximumX);
			rotationY = ClampAngle(rotationY, minimumY, maximumY);
			Quaternion quaternion = Quaternion.AngleAxis(rotationX, Vector3.up);
			Quaternion quaternion2 = Quaternion.AngleAxis(rotationY, Vector3.left);
			if (smoothLook)
			{
				player.transform.localRotation = Quaternion.Slerp(player.transform.localRotation, quaternion, smoothTime * Time.deltaTime);
				base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, quaternion2, smoothTime * Time.deltaTime);
			}
			else
			{
				player.transform.localRotation = playerOriginalRotation * quaternion;
				base.transform.localRotation = originalRotation * quaternion2;
			}
		}
		else if (axes == RotationAxes.MouseX)
		{
			rotationX += Input.GetAxis("Mouse X") * sensitivityX / 60f * cmra.GetComponent<Camera>().fieldOfView + offsetX;
			rotationX = ClampAngle(rotationX, minimumX, maximumX);
			Quaternion quaternion3 = Quaternion.AngleAxis(rotationX, Vector3.up);
			base.transform.localRotation = originalRotation * quaternion3;
		}
		else
		{
			rotationY += Input.GetAxis("Mouse Y") * sensitivityY / 60f * cmra.GetComponent<Camera>().fieldOfView + offsetY;
			rotationY = ClampAngle(rotationY, minimumY, maximumY);
			Quaternion quaternion4 = Quaternion.AngleAxis(rotationY, Vector3.left);
			base.transform.localRotation = originalRotation * quaternion4;
		}
	}

	public static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}

	public Vector2 GetRotation()
	{
		return new Vector2(rotationX, rotationY);
	}

	public void SetRotation(Vector2 rotation)
	{
		rotationX = rotation.x;
		rotationY = rotation.y;
	}
}
