using UnityEngine;

public class Message : MonoBehaviour
{
	public enum MessageType
	{
		Hint = 0,
		PickupHint = 1,
		Message = 2,
		ItemName = 3
	}

	public MessageType messageType = MessageType.Message;

	public string message;

	public float messageTime;
}
