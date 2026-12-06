using System;
using System.Collections.Generic;
using UnityEngine.Events;

[Serializable]
public class InteractMessage_Set
{
	public string hover;

	public string showWithItemOnHand;

	public List<string> messages;

	public UnityEvent endEvent;
}
