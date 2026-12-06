using System.Collections;
using UnityEngine;

[AddComponentMenu("BoneCracker Games/Shared Assets/Enter-Exit/BCG Enter Exit Script For Vehicle")]
public class BCG_EnterExitVehicle : MonoBehaviour
{
	public delegate void onBCGVehicleSpawned(BCG_EnterExitVehicle player);

	private Rigidbody rigid;

	public BCG_EnterExitPlayer driver;

	public GameObject correspondingCamera;

	public Transform getOutPosition;

	internal float speed;

	public static event onBCGVehicleSpawned OnBCGVehicleSpawned;

	private void Awake()
	{
		rigid = GetComponent<Rigidbody>();
		base.gameObject.SendMessage("SetCanControl", false, SendMessageOptions.DontRequireReceiver);
	}

	private void OnEnable()
	{
		Reset();
		RCC_Camera.OnBCGCameraSpawned += OnBCGCameraSpawned;
		if (OnBCGVehicleSpawned != null)
		{
			OnBCGVehicleSpawned(this);
		}
	}

	private void FindCamera()
	{
		if (!correspondingCamera && (bool)GetComponent<RCC_CarControllerV3>())
		{
			correspondingCamera = Object.FindObjectOfType<RCC_Camera>().gameObject;
		}
	}

	private IEnumerator BCGVehicleSpawned()
	{
		yield return new WaitForEndOfFrame();
		if (OnBCGVehicleSpawned != null)
		{
			OnBCGVehicleSpawned(this);
		}
	}

	private void OnBCGCameraSpawned(GameObject BCGCamera)
	{
		correspondingCamera = BCGCamera;
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		speed = rigid.velocity.magnitude * 3.6f;
	}

	private void OnDisable()
	{
		RCC_Camera.OnBCGCameraSpawned -= OnBCGCameraSpawned;
	}

	public void GetOut()
	{
		driver.GetOut();
	}

	public void Reset()
	{
		FindCamera();
		if ((bool)base.transform.Find("Get Out Pos"))
		{
			getOutPosition = base.transform.Find("Get Out Pos");
			return;
		}
		GameObject gameObject = new GameObject("Get Out Pos");
		gameObject.transform.SetParent(base.transform, worldPositionStays: false);
		gameObject.transform.rotation = base.transform.rotation;
		gameObject.transform.localPosition = new Vector3(-1.5f, 0f, 0f);
		getOutPosition = gameObject.transform;
	}
}
