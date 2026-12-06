using UnityEngine;

public class BCG_MobileCharacterController : MonoBehaviour
{
	public static Vector2 mouse;

	public static Vector2 move;

	public BCG_Joystick mouseJoystick;

	public BCG_Joystick moveJoystick;

	private void Update()
	{
		mouse = mouseJoystick.inputVector;
		move = moveJoystick.inputVector;
	}
}
