using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("BoneCracker Games/Shared Assets/Enter-Exit/BCG Enter Exit Script For Player Characters")]
public class BCG_EnterExitPlayer : MonoBehaviour
{
	public delegate void onBCGPlayerSpawned(BCG_EnterExitPlayer player);

	public delegate void onBCGPlayerDestroyed(BCG_EnterExitPlayer player);

	public delegate void onBCGPlayerEnteredAVehicle(BCG_EnterExitPlayer player, BCG_EnterExitVehicle vehicle);

	public delegate void onBCGPlayerExitedFromAVehicle(BCG_EnterExitPlayer player, BCG_EnterExitVehicle vehicle);

	public bool isTPSController;

	public float rayHeight = 1f;

	public bool canControl = true;

	public bool showGui;

	public BCG_EnterExitVehicle targetVehicle;

	public bool playerStartsAsInVehicle;

	public BCG_EnterExitVehicle inVehicle;

	public Camera characterCamera;

	public UnityEvent OnGetIn;

	public UnityEvent OnGetOut;

	public static event onBCGPlayerSpawned OnBCGPlayerSpawned;

	public static event onBCGPlayerDestroyed OnBCGPlayerDestroyed;

	public static event onBCGPlayerEnteredAVehicle OnBCGPlayerEnteredAVehicle;

	public static event onBCGPlayerExitedFromAVehicle OnBCGPlayerExitedFromAVehicle;

	private void Awake()
	{
		if (!playerStartsAsInVehicle)
		{
			inVehicle = null;
		}
		if (!isTPSController)
		{
			characterCamera = GetComponentInChildren<Camera>();
		}
	}

	private void OnEnable()
	{
		if (OnBCGPlayerSpawned != null)
		{
			OnBCGPlayerSpawned(this);
		}
		if (playerStartsAsInVehicle)
		{
			StartCoroutine(StartInVehicle());
		}
	}

	private IEnumerator StartInVehicle()
	{
		yield return new WaitForFixedUpdate();
		GetIn(inVehicle);
	}

	public void GetIn(BCG_EnterExitVehicle vehicle)
	{
		if (OnBCGPlayerEnteredAVehicle != null)
		{
			OnBCGPlayerEnteredAVehicle(this, vehicle);
		}
		OnGetIn.Invoke();
	}

	public void GetOut()
	{
		if (!(inVehicle == null) && !(inVehicle.speed > BCG_EnterExitSettings.Instance.enterExitSpeedLimit))
		{
			if (OnBCGPlayerExitedFromAVehicle != null)
			{
				OnBCGPlayerExitedFromAVehicle(this, inVehicle);
			}
			OnGetOut.Invoke();
		}
	}

	private void OnDestroy()
	{
		if (OnBCGPlayerDestroyed != null)
		{
			OnBCGPlayerDestroyed(this);
		}
	}

	private void Update()
	{
		if (!canControl)
		{
			return;
		}
		if (showGui && (bool)RCC_InfoLabel.Instance)
		{
			RCC_InfoLabel.Instance.ShowInfo("Press ''interaction'' key to Get In");
		}
		Quaternion quaternion = default;
		Vector3 vector;
		if ((bool)characterCamera && !isTPSController)
		{
			vector = characterCamera.transform.position;
			quaternion = characterCamera.transform.rotation;
		}
		else
		{
			vector = base.transform.position + Vector3.up * rayHeight;
			quaternion = base.transform.rotation;
		}
		Vector3 vector2 = quaternion * Vector3.forward;
		Debug.DrawRay(vector, vector2 * 1.5f, Color.blue);
		if (Physics.Raycast(vector, vector2, out var hitInfo, 1.5f))
		{
			if (!targetVehicle)
			{
				targetVehicle = hitInfo.collider.transform.GetComponentInParent<BCG_EnterExitVehicle>();
			}
			else
			{
				showGui = true;
			}
		}
		else
		{
			showGui = false;
			targetVehicle = null;
		}
	}
}
