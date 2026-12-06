using System;
using UnityEngine;
using UnityEngine.Events;

public class AnimationEvent : MonoBehaviour
{
	[Serializable]
	public class AnimEvents
	{
		public string EventCallName;

		public UnityEvent CallEvent;
	}

	public AnimEvents[] AnimationEvents;

	public void SendEvent(string CallName)
	{
		AnimEvents[] animationEvents = AnimationEvents;
		foreach (AnimEvents animEvents in animationEvents)
		{
			if (animEvents.EventCallName == CallName)
			{
				animEvents.CallEvent?.Invoke();
			}
		}
	}
}
