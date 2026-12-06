using UnityEngine;

public class TurnCamIntoFreelook : MonoBehaviour
{
	public Transform camPos;

	public Vector2 setClampX = new Vector2(-90f, 90f);

	public Vector2 setClampY = new Vector2(-30f, 60f);

	private MouseLook look;

	private HFPS_GameManager gameManager;

	private Vector2 defaultClampX;

	private Vector2 defaultClampY;

	private PlayerController player;

	private bool activated;

	private void Start()
	{
		look = MouseLook.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		player = Singleton<PlayerController>.Instance;
	}

	private void Update()
	{
		if (activated)
		{
			player.transform.localPosition = Vector3.zero;
			player.transform.localRotation = Quaternion.identity;
		}
	}

	public void EnableFreelook()
	{
		player.transform.SetParent(camPos);
		activated = true;
		defaultClampX.x = look.minimumX;
		defaultClampX.y = look.maximumX;
		defaultClampY.x = look.minimumY;
		defaultClampY.y = look.maximumY;
		look.minimumX = setClampX.x;
		look.maximumX = setClampX.y;
		look.minimumY = setClampY.x;
		look.maximumY = setClampY.y;
		look.SetRotation(Vector2.zero);
		gameManager.LockPlayerMovementOnly();
	}

	public void DisableFreelook()
	{
		player.transform.SetParent(null);
		activated = false;
		look.maximumX = defaultClampX.y;
		look.minimumY = defaultClampY.x;
		look.maximumY = defaultClampY.y;
		look.minimumX = defaultClampX.x;
		gameManager.LockPlayerControls(Controller: true);
	}
}
