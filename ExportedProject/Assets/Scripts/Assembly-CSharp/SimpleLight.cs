using UnityEngine;

public class SimpleLight : MonoBehaviour
{
	public enum LightType
	{
		Static = 0,
		SwitchControlled = 1,
		Flickering = 2
	}

	private Animation anim;

	private MeshRenderer meshRenderer;

	public LightType lightType;

	public Light lightObj;

	public Electricity electricity;

	public InteractiveLight interactiveLight;

	private void Awake()
	{
		if (lightType == LightType.Flickering)
		{
			anim = GetComponent<Animation>();
		}
		meshRenderer = GetComponent<MeshRenderer>();
	}

	private void Update()
	{
		if (lightType == LightType.Flickering)
		{
			if (!anim.isPlaying)
			{
				if ((bool)electricity)
				{
					if (electricity.isPoweredOn)
					{
						anim.Play();
						lightObj.enabled = true;
					}
					else
					{
						anim.Stop();
						lightObj.enabled = false;
					}
				}
				else
				{
					anim.Play();
					lightObj.enabled = true;
				}
			}
		}
		else if (lightType == LightType.SwitchControlled)
		{
			lightObj.enabled = interactiveLight.isPoweredOn;
		}
		else if ((bool)electricity)
		{
			lightObj.enabled = electricity.isPoweredOn;
		}
		Material[] materials = meshRenderer.materials;
		foreach (Material material in materials)
		{
			if (lightObj.enabled)
			{
				material.SetColor("_EmissionColor", new Color(1f, 1f, 1f));
			}
			else
			{
				material.SetColor("_EmissionColor", new Color(0f, 0f, 0f));
			}
		}
	}
}
