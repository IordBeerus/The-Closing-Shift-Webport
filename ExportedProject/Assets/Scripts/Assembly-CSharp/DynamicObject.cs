using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using ThunderWire.Helpers;
using UnityEngine;
using UnityEngine.Events;

public class DynamicObject : MonoBehaviour, ISaveable
{
	private RandomHelper rand = new RandomHelper();

	private Inventory inventory;

	private HingeJoint Joint;

	public Type_Dynamic dynamicType;

	public Type_Use useType;

	public Type_Interact interactType = Type_Interact.Animation;

	public Type_Key keyType;

	public Animation m_Animation;

	public List<Collider> IgnoreColliders = new List<Collider>();

	public UnityEvent InteractEvent;

	public UnityEvent DisabledEvent;

	public string customText;

	public int keyID;

	public string useAnim;

	public string backUseAnim;

	public bool useJammedPlanks;

	public List<Rigidbody> Planks = new List<Rigidbody>();

	public string knobAnim;

	public bool useSR;

	public Vector3 startingRotation;

	[HideInInspector]
	public bool isOpened;

	[HideInInspector]
	public float toPlayerAngle;

	private float minCloseAngle;

	private float maxCloseAngle;

	private float defaultAngle;

	private bool load;

	[Tooltip("If true default move vector will be X, if false default vector is Z")]
	public bool moveWithX;

	public Vector2 minMaxMove;

	public bool reverseMove;

	public float InteractPos;

	public float stopAngle;

	public bool lockOnUp;

	[HideInInspector]
	public bool isUp;

	public AudioClip[] valveTurnSounds;

	public float valveSoundAfter;

	public float valveTurnSpeed;

	public float valveTurnTime;

	private bool turnSound;

	private bool valveInvoked;

	[Range(0f, 1f)]
	public float m_Volume = 1f;

	public AudioClip Open;

	public AudioClip Close;

	public AudioClip LockedTry;

	public AudioClip UnlockSound;

	public AudioClip LeverUpSound;

	public bool autoCloseDoors = true;

	public bool DebugAngle;

	[HideInInspector]
	public float rotateValue;

	[HideInInspector]
	public bool isHolding;

	[HideInInspector]
	public bool Hold;

	[HideInInspector]
	public bool hasKey;

	[HideInInspector]
	public bool isLocked;

	[HideInInspector]
	public bool isInvoked;

	[HideInInspector]
	public float Angle;

	[HideInInspector]
	public bool isHoldingUseKey;

	private bool invokeUp;

	private bool isPlayed;

	private bool onceUnlock;

	private bool loadSound;

	private Transform collisionObject;

	private Transform oldCollisionObjectParent;

	private Coroutine closeCo;

	public void ParseUseType(int value)
	{
		useType = (Type_Use)value;
	}

	private void Awake()
	{
		if (dynamicType == Type_Dynamic.Door)
		{
			if (interactType == Type_Interact.Mouse)
			{
				if (!GetComponent<HingeJoint>())
				{
					Debug.LogError(base.transform.parent.gameObject.name + " requires Hinge Joint Component!");
					return;
				}
				Joint = GetComponent<HingeJoint>();
			}
			if (GetLockStatus())
			{
				if (interactType == Type_Interact.Mouse)
				{
					GetComponent<Rigidbody>().freezeRotation = true;
					Joint.useLimits = false;
				}
				isLocked = true;
			}
			else if (useType == Type_Use.Normal)
			{
				if (interactType == Type_Interact.Mouse)
				{
					GetComponent<Rigidbody>().freezeRotation = false;
					Joint.useLimits = true;
				}
				isLocked = false;
			}
		}
		else if (dynamicType == Type_Dynamic.Drawer)
		{
			IgnoreColliders.Add(Singleton<PlayerController>.Instance.gameObject.GetComponent<Collider>());
			isLocked = useType != Type_Use.Normal;
		}
		else if (dynamicType == Type_Dynamic.Lever)
		{
			isLocked = false;
		}
		else if (dynamicType == Type_Dynamic.MovableInteract)
		{
			useType = Type_Use.Normal;
			interactType = Type_Interact.Mouse;
			isLocked = false;
		}
		if (IgnoreColliders.Count > 0)
		{
			for (int i = 0; i < IgnoreColliders.Count; i++)
			{
				Physics.IgnoreCollision(GetComponent<Collider>(), IgnoreColliders[i]);
			}
		}
		defaultAngle = base.transform.eulerAngles.y;
		minCloseAngle = defaultAngle - 10f;
		maxCloseAngle = defaultAngle + 10f;
		inventory = Singleton<Inventory>.Instance;
	}

