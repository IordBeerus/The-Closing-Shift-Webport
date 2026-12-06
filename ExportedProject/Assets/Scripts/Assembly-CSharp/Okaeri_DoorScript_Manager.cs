using System.Collections.Generic;
using UnityEngine;

public class Okaeri_DoorScript_Manager : MonoBehaviour
{
	public List<DoorRooms> rooms;

	public static Okaeri_DoorScript_Manager Instance;

	private void Awake()
	{
		Instance = this;
	}

	public void UnlockedADoor(Okaeri_DoorScript door)
	{
		for (int i = 0; i < rooms.Count; i++)
		{
			for (int j = 0; j < rooms[i].doors.Count; j++)
			{
				if (rooms[i].doors[j] == door)
				{
					OpenAllDoorsInRoom(i);
				}
			}
		}
	}

	private void OpenAllDoorsInRoom(int i)
	{
		for (int j = 0; j < rooms[i].doors.Count; j++)
		{
			rooms[i].doors[j].UnlockDoor(openDoor: false);
			rooms[i].doors[j].GetComponent<ItemRequired>().ForceCompleteAll();
		}
	}
}
