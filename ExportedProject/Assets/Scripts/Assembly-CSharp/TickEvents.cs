using System;
using UnityEngine.Events;

[Serializable]
public class TickEvents
{
	public int time;

	public UnityEvent OnTick;
}
