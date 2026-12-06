using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class InteractiveLight : MonoBehaviour, ISaveable
{
	public enum InteractType
	{
		Lamp = 0,
		Switch = 1
	}

	public enum LightType
	{
		Normal = 0,
		Animation = 1
	}

	public InteractType interactType;

	public LightType lightType;

	public Light lightObj;

	public MeshRenderer emissionObj;

	public Electricity electricity;

	public Animation animationObj;

	public string animationName;

	public string switchOnAnim;

	public string switchOffAnim;

	public AudioClip SwitchOn;

	public AudioClip SwitchOff;

	public float volume = 1f;

	public bool isPoweredOn;

	private bool defaultPower;

	private void Awake()
	{
		if (!emissionObj)
		{
			emissionObj = GetComponent<MeshRenderer>();
		}
		if (!lightObj)
		{
			lightObj = GetComponentInChildren<Light>();
		}
		if ((bool)lightObj)
		{
			isPoweredOn = lightObj.enabled;
		}
	}

	private void Start()
	{
		defaultPower = isPoweredOn;
		if ((bool)electricity)
		{
			isPoweredOn = electricity.isPoweredOn && isPoweredOn;
		}
		if ((bool)animationObj && isPoweredOn && lightType == LightType.Animation)
		{
			if (interactType == InteractType.Lamp)
			{
				animationObj.Play(animationName);
			}
			else
			{
				animationObj.Play(switchOnAnim);
			}
		}
	}

	private void Update()
	{
		if (interactType == InteractType.Switch)
		{
			if ((bool)electricity)
			{
				if (electricity.isPoweredOn)
				{
					isPoweredOn = electricity.isPoweredOn && defaultPower;
				}
				else
				{
					isPoweredOn = false;
				}
			}
			return;
		}
		if (lightType == LightType.Animation)
		{
			if ((bool)electricity)
			{
				if (!electricity.isPoweredOn)
				{
					animationObj.Stop();
					lightObj.enabled = false;
				}
				else if (isPoweredOn && !animationObj.isPlaying)
				{
					animationObj.Play();
				}
			}
		}
		else if ((bool)electricity)
		{
			lightObj.enabled = electricity.isPoweredOn && isPoweredOn;
		}
		else
		{
			lightObj.enabled = isPoweredOn;
		}
		if ((bool)emissionObj && interactType == InteractType.Lamp)
		{
			if (lightObj.enabled)
			{
				emissionObj.material.SetColor("_EmissionColor", new Color(1f, 1f, 1f));
			}
			else
			{
				emissionObj.material.SetColor("_EmissionColor", new Color(0f, 0f, 0f));
			}
		}
	}

	public void UseObject()
	{
		if ((bool)electricity)
		{
			if (!electricity.isPoweredOn)
			{
				electricity.ShowOffHint();
			}
			else
			{
				SwitchLight();
			}
		}
		else
		{
			SwitchLight();
		}
	}

	public void ToNormalType(bool lightEnb)
	{
		lightType = LightType.Normal;
		animationObj.Stop();
		lightObj.enabled = lightEnb;
		defaultPower = lightEnb;
		isPoweredOn = lightEnb;
	}

	private void SwitchLight()
	{
		if (!isPoweredOn)
		{
			if (lightType == LightType.Animation)
			{
				if (interactType == InteractType.Lamp)
				{
					animationObj.Play(animationName);
				}
				else
				{
					animationObj.Play(switchOnAnim);
				}
			}
			if ((bool)SwitchOn)
			{
				AudioSource.PlayClipAtPoint(SwitchOn, base.transform.position, volume);
			}
			isPoweredOn = true;
			defaultPower = true;
			return;
		}
		if (lightType == LightType.Animation)
		{
			if (interactType == InteractType.Lamp)
			{
				animationObj.Stop();
				isPoweredOn = false;
				lightObj.enabled = false;
			}
			else
			{
				animationObj.Play(switchOffAnim);
			}
		}
		if ((bool)SwitchOff)
		{
			AudioSource.PlayClipAtPoint(SwitchOff, base.transform.position, volume);
		}
		isPoweredOn = false;
		defaultPower = false;
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object>
		{
			{ "isPoweredOn", isPoweredOn },
			{ "defaultPower", defaultPower }
		};
	}

	public void OnLoad(JToken token)
	{
		isPoweredOn = token["isPoweredOn"].ToObject<bool>();
		defaultPower = token["defaultPower"].ToObject<bool>();
		if ((bool)animationObj && isPoweredOn && isPoweredOn && lightType == LightType.Animation)
		{
			if (interactType == InteractType.Lamp)
			{
				animationObj.Play(animationName);
			}
			else
			{
				animationObj.Play(switchOnAnim);
			}
		}
	}
}