	private void Start()
	{
		Invoke("LateStart", 0.1f);
		base.gameObject.layer = LayerMask.NameToLayer(InteractManager.Instance.InteractLayer);
	}

	private void LateStart()
	{
		if (useSR)
		{
			isOpened = true;
			base.transform.localEulerAngles = startingRotation;
		}
		load = false;
	}

	private void Update()
	{
		if (CanLockType() && !isLocked)
		{
			useType = Type_Use.Normal;
			if (interactType == Type_Interact.Mouse && (bool)Joint)
			{
				Joint.useLimits = true;
				GetComponent<Rigidbody>().freezeRotation = false;
			}
		}
		if (dynamicType == Type_Dynamic.Door)
		{
			Angle = base.transform.eulerAngles.y;
			if (GetLockStatus() && useJammedPlanks)
			{
				CheckJammed();
				if (Planks.Count < 1)
				{
					isLocked = false;
				}
			}
			if (interactType == Type_Interact.Mouse)
			{
				Joint.useMotor = isHolding;
				if (DebugAngle)
				{
					if (Joint.limits.min < -1f)
					{
						Debug.Log("Angle: " + Angle + " , Door Close: " + (defaultAngle - 0.5f));
					}
					else
					{
						Debug.Log("Angle: " + Angle + " , Door Close: " + ((double)defaultAngle + 0.5));
					}
				}
				if (Angle > 1f)
				{
					if (Joint.limits.min < -1f)
					{
						if (!load)
						{
							if (Angle <= defaultAngle - 2f && !isOpened)
							{
								if ((bool)Open)
								{
									AudioSource.PlayClipAtPoint(Open, base.transform.position);
								}
								isOpened = true;
							}
							if (Angle > minCloseAngle && Angle < maxCloseAngle && Angle >= defaultAngle - 0.5f && isOpened)
							{
								if ((bool)Close)
								{
									AudioSource.PlayClipAtPoint(Close, base.transform.position);
								}
								isOpened = false;
							}
						}
					}
					else
					{
						if (Angle >= defaultAngle + 0.5f && !isOpened)
						{
							if ((bool)Open)
							{
								AudioSource.PlayClipAtPoint(Open, base.transform.position);
							}
							isOpened = true;
						}
						if (Angle <= defaultAngle + 0.2f && isOpened)
						{
							if ((bool)Close)
							{
								AudioSource.PlayClipAtPoint(Close, base.transform.position);
							}
							isOpened = false;
						}
					}
				}
			}
		}
		else if (dynamicType == Type_Dynamic.Lever)
		{
			if (reverseMove)
			{
				Angle = base.transform.localEulerAngles.x;
			}
			else
			{
				Angle = base.transform.localEulerAngles.y;
			}
			float num = Angle - 2f;
			float num2 = Angle + 2f;
			if (interactType == Type_Interact.Mouse)
			{
				if (DebugAngle)
				{
					Debug.Log("Angle: " + Mathf.Round(Angle) + " Min: " + num + " Max: " + num2);
				}
				if (lockOnUp)
				{
					if (Hold)
					{
						GetComponent<Rigidbody>().isKinematic = true;
						GetComponent<Rigidbody>().useGravity = false;
					}
					else
					{
						GetComponent<Rigidbody>().isKinematic = false;
						GetComponent<Rigidbody>().useGravity = true;
					}
				}
				else
				{
					if (isHolding)
					{
						GetComponent<Rigidbody>().isKinematic = false;
						GetComponent<Rigidbody>().useGravity = false;
					}
					if (!isHolding && Hold)
					{
						GetComponent<Rigidbody>().isKinematic = true;
						GetComponent<Rigidbody>().useGravity = false;
					}
					else if (!Hold)
					{
						GetComponent<Rigidbody>().isKinematic = false;
						GetComponent<Rigidbody>().useGravity = true;
					}
				}
				if (!DebugAngle)
				{
					if (Angle > num && Angle < num2 && Angle >= stopAngle)
					{
						InteractEvent?.Invoke();
						if (!isPlayed && !loadSound && (bool)LeverUpSound)
						{
							Debug.Log("Lever Up: " + base.transform.parent.parent.gameObject.name);
							AudioSource.PlayClipAtPoint(LeverUpSound, base.transform.position, 1f);
							isPlayed = true;
						}
						invokeUp = true;
						isInvoked = true;
						isUp = true;
						Hold = true;
					}
					else
					{
						DisabledEvent?.Invoke();
						invokeUp = false;
						isInvoked = true;
						isUp = false;
						isPlayed = false;
						Hold = false;
					}
				}
			}
			else if (isUp && !isInvoked && !isOpened)
			{
				StartCoroutine(WaitEventInvoke());
				isOpened = true;
			}
		}
		else if (dynamicType == Type_Dynamic.Valve)
		{
			if (rotateValue >= 1f && !valveInvoked)
			{
				InteractEvent?.Invoke();
				valveInvoked = true;
			}
			else if (turnSound)
			{
				StartCoroutine(ValveSounds());
				turnSound = false;
			}
		}
		else if (dynamicType == Type_Dynamic.MovableInteract && !isInvoked)
		{
			if (moveWithX)
			{
				if (minMaxMove.x < minMaxMove.y)
				{
					if (base.transform.localPosition.x <= InteractPos)
					{
						InteractEvent?.Invoke();
						isInvoked = true;
					}
				}
				else if (minMaxMove.y > minMaxMove.x && base.transform.localPosition.x >= InteractPos)
				{
					InteractEvent?.Invoke();
					isInvoked = true;
				}
			}
			else if (minMaxMove.x < minMaxMove.y)
			{
				if (base.transform.localPosition.z >= InteractPos)
				{
					InteractEvent?.Invoke();
					isInvoked = true;
				}
			}
			else if (minMaxMove.y > minMaxMove.x && base.transform.localPosition.z <= InteractPos)
			{
				InteractEvent?.Invoke();
				isInvoked = true;
			}
		}
		if (!isHolding)
		{
			turnSound = true;
		}
	}

