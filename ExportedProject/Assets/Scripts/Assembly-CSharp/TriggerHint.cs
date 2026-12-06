using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using ThunderWire.Utility;
using UnityEngine;

public class TriggerHint : MonoBehaviour, ISaveable
{
	public string Hint;

	public float TimeShow;

	public float ShowAfter;

	[Header("Extra")]
	public AudioClip HintSound;

	private float timer;

	private bool timedShow;

	private bool isShown;

	private HFPS_GameManager gameManager;

	private InputController inputController;

	private AudioSource soundEffects;

	private void Start()
	{
		gameManager = Singleton<HFPS_GameManager>.Instance;
		inputController = Singleton<InputController>.Instance;
		soundEffects = (GetComponent<AudioSource>() ? GetComponent<AudioSource>() : null);
		if ((bool)HintSound && !soundEffects)
		{
			Debug.LogError("[TriggerHint] HintSound require an a AudioSource Component!");
		}
		if ((bool)soundEffects)
		{
			soundEffects.spatialBlend = 0f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") || isShown || !gameManager || !inputController)
		{
			return;
		}
		char[] source = Hint.ToCharArray();
		if (source.Contains('{') && source.Contains('}'))
		{
			string replace = inputController.GetInput(Hint.GetBetween('{', '}')).ToString();
			Hint = Hint.ReplacePart('{', '}', replace);
		}
		if (ShowAfter > 0f)
		{
			timedShow = true;
			return;
		}
		if (!string.IsNullOrEmpty(Hint))
		{
			gameManager.ShowHint(Hint, TimeShow);
		}
		if ((bool)HintSound && (bool)soundEffects)
		{
			soundEffects.clip = HintSound;
			soundEffects.Play();
		}
		isShown = true;
	}

	private void Update()
	{
		if (!timedShow || isShown)
		{
			return;
		}
		timer += Time.fixedDeltaTime;
		if (timer >= ShowAfter)
		{
			if (!string.IsNullOrEmpty(Hint))
			{
				gameManager.ShowHint(Hint, TimeShow);
			}
			if ((bool)HintSound && (bool)soundEffects)
			{
				soundEffects.clip = HintSound;
				soundEffects.Play();
			}
			isShown = true;
		}
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object>
		{
			{ "enabled", base.enabled },
			{ "isShown", isShown }
		};
	}

	public void OnLoad(JToken token)
	{
		base.enabled = token["enabled"].ToObject<bool>();
		isShown = token["isShown"].ToObject<bool>();
	}
}
