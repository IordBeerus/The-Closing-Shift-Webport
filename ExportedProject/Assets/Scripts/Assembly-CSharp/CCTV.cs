using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CCTV : MonoBehaviour, ISaveable
{
	public List<Camera> Cameras = new List<Camera>();

	[Space(7f)]
	public Vector2Int renderTextureSize = new Vector2Int(512, 512);

	[Space(7f)]
	public int channel;

	public float antiSpam = 1f;

	public bool enableNoise;

	[Header("Renderers")]
	public MeshRenderer PowerButton;

	public MeshRenderer Display;

	[Header("Materials")]
	public Material OffMaterial;

	public Material RenderMaterial;

	[Header("Sounds")]
	public AudioClip OnSound;

	public AudioClip OffSound;

	public AudioClip ChangeChannelSound;

	private AudioSource audioSource;

	[Space(7f)]
	public bool isOn;

	private bool canChange = true;

	private Camera renderCamera;

	private RenderTexture currentRender;

	private void Start()
	{
		audioSource = GetComponent<AudioSource>();
		if (Cameras.Count > 0)
		{
			foreach (Camera camera in Cameras)
			{
				camera.enabled = false;
				if ((bool)camera.GetComponent<NoiseAndGrain>())
				{
					camera.GetComponent<NoiseAndGrain>().enabled = enableNoise;
				}
				else
				{
					Debug.LogError("NoiseAndGrain script does not found in " + camera.transform.parent.parent.parent.gameObject.name);
				}
			}
			currentRender = new RenderTexture(renderTextureSize.x, renderTextureSize.y, 16);
			currentRender.Create();
		}
		else
		{
			Debug.LogError("[CCTV] Please assign at least one cctv camera.");
		}
	}

	private void Update()
	{
		if (Cameras.Count == 0)
		{
			return;
		}
		renderCamera = Cameras[channel];
		renderCamera.enabled = true;
		if ((bool)currentRender)
		{
			renderCamera.targetTexture = currentRender;
		}
		if (isOn)
		{
			Display.material = RenderMaterial;
			PowerButton.material.EnableKeyword("_EMISSION");
			Display.material.SetTexture("_MainTex", currentRender);
			return;
		}
		foreach (Camera camera in Cameras)
		{
			camera.enabled = false;
		}
		Display.material = OffMaterial;
		PowerButton.material.DisableKeyword("_EMISSION");
	}

	public void ChangeChannel()
	{
		if (!isOn || !canChange)
		{
			return;
		}
		if ((bool)ChangeChannelSound)
		{
			AudioSource.PlayClipAtPoint(ChangeChannelSound, base.transform.position, 0.5f);
		}
		foreach (Camera camera in Cameras)
		{
			camera.enabled = false;
			camera.targetTexture = null;
		}
		channel = ((channel != Cameras.Count - 1) ? (channel + 1) : 0);
		canChange = false;
		StartCoroutine(WaitChange());
	}

	private IEnumerator WaitChange()
	{
		yield return new WaitForSeconds(antiSpam);
		canChange = true;
	}

	public void TurnOnOff()
	{
		if (!isOn)
		{
			if ((bool)OnSound)
			{
				audioSource.clip = OnSound;
			}
		}
		else if ((bool)OffSound)
		{
			audioSource.clip = OffSound;
		}
		audioSource.Play();
		isOn = !isOn;
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object>
		{
			{ "isOn", isOn },
			{ "channel", channel }
		};
	}

	public void OnLoad(JToken token)
	{
		channel = (int)token["channel"];
		isOn = (bool)token["isOn"];
	}
}
