using System;
using UnityEngine.Events;

[Serializable]
public class DialogueEvent
{
	public int lineNum;

	public UnityEvent triggerEvent;
}
