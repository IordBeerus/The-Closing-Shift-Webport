using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorManager : MonoBehaviour
{
	public Transform player;

	public Transform elevatorObj;

	public Transform elevatorIgnore;

	public float moveSpd = 0.5f;

	public float closeDist = 3f;

	public Animator interiorDoor;

	public List<Floor> floorList;

	[Header("Audio")]
	public AudioSource open;

	public AudioSource close;

	public AudioSource moving;

	[Header("Debug")]
	public int FloorNum = -1;

	public int prevFloorNum = -1;

	private bool inBtnPressed;

	private bool exBtnPressed;

	private bool isMoving;

	private bool canMove;

	private bool interiorOpened;

	private float elevatorDist;

	private float playerDist;

	private Coroutine openingCo;

	private bool parentPlayer;

	private void Update()
	{
		LockPlayerToElevator();
		MoveElevator();
		CheckIfArrived();
		CheckIfDoorCanClose();
		Audio();
	}

	public void ForceStop()
	{
		canMove = false;
		isMoving = false;
	}

	public void ForceStart()
	{
		canMove = true;
		isMoving = true;
	}

	private void Audio()
	{
		if (isMoving)
		{
			if (!moving.isPlaying)
			{
				moving.Play();
			}
		}
		else if (moving.isPlaying)
		{
			moving.Stop();
		}
	}

	private void LockPlayerToElevator()
	{
		if (isMoving && inBtnPressed)
		{
			if (!parentPlayer)
			{
				player.transform.SetParent(elevatorIgnore);
				parentPlayer = true;
			}
		}
		else if (parentPlayer)
		{
			player.transform.parent = null;
			parentPlayer = false;
		}
	}

	private void MoveElevator()
	{
		if (inBtnPressed || exBtnPressed)
		{
			if (canMove)
			{
				Vector3 vector = floorList[FloorNum].floorPos.position - elevatorObj.position;
				elevatorObj.transform.Translate(vector * moveSpd);
				isMoving = true;
			}
		}
		else
		{
			isMoving = false;
		}
	}

	private IEnumerator MoveDelay()
	{
		yield return new WaitForSeconds(1f);
		canMove = true;
	}

	private void CheckIfArrived()
	{
		if (exBtnPressed || inBtnPressed)
		{
			elevatorDist = Vector3.Distance(elevatorObj.transform.position, floorList[FloorNum].floorPos.position);
			if (elevatorDist < 0.1f && openingCo == null)
			{
				openingCo = StartCoroutine(OpenDoorDelay());
			}
		}
	}

	private void CheckIfDoorCanClose()
	{
		if (prevFloorNum != -1)
		{
			playerDist = Vector3.Distance(elevatorObj.position, player.position);
			if (playerDist > closeDist)
			{
				CloseFloorDoor(prevFloorNum);
				OpenCloseInteriorDoor(openDoor: false);
			}
		}
	}

	private IEnumerator OpenDoorDelay()
	{
		yield return new WaitForSeconds(1f);
		OpenFloorDoor(FloorNum);
		canMove = false;
		yield return new WaitForSeconds(0.2f);
		OpenCloseInteriorDoor(openDoor: true);
		exBtnPressed = false;
		inBtnPressed = false;
		openingCo = null;
	}

	private void OpenFloorDoor(int floorNum)
	{
		floorList[floorNum].doorAnim.Play("Open");
		floorList[floorNum].opened = true;
		open.Play();
	}

	private void CloseFloorDoor(int floorNum)
	{
		if (floorList[floorNum].opened)
		{
			floorList[floorNum].doorAnim.Play("Close");
			floorList[floorNum].opened = false;
			close.Play();
		}
	}

	private void OpenCloseInteriorDoor(bool openDoor)
	{
		if (openDoor)
		{
			if (!interiorOpened)
			{
				interiorOpened = true;
				interiorDoor.Play("Open");
				open.Play();
			}
			floorList[FloorNum].OnArrival.Invoke();
		}
		else
		{
			if (interiorOpened)
			{
				interiorOpened = false;
				interiorDoor.Play("Close");
				close.Play();
			}
			floorList[FloorNum].OnArrival.Invoke();
		}
	}

	public void InBtnPress(int num)
	{
		if (!inBtnPressed && FloorNum != num)
		{
			if (prevFloorNum != -1)
			{
				CloseFloorDoor(prevFloorNum);
			}
			StartCoroutine(MoveDelay());
			inBtnPressed = true;
			exBtnPressed = false;
			FloorNum = num;
			prevFloorNum = num;
			OpenCloseInteriorDoor(openDoor: false);
		}
	}

	public void ExBtnPress(int num)
	{
		if (prevFloorNum != -1)
		{
			CloseFloorDoor(prevFloorNum);
		}
		StartCoroutine(MoveDelay());
		exBtnPressed = true;
		inBtnPressed = false;
		FloorNum = num;
		prevFloorNum = num;
	}
}
