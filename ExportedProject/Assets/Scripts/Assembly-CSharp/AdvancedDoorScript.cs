using System.Collections;
using ChillasArtGames.AdvancedDoorScript;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class AdvancedDoorScript : MonoBehaviour
{
	public enum ObjectType
	{
		door = 0,
		drawer = 1
	}

	public enum OpenType
	{
		Hinge = 0,
		Slide = 1
	}

	public ObjectType objectType;

	public bool opened;

	public bool locked;

	public bool lockedForPlayer;

	public bool autoClose = true;

	public float autoCloseTime = 30f;

	public bool forPlayerOnly;

	public bool lockEvents;

	public UnityEvent OnLock;

	public UnityEvent OnUnLock;

	[Header("Animation")]
	public float interactDelay = 1f;

	public float openTime = 4f;

	public OpenType openType;

	public Vector3 hingeRot = new Vector3(0f, 90f, 0f);

	public Vector3 slideAmnt = new Vector3(0.8f, 0f, 0f);

	public Transform customPivot;

	public string fastCloseAnim = "FastClose";

	[Header("SFX")]
	public DoorMaterialType doorType;

	public AudioClip unlockSound;

	public AudioClip lockedSound;

	[Header("Events")]
	public UnityEvent OnOpen;

	public UnityEvent OnClose;

	[Header("Debug")]
	private AdvancedDoorScriptManager manager;

	private InteractManager intManager;

	private Coroutine co;

	private Coroutine closeCo;

	private Collider col;

	[Header("Debug")]
	private bool isOpening;

	private bool isClosing;

	private Quaternion oriRot;

	private Quaternion targetRot;

	private Vector3 oriPos;

	private Vector3 targetPos;

	private float toggleTime;

	private Rigidbody rb;

	private bool ignoreAutoClose;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		rb.isKinematic = true;
	}

	public void ChangeOpenTime(float time)
	{
		openTime = time;
	}

	private void Start()
	{
		manager = AdvancedDoorScriptManager.Instance;
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		col = GetComponent<Collider>();
		if (customPivot == null)
		{
			oriRot = Quaternion.Euler(base.transform.localEulerAngles);
		}
		else
		{
			oriRot = Quaternion.Euler(customPivot.transform.localEulerAngles);
		}
		targetRot = Quaternion.Euler(hingeRot);
		oriPos = base.transform.localPosition;
		targetPos = base.transform.localPosition + slideAmnt;
		if (objectType == ObjectType.drawer)
		{
			base.gameObject.tag = "Overlap";
			base.gameObject.layer = LayerMask.NameToLayer("Drawer");
			if (base.gameObject.layer == -1)
			{
				Debug.LogError("Drawer layer doesnt exist!");
			}
		}
	}

	private void Update()
	{
		OpeningNClosingAnim();
		if (InteractManager.InteractingObject == base.gameObject)
		{
			if (lockedForPlayer)
			{
				return;
			}
			if (Input.GetKeyDown(InteractManager.interactKey) && !locked)
			{
				if (co == null)
				{
					co = StartCoroutine(InteractDelay());
					if (!opened)
					{
						PlayerOpenDoor(muteAudio: false);
					}
					else
					{
						CloseDoor(muteAudio: false);
					}
				}
			}
			else if (Input.GetKeyDown(InteractManager.interactKey) && locked && co == null)
			{
				co = StartCoroutine(InteractDelay());
				if (lockedSound != null)
				{
					AudioSource.PlayClipAtPoint(lockedSound, base.transform.position);
				}
				else
				{
					AudioSource.PlayClipAtPoint(manager.locked, base.transform.position);
				}
			}
		}
		if (opened)
		{
			if (!ignoreAutoClose && autoClose && closeCo == null)
			{
				closeCo = StartCoroutine(AutoClose());
			}
		}
		else if (closeCo != null)
		{
			StopCoroutine(closeCo);
			closeCo = null;
		}
	}

	private void OpeningNClosingAnim()
	{
		if (isOpening)
		{
			toggleTime += openTime * Time.deltaTime;
			if (customPivot == null)
			{
				if (openType == OpenType.Hinge)
				{
					base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, targetRot, toggleTime);
				}
				else if (openType == OpenType.Slide)
				{
					base.transform.localPosition = Vector3.Lerp(oriPos, targetPos, toggleTime);
				}
			}
			else if (openType == OpenType.Hinge)
			{
				customPivot.localRotation = Quaternion.Slerp(customPivot.localRotation, targetRot, toggleTime);
			}
			else if (openType == OpenType.Slide)
			{
				customPivot.transform.localPosition = Vector3.Lerp(oriPos, targetPos, toggleTime);
			}
		}
		if (!isClosing)
		{
			return;
		}
		toggleTime += openTime * Time.deltaTime;
		if (customPivot == null)
		{
			if (openType == OpenType.Hinge)
			{
				base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, oriRot, toggleTime);
			}
			else if (openType == OpenType.Slide)
			{
				base.transform.localPosition = Vector3.Lerp(targetPos, oriPos, toggleTime);
			}
		}
		else if (openType == OpenType.Hinge)
		{
			customPivot.localRotation = Quaternion.Slerp(customPivot.localRotation, oriRot, toggleTime);
		}
		else if (openType == OpenType.Slide)
		{
			customPivot.transform.localPosition = Vector3.Lerp(targetPos, oriPos, toggleTime);
		}
	}

	private void ToggleOpenClose(bool toggle)
	{
		toggleTime = 0f;
		if (toggle)
		{
			isOpening = true;
			isClosing = false;
		}
		else
		{
			isOpening = false;
			isClosing = true;
		}
	}

	private IEnumerator AutoClose()
	{
		yield return new WaitForSeconds(autoCloseTime);
		CloseDoor(muteAudio: true);
		closeCo = null;
	}

	private IEnumerator InteractDelay()
	{
		yield return new WaitForSeconds(interactDelay);
		co = null;
	}

	public void CloseDoor(bool muteAudio)
	{
		if (opened)
		{
			if (!muteAudio)
			{
				AudioSource.PlayClipAtPoint(manager.GetCloseSound(doorType), base.transform.position);
			}
			Debug.Log(base.transform.name);
			ToggleOpenClose(toggle: false);
			opened = false;
			OnClose.Invoke();
			StartCoroutine(ColEnableNDisable(open: false));
		}
	}

	public void OpenDoor(bool muteAudio)
	{
		if (!forPlayerOnly && !locked && !opened)
		{
			if (!muteAudio)
			{
				AudioSource.PlayClipAtPoint(manager.GetOpenSound(doorType), base.transform.position);
			}
			ignoreAutoClose = false;
			ToggleOpenClose(toggle: true);
			opened = true;
			OnOpen.Invoke();
			StartCoroutine(ColEnableNDisable(open: true));
		}
	}

	public void ForceOpenDoor(bool muteAudio)
	{
		if (!opened)
		{
			if (!muteAudio)
			{
				AudioSource.PlayClipAtPoint(manager.GetOpenSound(doorType), base.transform.position);
			}
			ignoreAutoClose = true;
			ToggleOpenClose(toggle: true);
			opened = true;
			OnOpen.Invoke();
			StartCoroutine(ColEnableNDisable(open: true));
		}
	}

	public void PlayerOpenDoor(bool muteAudio)
	{
		if (!locked && !opened)
		{
			if (!muteAudio)
			{
				AudioSource.PlayClipAtPoint(manager.GetOpenSound(doorType), base.transform.position);
			}
			ToggleOpenClose(toggle: true);
			opened = true;
			OnOpen.Invoke();
			StartCoroutine(ColEnableNDisable(open: true));
		}
	}

	private IEnumerator ColEnableNDisable(bool open)
	{
		col.enabled = false;
		if (open)
		{
			col.isTrigger = true;
		}
		yield return new WaitForSeconds(0.5f);
		if (!open)
		{
			col.isTrigger = false;
		}
		col.enabled = true;
	}

	public void ToggleAutoClose(bool enable)
	{
		autoClose = enable;
	}

	public void UnlockDoor(bool openDoor)
	{
		if (locked)
		{
			locked = false;
			if (unlockSound != null)
			{
				AudioSource.PlayClipAtPoint(unlockSound, base.transform.position);
			}
			else
			{
				AudioSource.PlayClipAtPoint(manager.unlock, base.transform.position);
			}
			OnUnLock.Invoke();
			if (openDoor)
			{
				PlayerOpenDoor(muteAudio: false);
			}
			ItemRequired component = GetComponent<ItemRequired>();
			if (component != null)
			{
				component.ForceCompleteAll();
			}
		}
	}

	public void LockDoor(bool closeDoor)
	{
		if (!locked || opened)
		{
			if (closeDoor)
			{
				CloseDoor(muteAudio: true);
			}
			locked = true;
			OnLock.Invoke();
		}
	}
}
