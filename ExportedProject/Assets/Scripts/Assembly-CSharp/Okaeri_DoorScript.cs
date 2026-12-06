using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Okaeri_DoorScript : MonoBehaviour
{
	public enum ObjectType
	{
		door = 0,
		drawer = 1
	}

	public ObjectType objectType;

	public bool locked;

	public bool autoClose = true;

	public bool forPlayerOnly;

	public bool lockEvents;

	public UnityEvent OnLock;

	public UnityEvent OnUnLock;

	[Header("Animation")]
	public float interactDelay = 1f;

	public Animator animatorObject;

	public string openAnim = "Open";

	public string closeAnim = "Close";

	public string fastCloseAnim = "FastClose";

	[Header("SFX")]
	public AudioClip openSound;

	public AudioClip closeSound;

	public AudioClip unlockSound;

	public AudioClip lockedSound;

	[Header("Events")]
	public UnityEvent OnOpen;

	public UnityEvent OnClose;

	[Header("Debug")]
	public bool opened;

	private Okaeri_DoorScript_Manager manager;

	private InteractManager intManager;

	private Coroutine co;

	private Coroutine closeCo;

	private Collider col;

	private void Start()
	{
		manager = Okaeri_DoorScript_Manager.Instance;
		intManager = InteractManager.Instance;
		col = GetComponent<Collider>();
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
		if (InteractManager.InteractingObject == base.gameObject)
		{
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
			}
		}
		if (opened)
		{
			if (autoClose && closeCo == null)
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

	private IEnumerator AutoClose()
	{
		yield return new WaitForSeconds(30f);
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
				AudioSource.PlayClipAtPoint(closeSound, base.transform.position);
			}
			animatorObject.Play(closeAnim);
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
				AudioSource.PlayClipAtPoint(openSound, base.transform.position);
			}
			animatorObject.Play(openAnim);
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
				AudioSource.PlayClipAtPoint(openSound, base.transform.position);
			}
			animatorObject.Play(openAnim);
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
				AudioSource.PlayClipAtPoint(openSound, base.transform.position);
			}
			animatorObject.Play(openAnim);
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

	public void UnlockDoor(bool openDoor)
	{
		if (locked)
		{
			if (openDoor)
			{
				PlayerOpenDoor(muteAudio: false);
			}
			locked = false;
			AudioSource.PlayClipAtPoint(unlockSound, base.transform.position);
			OnUnLock.Invoke();
			if (manager != null)
			{
				manager.UnlockedADoor(this);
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
		if (!locked)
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
