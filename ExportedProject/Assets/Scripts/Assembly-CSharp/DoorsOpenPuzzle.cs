using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DoorsOpenPuzzle : MonoBehaviour
{
	public List<AdvancedDoorScript> doors;

	private int rightCnter;

	public UnityEvent OnComplete;

	private bool completed;

	public void WrongDoor()
	{
		rightCnter = 0;
	}

	public void RightDoor()
	{
		if (!completed)
		{
			rightCnter++;
			if (rightCnter == 4)
			{
				OnComplete.Invoke();
				completed = true;
			}
		}
	}

	public void OnCloseRightDoor()
	{
		rightCnter--;
	}

	public void ResetDoors()
	{
		for (int i = 0; i < doors.Count; i++)
		{
			doors[i].CloseDoor(muteAudio: true);
		}
	}
}
