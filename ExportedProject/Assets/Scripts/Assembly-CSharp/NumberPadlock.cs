using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;

public class NumberPadlock : MonoBehaviour, ISaveable
{
	public enum DigitPrefix
	{
		One = 0,
		Two = 1,
		Three = 2,
		Four = 3,
		Five = 4
	}

	public bool useWithCursor;

	public Camera refCam;

	public LayerMask hitLayer;

	private ExamineManager examineManager;

	[Tooltip("Code must have maximum 3 digits! (999)")]
	public int UnlockCode = 123;

	[Space(10f)]
	public float DigitRotateAngle;

	public float RotateSpeed;

	public float UnlockWaitTime;

	[Space(10f)]
	public Animation m_animation;

	public string unlockAnimation;

	public AudioClip UnlockSound;

	[Space(10f)]
	public UnityEvent UnlockEvent;

	private int CurrentCode;

	private int digits1_num;

	private int digits2_num;

	private int digits3_num;

	private int digits4_num;

	private bool isPlayed;

	private bool isUnlocked;

	private void Start()
	{
		examineManager = Singleton<ScriptManager>.Instance.GetComponent<ExamineManager>();
		NumberPadlockDigits[] componentsInChildren = GetComponentsInChildren<NumberPadlockDigits>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].numberPadlock = this;
		}
		examineManager.onDropObject += delegate
		{
			if (isUnlocked)
			{
				base.gameObject.SetActive(value: false);
			}
		};
	}

	public void InteractDigit(DigitPrefix prefix)
	{
		switch (prefix)
		{
		case DigitPrefix.One:
			digits1_num++;
			if (digits1_num > 9)
			{
				digits1_num = 0;
			}
			break;
		case DigitPrefix.Two:
			digits2_num++;
			if (digits2_num > 9)
			{
				digits2_num = 0;
			}
			break;
		case DigitPrefix.Three:
			digits3_num++;
			if (digits3_num > 9)
			{
				digits3_num = 0;
			}
			break;
		case DigitPrefix.Four:
			digits4_num++;
			if (digits4_num > 9)
			{
				digits4_num = 0;
			}
			break;
		}
	}

	private void Update()
	{
		CurrentCode = int.Parse(digits1_num.ToString() + digits2_num + digits3_num + digits4_num);
		if (!isUnlocked)
		{
			if (CurrentCode == UnlockCode)
			{
				isUnlocked = true;
				StartCoroutine(WaitUnlock());
			}
			else
			{
				StopAllCoroutines();
			}
		}
	}

	private IEnumerator WaitUnlock()
	{
		yield return new WaitForSeconds(UnlockWaitTime);
		if ((bool)m_animation && !string.IsNullOrEmpty(unlockAnimation))
		{
			if (!isPlayed)
			{
				if ((bool)UnlockSound)
				{
					AudioSource.PlayClipAtPoint(UnlockSound, base.transform.position, 0.75f);
				}
				m_animation.wrapMode = WrapMode.Once;
				m_animation.Play(unlockAnimation);
				isPlayed = true;
			}
			yield return new WaitUntil(() => !m_animation.isPlaying);
			yield return new WaitForSeconds(0.5f);
		}
		NumberPadlockDigits[] componentsInChildren = GetComponentsInChildren<NumberPadlockDigits>();
		for (int num = 0; num < componentsInChildren.Length; num++)
		{
			componentsInChildren[num].isUsable = false;
		}
		Debug.Log("asdf");
		UnlockEvent.Invoke();
		examineManager.CancelExamine();
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object> { { "isUnlocked", isUnlocked } };
	}

	public void OnLoad(JToken token)
	{
		isUnlocked = token["isUnlocked"].ToObject<bool>();
		if (isUnlocked)
		{
			UnlockEvent.Invoke();
			base.gameObject.SetActive(value: false);
		}
	}
}
