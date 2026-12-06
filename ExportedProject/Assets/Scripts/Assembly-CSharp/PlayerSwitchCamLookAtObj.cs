using UnityEngine;
using UnityEngine.Events;

public class PlayerSwitchCamLookAtObj : MonoBehaviour
{
	public Camera switchCam;

	public Light enableLight;

	public bool enableCursor;

	public UnityEvent onIn;

	public UnityEvent onOut;

	private Camera playerCam;

	private KeyCode InteractKey;

	private KeyCode ForwardKey;

	private KeyCode BackwardKey;

	private KeyCode RightKey;

	private KeyCode LeftKey;

	private KeyCode EscapeKey;

	private InputController input;

	private HFPS_GameManager gameManager;

	private AM_Inventory inventory;

	private bool switched;

	private void Start()
	{
		playerCam = Camera.main;
		input = Singleton<InputController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		inventory = AM_Inventory.Instance;
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			InteractKey = input.GetInput("Interact");
			LeftKey = input.GetInput("Left");
			RightKey = input.GetInput("Right");
			ForwardKey = input.GetInput("Forward");
			BackwardKey = input.GetInput("Backward");
			EscapeKey = input.GetInput("Escape");
		}
		if (!switched)
		{
			if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractKey))
			{
				SwitchCams();
			}
		}
		else if (!enableCursor)
		{
			if (Input.GetKeyDown(InteractKey) || Input.GetKeyDown(ForwardKey) || Input.GetKeyDown(BackwardKey) || Input.GetKeyDown(LeftKey) || Input.GetKeyDown(RightKey) || Input.GetKeyDown(EscapeKey))
			{
				SwitchCams();
			}
		}
		else if (Input.GetKeyDown(ForwardKey) || Input.GetKeyDown(BackwardKey) || Input.GetKeyDown(LeftKey) || Input.GetKeyDown(RightKey) || Input.GetKeyDown(EscapeKey))
		{
			SwitchCams();
		}
	}

	public void SwitchCams()
	{
		if (!switched)
		{
			GetIn();
		}
		else
		{
			GetOut();
		}
	}

	public void GetIn()
	{
		playerCam.enabled = false;
		switchCam.enabled = true;
		switched = true;
		inventory.UnequipItem();
		onIn.Invoke();
		if (!enableCursor)
		{
			gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
		}
		else
		{
			gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: true);
		}
		if (enableLight != null)
		{
			enableLight.gameObject.SetActive(value: true);
		}
	}

	public void GetOut()
	{
		playerCam.enabled = true;
		switchCam.enabled = false;
		switched = false;
		gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		if (enableLight != null)
		{
			enableLight.gameObject.SetActive(value: false);
		}
		onOut.Invoke();
	}
}
