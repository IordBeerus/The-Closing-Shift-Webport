using UnityEngine;
using UnityEngine.Events;

public class InteractEvents : MonoBehaviour
{
	public enum Type
	{
		Interact = 0,
		Animation = 1,
		Event = 2
	}

	public enum Repeat
	{
		Once = 0,
		MoreTimes = 1,
		OnOff = 2
	}

	public Type InteractType;

	public Repeat RepeatMode = Repeat.MoreTimes;

	[Space(7f)]
	public GameObject InteractObject;

	public string InteractMessage = "UseObject";

	[Header("Animation")]
	public string AnimationName;

	public float AnimationSpeed = 1f;

	[Header("Event")]
	public UnityEvent InteractEvent;

	public UnityEvent InteractBackEvent;

	[Space(7f)]
	public AudioClip InteractSound;

	private bool isInteracted;

	private void Start()
	{
		if (!InteractObject)
		{
			InteractObject = base.gameObject;
		}
	}

	public void Interact()
	{
		UseObject();
	}

	public void UseObject()
	{
		if (InteractType == Type.Interact)
		{
			InteractObject.SendMessage(InteractMessage, SendMessageOptions.DontRequireReceiver);
		}
		else if (InteractType == Type.Animation)
		{
			if (RepeatMode == Repeat.Once)
			{
				if (!isInteracted)
				{
					InteractObject.GetComponent<Animation>()[AnimationName].speed = AnimationSpeed;
					InteractObject.GetComponent<Animation>().Play(AnimationName);
					if ((bool)InteractSound)
					{
						AudioSource.PlayClipAtPoint(InteractSound, base.transform.position, 0.75f);
					}
					isInteracted = true;
				}
			}
			else if (!InteractObject.GetComponent<Animation>().isPlaying)
			{
				InteractObject.GetComponent<Animation>()[AnimationName].speed = AnimationSpeed;
				InteractObject.GetComponent<Animation>().Play(AnimationName);
				if ((bool)InteractSound)
				{
					AudioSource.PlayClipAtPoint(InteractSound, base.transform.position, 0.75f);
				}
			}
		}
		else
		{
			if (InteractType != Type.Event)
			{
				return;
			}
			if (RepeatMode == Repeat.Once)
			{
				if (!isInteracted)
				{
					InteractEvent.Invoke();
					isInteracted = true;
				}
			}
			else if (RepeatMode == Repeat.MoreTimes)
			{
				InteractEvent.Invoke();
			}
			else if (RepeatMode == Repeat.OnOff)
			{
				if (!isInteracted)
				{
					InteractEvent.Invoke();
					isInteracted = true;
				}
				else
				{
					InteractBackEvent.Invoke();
					isInteracted = false;
				}
			}
		}
	}
}
