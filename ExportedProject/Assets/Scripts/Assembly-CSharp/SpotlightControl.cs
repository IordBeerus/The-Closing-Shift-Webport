using UnityEngine;

public class SpotlightControl : MonoBehaviour
{
	public Vector2 Threshold;

	public Collider hitBox;

	public float turnSpd;

	private bool interacting;

	private HFPS_GameManager gameManager;

	private InputController input;

	private KeyCode UseKey;

	private KeyCode RightKey;

	private KeyCode LeftKey;

	private float currentAngle;

	private void Start()
	{
		input = Singleton<InputController>.Instance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void Update()
	{
		GetInputs();
		Controls();
		Interact();
	}

	private void Interact()
	{
		if (InteractManager.InteractingObject == base.gameObject)
		{
			if (Input.GetKeyDown(UseKey))
			{
				interacting = !interacting;
				gameManager.LockPlayerControls(!interacting, !interacting, CursorVisible: false);
			}
		}
		else if (interacting && Input.GetKeyDown(UseKey))
		{
			interacting = false;
			gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		}
	}

	private void GetInputs()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
			RightKey = input.GetInput("Right");
			LeftKey = input.GetInput("Left");
		}
	}

	private void Controls()
	{
		if (interacting)
		{
			if (Input.GetKey(RightKey) && !Input.GetKey(LeftKey) && currentAngle < Threshold.y)
			{
				currentAngle += Time.deltaTime * turnSpd;
				base.transform.localEulerAngles += Vector3.up * Time.deltaTime * turnSpd;
			}
			if (Input.GetKey(LeftKey) && !Input.GetKey(RightKey) && currentAngle > Threshold.x)
			{
				currentAngle -= Time.deltaTime * turnSpd;
				base.transform.localEulerAngles -= Vector3.up * Time.deltaTime * turnSpd;
			}
		}
	}
}
