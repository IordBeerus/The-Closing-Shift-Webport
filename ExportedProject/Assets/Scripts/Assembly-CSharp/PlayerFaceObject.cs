using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerFaceObject : MonoBehaviour
{
	public enum ActivationType
	{
		Start = 0,
		Interact = 1,
		Trigger = 2,
		Script = 3
	}

	public ActivationType activationType;

	public bool repeatable;

	public bool activateOnLoad;

	public float waitB4Activate;

	public UnityEvent OnStart;

	public List<ObjectsToFace> objToFace;

	public UnityEvent OnFinish;

	[Space]
	public bool unlockPlayer = true;

	public bool unlockCamOnly;

	public bool rtrnToOriRot = true;

	private bool activated;

	private bool look;

	private bool returnRotation;

	private int curLookNum;

	private Quaternion originalRot;

	private PlayerController player;

	private Camera mainCamera;

	private HFPS_GameManager gameManager;

	private Transform playerHead;

	private void Save()
	{
		ES3.Save(base.transform.name + "PlayerFaceActivationState", activated, SaveSystemManager.Instance.TempFile);
	}

	private void Load()
	{
		if (ES3.KeyExists(base.transform.name + "PlayerFaceActivationState", SaveSystemManager.Instance.TempFile))
		{
			LoadFromFile(SaveSystemManager.Instance.TempFile);
		}
	}

	private void LoadFromFile(string filePath)
	{
		if (!ES3.Load<bool>(base.transform.name + "PlayerFaceActivationState", filePath))
		{
			return;
		}
		if (activateOnLoad)
		{
			for (int i = 0; i < objToFace.Count; i++)
			{
				objToFace[i].onReach.Invoke();
			}
		}
		if (!repeatable)
		{
			activated = true;
		}
	}

	private void Start()
	{
		player = Singleton<PlayerController>.Instance;
		playerHead = Camera.main.transform.parent;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		mainCamera = Camera.main;
		if (activationType == ActivationType.Interact)
		{
			base.gameObject.layer = LayerMask.NameToLayer(InteractManager.Instance.InteractLayer);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (activationType == ActivationType.Trigger && other.CompareTag("Player"))
		{
			Activate();
		}
	}

	private void Update()
	{
		if (activationType == ActivationType.Start)
		{
			Activate();
		}
		if (activationType == ActivationType.Interact && InteractManager.InteractingObject == base.gameObject)
		{
			Activate();
		}
		CameraRotation();
	}

	private void CameraRotation()
	{
		if (!look)
		{
			return;
		}
		if (!returnRotation)
		{
			if (objToFace.Count > curLookNum)
			{
				Quaternion b = Quaternion.LookRotation(objToFace[curLookNum].obj.position - playerHead.transform.position);
				playerHead.transform.rotation = Quaternion.Slerp(playerHead.transform.rotation, b, objToFace[curLookNum].lookSpd * Time.deltaTime);
			}
			else
			{
				Quaternion rotation = Quaternion.LookRotation(objToFace[curLookNum - 1].obj.position - playerHead.transform.position);
				playerHead.transform.rotation = rotation;
			}
		}
		else
		{
			playerHead.transform.rotation = Quaternion.Slerp(playerHead.transform.rotation, originalRot, 5f * Time.deltaTime);
		}
	}

	public void ReturnToOriginalRotation()
	{
		StartCoroutine(ReturnRotation());
	}

	private IEnumerator ReturnRotation()
	{
		look = true;
		returnRotation = true;
		yield return new WaitForSeconds(0.5f);
		if (repeatable)
		{
			curLookNum = 0;
		}
		look = false;
		returnRotation = false;
		if (unlockPlayer)
		{
			gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		}
		else if (unlockCamOnly)
		{
			gameManager.LockPlayerMovementOnly();
		}
		int cullingMask = mainCamera.cullingMask | 8;
		mainCamera.cullingMask = cullingMask;
		playerHead.transform.localEulerAngles = Vector3.zero;
		OnFinish?.Invoke();
	}

	public void Activate()
	{
		if (!activated)
		{
			originalRot = playerHead.rotation;
			if (!repeatable)
			{
				activated = true;
				Save();
			}
			StartCoroutine(WaitBeforeActivate());
		}
	}

	private IEnumerator WaitBeforeActivate()
	{
		yield return new WaitForSeconds(waitB4Activate);
		OnStart.Invoke();
		StartCoroutine(LookTimer());
	}

	public void FaceNextObject()
	{
		curLookNum++;
		StartCoroutine(LookTimer());
	}

	public void FacePrevObject()
	{
		curLookNum--;
		StartCoroutine(LookTimer());
	}

	public void FaceIndexObject(int index)
	{
		curLookNum = index;
		StartCoroutine(LookTimer());
	}

	private IEnumerator LookTimer()
	{
		if (!gameManager.isPlayerLocked)
		{
			gameManager.LockPlayerControls(Controller: false, Interact: false, CursorVisible: false);
		}
		if (gameManager.isPlayerLocked)
		{
			int cullingMask = mainCamera.cullingMask & -9;
			mainCamera.cullingMask = cullingMask;
		}
		look = true;
		yield return new WaitForSeconds(objToFace[curLookNum].lookDur);
		objToFace[curLookNum].onReach.Invoke();
		if (objToFace[curLookNum].notBasedOnTimer)
		{
			yield break;
		}
		curLookNum++;
		if (curLookNum != objToFace.Count)
		{
			StartCoroutine(LookTimer());
			yield break;
		}
		if (rtrnToOriRot)
		{
			returnRotation = true;
		}
		yield return new WaitForSeconds(0.5f);
		if (repeatable)
		{
			curLookNum = 0;
		}
		if (rtrnToOriRot)
		{
			if (unlockPlayer)
			{
				int cullingMask2 = mainCamera.cullingMask | 8;
				mainCamera.cullingMask = cullingMask2;
				gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
			}
			else if (unlockCamOnly)
			{
				gameManager.LockPlayerMovementOnly();
			}
			look = false;
			returnRotation = false;
			playerHead.transform.localEulerAngles = Vector3.zero;
			OnFinish?.Invoke();
		}
	}
}