	public void UseObject()
	{
		if (CanLockType() && !onceUnlock && isLocked)
		{
			if ((bool)LockedTry && !CheckHasKey())
			{
				AudioSource.PlayClipAtPoint(LockedTry, base.transform.position, m_Volume);
			}
			TryUnlock();
		}
		if (dynamicType == Type_Dynamic.Door && !string.IsNullOrEmpty(knobAnim) && !isOpened && !m_Animation.isPlaying && !hasKey && isLocked)
		{
			m_Animation.Play(knobAnim);
		}
		if (interactType != Type_Interact.Animation || isLocked || (dynamicType != Type_Dynamic.Door && dynamicType != Type_Dynamic.Drawer && dynamicType != Type_Dynamic.Lever))
		{
			return;
		}
		if (!m_Animation.isPlaying && !Hold)
		{
			if (!isOpened)
			{
				m_Animation.Play(useAnim);
				if ((bool)Open)
				{
					AudioSource.PlayClipAtPoint(Open, base.transform.position, m_Volume);
				}
				if (dynamicType == Type_Dynamic.Lever)
				{
					StartCoroutine(LeverSound());
				}
				isOpened = true;
				if (autoCloseDoors && dynamicType == Type_Dynamic.Door)
				{
					if (closeCo == null)
					{
						closeCo = StartCoroutine(CloseTimer());
					}
					else
					{
						StopCoroutine(closeCo);
						closeCo = StartCoroutine(CloseTimer());
					}
				}
			}
			else
			{
				m_Animation.Play(backUseAnim);
				if ((bool)Close && dynamicType == Type_Dynamic.Drawer)
				{
					AudioSource.PlayClipAtPoint(Close, base.transform.position, m_Volume);
				}
				if (dynamicType == Type_Dynamic.Lever)
				{
					StartCoroutine(LeverSound());
				}
				isOpened = false;
				if (closeCo != null && dynamicType == Type_Dynamic.Door)
				{
					StopCoroutine(closeCo);
					closeCo = null;
				}
			}
		}
		if (!Hold && dynamicType == Type_Dynamic.Lever)
		{
			StartCoroutine(WaitEventInvoke());
			Hold = lockOnUp;
		}
	}

