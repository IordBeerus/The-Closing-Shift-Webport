using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class InteractiveItem : MonoBehaviour, ISaveable
{
	[Serializable]
	public class MessageTip
	{
		public string InputString;

		public string KeyMessage;
	}

	public enum Type
	{
		OnlyExamine = 0,
		GenericItem = 1,
		InventoryItem = 2,
		ArmsItem = 3,
		BackpackExpand = 4
	}

	public enum ExamineType
	{
		None = 0,
		Object = 1,
		AdvancedObject = 2,
		Paper = 3
	}

	public enum ExamineRotate
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Both = 3
	}

	public enum MessageType
	{
		None = 0,
		Hint = 1,
		PickupHint = 2,
		Message = 3,
		ItemName = 4
	}

	public enum DisableType
	{
		Disable = 0,
		Destroy = 1,
		None = 2
	}

	private AudioSource audioSource;

	public Type ItemType = Type.GenericItem;

	public ExamineType examineType;

	public ExamineRotate examineRotate = ExamineRotate.Both;

	public MessageType messageType;

	public DisableType disableType;

	public string ItemName;

	public string Message;

	public float MessageTime = 3f;

	public MessageTip[] MessageTips;

	public AudioClip PickupSound;

	public AudioClip ExamineSound;

	[Range(0f, 1f)]
	public float Volume = 1f;

	public int Amount = 1;

	public bool pickupSwitch;

	public bool markLightObject;

	public bool examineCollect;

	public bool enableCursor;

	public bool showItemName;

	public bool floatingIconEnabled = true;

	public int WeaponID;

	public int InventoryID;

	public int BackpackExpand;

	public float ExamineDistance;

	public bool faceToCamera;

	[Tooltip("Colliders which will be disabled when object will be examined.")]
	public Collider[] CollidersDisable;

	[Tooltip("Colliders which will be enabled when object will be examined.")]
	public Collider[] CollidersEnable;

	[Multiline]
	public string paperReadText;

	public int textSize;

	public Vector3 faceRotation;

	public bool isExamined;

	private void Start()
	{
		audioSource = Singleton<ScriptManager>.Instance.SoundEffects;
	}

	public void UseObject()
	{
		if (ItemType == Type.OnlyExamine)
		{
			return;
		}
		if ((bool)PickupSound)
		{
			audioSource.clip = PickupSound;
			audioSource.volume = Volume;
			audioSource.Play();
		}
		MonoBehaviour[] components = GetComponents<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in components)
		{
			if (typeof(IItemEvent).IsAssignableFrom(monoBehaviour.GetType()))
			{
				(monoBehaviour as IItemEvent).DoEvent();
			}
		}
		if (disableType == DisableType.Destroy)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (disableType == DisableType.Disable)
		{
			DisableObject(state: false);
		}
	}

	public void DisableObject(bool state)
	{
		if (state)
		{
			return;
		}
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().collisionDetectionMode = CollisionDetectionMode.Discrete;
			GetComponent<Rigidbody>().useGravity = false;
			GetComponent<Rigidbody>().isKinematic = true;
		}
		GetComponent<MeshRenderer>().enabled = false;
		GetComponent<Collider>().enabled = false;
		if (base.transform.childCount <= 0)
		{
			return;
		}
		foreach (Transform item in base.transform.transform)
		{
			item.gameObject.SetActive(value: false);
		}
	}

	public Dictionary<string, object> OnSave()
	{
		if ((bool)GetComponent<MeshRenderer>())
		{
			return new Dictionary<string, object>
			{
				{
					"isDisabled",
					GetComponent<MeshRenderer>().enabled
				},
				{
					"position",
					base.transform.position
				},
				{
					"rotation",
					base.transform.eulerAngles
				}
			};
		}
		return null;
	}

	public void OnLoad(JToken token)
	{
		DisableObject(token["isDisabled"].ToObject<bool>());
		base.transform.position = token["position"].ToObject<Vector3>();
		base.transform.eulerAngles = token["rotation"].ToObject<Vector3>();
	}
}
