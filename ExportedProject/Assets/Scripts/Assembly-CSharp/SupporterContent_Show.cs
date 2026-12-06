using UnityEngine;
using UnityEngine.Events;

public class SupporterContent_Show : MonoBehaviour
{
	public bool enableCursor;

	public UnityEvent onIn;

	public UnityEvent onOut;

	private KeyCode InteractKey;

	private KeyCode ForwardKey;

	private KeyCode BackwardKey;

	private KeyCode RightKey;

	private KeyCode LeftKey;

	private KeyCode EscapeKey;

	private InputController input;

	private HFPS_GameManager gameManager;

	private AM_Inventory inventory;

	private CutsceneManager cutsceneManager;

	private bool switched;

	private Icons icon;

	private Light newLight;

	private void Start()
	{
		cutsceneManager = CutsceneManager.Instance;
		input = Singleton<InputController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		inventory = AM_Inventory.Instance;
		icon = GetComponent<Icons>();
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
		icon.enabled = false;
		cutsceneManager.playerCamCSPivot.position = base.transform.GetChild(0).position;
		cutsceneManager.playerCamCSPivot.rotation = base.transform.GetChild(0).rotation;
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
	}

	public void GetOut()
	{
		icon.enabled = false;
		cutsceneManager.playerCamCSPivot.localPosition = Vector3.zero;
		cutsceneManager.playerCamCSPivot.localRotation = Quaternion.identity;
		switched = false;
		gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		if (newLight != null)
		{
			Object.Destroy(newLight.gameObject);
		}
		onOut.Invoke();
	}
}