	private IEnumerator CloseTimer()
	{
		yield return new WaitForSeconds(30f);
		m_Animation.Play(backUseAnim);
		isOpened = false;
		closeCo = null;
	}

	private void TryUnlock()
	{
		if (keyType == Type_Key.Inventory)
		{
			if ((bool)inventory && keyID != -1)
			{
				if (inventory.CheckItemInventory(keyID))
				{
					hasKey = true;
					if ((bool)UnlockSound)
					{
						AudioSource.PlayClipAtPoint(UnlockSound, base.transform.position, m_Volume);
					}
					StartCoroutine(WaitUnlock());
					inventory.RemoveItem(keyID);
					onceUnlock = true;
				}
			}
			else if (!inventory)
			{
				Debug.LogError("Inventory script is not set!");
			}
		}
		else if (hasKey)
		{
			if ((bool)UnlockSound)
			{
				AudioSource.PlayClipAtPoint(UnlockSound, base.transform.position, m_Volume);
			}
			StartCoroutine(WaitUnlock());
			onceUnlock = true;
		}
	}

	private IEnumerator WaitEventInvoke()
	{
		yield return new WaitUntil(() => !m_Animation.isPlaying);
		if (!invokeUp)
		{
			InteractEvent?.Invoke();
			isInvoked = true;
			isUp = true;
			invokeUp = true;
			yield return null;
		}
		else
		{
			DisabledEvent?.Invoke();
			isInvoked = true;
			isUp = false;
			invokeUp = false;
			yield return null;
		}
	}

	private IEnumerator ValveSounds()
	{
		while (isHolding && !valveInvoked)
		{
			int num = rand.Range(0, valveTurnSounds.Length);
			AudioSource.PlayClipAtPoint(valveTurnSounds[num], base.transform.position, m_Volume);
			yield return new WaitForSeconds(valveSoundAfter);
		}
		yield return null;
	}

	private IEnumerator LeverSound()
	{
		yield return new WaitUntil(() => !m_Animation.isPlaying);
		if ((bool)LeverUpSound)
		{
			AudioSource.PlayClipAtPoint(LeverUpSound, base.transform.position, m_Volume);
		}
	}

	private IEnumerator WaitUnlock()
	{
		if ((bool)UnlockSound)
		{
			yield return new WaitForSeconds(UnlockSound.length);
		}
		else
		{
			yield return new WaitForSeconds(0.5f);
		}
		isLocked = false;
	}

	public bool GetLockStatus()
	{
		if (useType != Type_Use.Jammed)
		{
			return useType == Type_Use.Locked;
		}
		return true;
	}

	public bool CheckHasKey()
	{
		if (keyType == Type_Key.Inventory)
		{
			if ((bool)inventory)
			{
				return inventory.CheckItemInventory(keyID);
			}
		}
		else if (hasKey)
		{
			return true;
		}
		return false;
	}

	private void CheckJammed()
	{
		for (int i = 0; i < Planks.Count; i++)
		{
			if (!Planks[i].isKinematic)
			{
				Planks.RemoveAt(i);
			}
		}
	}

	private bool GetJointType()
	{
		if (dynamicType != Type_Dynamic.Door)
		{
			return dynamicType == Type_Dynamic.Lever;
		}
		return true;
	}

	private bool CanLockType()
	{
		if (dynamicType != Type_Dynamic.Door)
		{
			return dynamicType == Type_Dynamic.Drawer;
		}
		return true;
	}

	public void UnlockDoor()
	{
		if (isLocked)
		{
			if ((bool)UnlockSound)
			{
				AudioSource.PlayClipAtPoint(UnlockSound, base.transform.position, m_Volume);
			}
			isLocked = false;
		}
	}

	public void LockDoor()
	{
		if (!isLocked)
		{
			m_Animation.Play(backUseAnim);
			isOpened = false;
			closeCo = null;
			isLocked = true;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.CompareTag("Interact") && (bool)collision.gameObject.GetComponent<Rigidbody>() && dynamicType == Type_Dynamic.Drawer)
		{
			collisionObject = collision.transform;
			oldCollisionObjectParent = collisionObject.transform.parent;
			collisionObject.transform.SetParent(base.transform);
		}
	}

