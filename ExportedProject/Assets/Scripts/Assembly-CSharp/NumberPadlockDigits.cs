using UnityEngine;

public class NumberPadlockDigits : MonoBehaviour
{
	public enum RotateAround
	{
		X = 0,
		Y = 1,
		Z = 2
	}

	public NumberPadlock numberPadlock;

	public NumberPadlock.DigitPrefix DigitPrefix;

	public RotateAround rotateAround;

	private Vector3 nextDigitRot;

	private Vector3 euler;

	private float velocity;

	[HideInInspector]
	public bool isUsable = true;

	private InputController input;

	private KeyCode UseKey;

	private void Start()
	{
		euler = base.transform.localEulerAngles;
		nextDigitRot = base.transform.localEulerAngles;
		input = Singleton<InputController>.Instance;
	}

	public void Interact()
	{
		if ((bool)numberPadlock && isUsable)
		{
			numberPadlock.InteractDigit(DigitPrefix);
			if (rotateAround == RotateAround.X)
			{
				nextDigitRot.x += numberPadlock.DigitRotateAngle;
				nextDigitRot.y = 0f;
				nextDigitRot.z = 0f;
			}
			else if (rotateAround == RotateAround.Y)
			{
				nextDigitRot.x = 0f;
				nextDigitRot.y += numberPadlock.DigitRotateAngle;
				nextDigitRot.z = 0f;
			}
			else if (rotateAround == RotateAround.Z)
			{
				nextDigitRot.x = 0f;
				nextDigitRot.y = 0f;
				nextDigitRot.z += numberPadlock.DigitRotateAngle;
			}
		}
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		RaycastHit hitInfo;
		if (!numberPadlock.useWithCursor)
		{
			if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(UseKey))
			{
				Interact();
			}
		}
		else if (Input.GetKeyDown(UseKey) && Physics.Raycast(numberPadlock.refCam.ScreenPointToRay(Input.mousePosition), out hitInfo, float.PositiveInfinity, numberPadlock.hitLayer) && hitInfo.collider.gameObject == base.gameObject)
		{
			Interact();
		}
		if (rotateAround == RotateAround.X)
		{
			euler.x = Mathf.SmoothDampAngle(euler.x, nextDigitRot.x, ref velocity, Time.deltaTime * numberPadlock.RotateSpeed);
		}
		else if (rotateAround == RotateAround.Y)
		{
			euler.y = Mathf.SmoothDampAngle(euler.y, nextDigitRot.y, ref velocity, Time.deltaTime * numberPadlock.RotateSpeed);
		}
		else if (rotateAround == RotateAround.Z)
		{
			euler.z = Mathf.SmoothDampAngle(euler.z, nextDigitRot.z, ref velocity, Time.deltaTime * numberPadlock.RotateSpeed);
		}
		base.transform.localEulerAngles = euler;
	}
}
