using UnityEngine;
using UnityEngine.Events;

public class TriggerEvent : MonoBehaviour
{
	public enum modes
	{
		Once = 0,
		MoreTimes = 1
	}

	public modes Mode;

	[Space(5f)]
	public UnityEvent triggerEvent;

	[SaveableField("")]
	[HideInInspector]
	public bool isPlayed;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !isPlayed)
		{
			triggerEvent.Invoke();
			isPlayed = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" && isPlayed && Mode == modes.MoreTimes)
		{
			isPlayed = false;
		}
	}
}