	private void OnCollisionExit(Collision collision)
	{
		if (collision.gameObject.CompareTag("Interact") && (bool)collision.gameObject.GetComponent<Rigidbody>() && dynamicType == Type_Dynamic.Drawer)
		{
			collisionObject.transform.SetParent(oldCollisionObjectParent);
			collisionObject = null;
		}
	}

	public void DoorCloseEvent()
	{
		if ((bool)Close)
		{
			AudioSource.PlayClipAtPoint(Close, base.transform.position, m_Volume);
		}
	}

	private void OnDrawGizmos()
	{
		if (dynamicType == Type_Dynamic.Door && interactType == Type_Interact.Mouse)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(base.transform.position, 0.1f);
		}
	}

	public Dictionary<string, object> OnSave()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (dynamicType == Type_Dynamic.Door)
		{
			dictionary.Add("use_type", useType);
			dictionary.Add("door_angle", Angle);
			dictionary.Add("is_opened", isOpened);
			dictionary.Add("is_locked", isLocked);
		}
		else if (dynamicType == Type_Dynamic.Drawer)
		{
			dictionary.Add("use_type", useType);
			dictionary.Add("position", new Vector2(base.transform.position.x, base.transform.position.z));
			dictionary.Add("is_opened", isOpened);
			dictionary.Add("is_locked", isLocked);
		}
		else if (dynamicType == Type_Dynamic.Lever)
		{
			dictionary.Add("use_type", useType);
			dictionary.Add("lever_angle", Angle);
			dictionary.Add("is_up", isUp);
			dictionary.Add("is_holding", isHolding);
			dictionary.Add("hold", Hold);
			dictionary.Add("invokeUp", invokeUp);
			dictionary.Add("isInvoked", isInvoked);
		}
		else if (dynamicType == Type_Dynamic.Valve)
		{
			dictionary.Add("rotate_value", rotateValue);
		}
		else if (dynamicType == Type_Dynamic.MovableInteract)
		{
			dictionary.Add("is_invoked", isInvoked);
		}
		return dictionary;
	}

	public void OnLoad(JToken token)
	{
		if (dynamicType == Type_Dynamic.Door)
		{
			load = true;
			useSR = false;
			ParseUseType((int)token["use_type"]);
			Vector3 eulerAngles = new Vector3(base.transform.eulerAngles.x, (float)token["door_angle"], base.transform.eulerAngles.z);
			base.transform.eulerAngles = eulerAngles;
			Angle = (float)token["door_angle"];
			isOpened = (bool)token["is_opened"];
			isLocked = (bool)token["is_locked"];
		}
		else if (dynamicType == Type_Dynamic.Drawer)
		{
			ParseUseType((int)token["use_type"]);
			Vector3 position = new Vector3((float)token["position"]["x"], base.transform.position.y, (float)token["position"]["y"]);
			base.transform.position = position;
			isOpened = (bool)token["is_opened"];
			isLocked = (bool)token["is_locked"];
		}
		else if (dynamicType == Type_Dynamic.Lever)
		{
			ParseUseType((int)token["use_type"]);
			isUp = (bool)token["is_up"];
			isHolding = (bool)token["is_holding"];
			Hold = (bool)token["hold"];
			invokeUp = (bool)token["invokeUp"];
			isInvoked = (bool)token["isInvoked"];
			loadSound = isUp;
			if (reverseMove)
			{
				Vector3 localEulerAngles = new Vector3(base.transform.localEulerAngles.y, (float)token["lever_angle"], base.transform.localEulerAngles.z);
				base.transform.localEulerAngles = localEulerAngles;
			}
			else
			{
				Vector3 localEulerAngles2 = new Vector3(base.transform.localEulerAngles.x, (float)token["lever_angle"], base.transform.localEulerAngles.z);
				base.transform.localEulerAngles = localEulerAngles2;
			}
			if (isInvoked)
			{
				if (invokeUp)
				{
					InteractEvent?.Invoke();
				}
				else
				{
					DisabledEvent?.Invoke();
				}
			}
		}
		else if (dynamicType == Type_Dynamic.Valve)
		{
			rotateValue = (float)token["rotate_value"];
		}
		else if (dynamicType == Type_Dynamic.MovableInteract)
		{
			isInvoked = (bool)token["is_invoked"];
		}
	}
}
