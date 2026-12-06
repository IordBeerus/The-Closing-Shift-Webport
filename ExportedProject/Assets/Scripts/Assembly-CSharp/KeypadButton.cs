using UnityEngine;

public class KeypadButton : MonoBehaviour
{
	public int number;

	private Keypad keypad;

	private void Start()
	{
		keypad = base.transform.parent.GetComponent<Keypad>();
	}

	private void Update()
	{
		if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
		{
			UseObject();
		}
	}

	public void UseObject()
	{
		if (!keypad.m_accessGranted)
		{
			keypad.InsertCode(number);
		}
		Debug.Log(number + "Pressed");
	}
}
