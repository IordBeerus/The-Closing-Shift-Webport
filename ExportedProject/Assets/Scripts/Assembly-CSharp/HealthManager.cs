using System;
using System.Collections;
using System.Collections.Generic;
using ThunderWire.Helpers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
	public static HealthManager Instance;

	private HFPS_GameManager gameManager;

	private CameraBloodEffect bloodEffect;

	private PlayerController player;

	private Animator playerAnim;

	private RandomHelper rand = new RandomHelper();

	[Header("Health Settings")]
	public float Health = 100f;

	public float maximumHealth = 100f;

	public float lowHealth = 15f;

	public float maxRegenerateHealth = 100f;

	[Header("Player Low Health")]
	public bool lowHealthSettings;

	public float lowWalkSpeed;

	public float lowRunSpeed;

	private float normalWalk;

	private float normalRun;

	[Header("Regeneration")]
	public bool regeneration;

	public float regenerationSpeed;

	public float timeWaitAfterDamage;

	[Header("Pain")]
	public Image painPanel;

	public float painStopTime;

	public float maxPainAmount;

	public Animator impactCamAnim;

	public List<string> impactAnims;

	[Header("Audio Settings")]
	public AudioClip[] DamageSounds;

	[Range(0f, 1f)]
	public float Volume = 1f;

	[Header("Heal Effects")]
	public GameObject healFX;

	public AudioClip healSFX;

	[Header("Colors")]
	public Color HealthColor = new Color(255f, 255f, 255f);

	public Color AddHealthColor = new Color(0f, 0.8f, 0f);

	public Color LowHealthColor = new Color(0.9f, 0f, 0f);

	[Header("Health UI")]
	public Animator healthPulseAnim;

	public Text healthPercent;

	private Text HealthText;

	private Color CurColor = new Color(0f, 0f, 0f);

	private bool lowHealthMode;

	[HideInInspector]
	public bool isMaximum;

	[HideInInspector]
	public bool isDead;

	public UnityEvent OnDeath;

	private Coroutine painpanelCo;

	private Coroutine regenCo;

	private Coroutine painfadeCo;

	private Coroutine healCo;

	public string lastHitObj;

	private void Awake()
	{
		bloodEffect = Camera.main.GetComponent<CameraBloodEffect>();
		player = GetComponent<PlayerController>();
		Instance = this;
	}

	public void LastHitObject(string name)
	{
		lastHitObj = name;
	}

	private void Start()
	{
		gameManager = Singleton<HFPS_GameManager>.Instance;
		HealthText = gameManager.HealthText;
		CurColor = HealthColor;
		bloodEffect.bloodAmount = 0f;
		normalWalk = player.walkSpeed;
		normalRun = player.runningSpeed;
		playerAnim = BodyAnimator.Instance.anim;
	}

	private void FixedUpdate()
	{
		if (Health <= 100f)
		{
			Health += 0.04f;
		}
	}

	private void Update()
	{
		if (isDead)
		{
			return;
		}
		painPanel.color = new Color(0.3f, 0f, 0f, (100f - Health) / 100f);
		if ((bool)HealthText)
		{
			HealthText.text = Convert.ToInt32(Health).ToString();
			HealthText.color = CurColor;
		}
		if (Health <= lowHealth)
		{
			CurColor = Color.Lerp(CurColor, LowHealthColor, Seno(6f, 0.1f) * 5f + 0.5f);
			if (!lowHealthMode && bloodEffect.bloodAmount != maxPainAmount)
			{
				DisableCoroutines();
				bloodEffect.bloodAmount = maxPainAmount;
				_ = lowHealthSettings;
				lowHealthMode = true;
			}
		}
		else if (lowHealthMode)
		{
			DisableCoroutines();
			painfadeCo = StartCoroutine(PainFade(2f));
			CurColor = Color.Lerp(CurColor, HealthColor, Seno(6f, 0.1f) * 5f + 0.5f);
			_ = lowHealthSettings;
			lowHealthMode = false;
		}
		else
		{
			CurColor = Color.Lerp(CurColor, HealthColor, Time.deltaTime * 0.0075f);
		}
		if (Health <= 0f || (double)Health <= 0.9)
		{
			Die();
		}
		if (Health >= maximumHealth)
		{
			Health = maximumHealth;
			isMaximum = true;
		}
		else
		{
			isMaximum = false;
		}
		HealthUI();
	}

	private void HealthUI()
	{
	}

	public void Die()
	{
		Health = 0f;
		gameManager.ShowDeadPanel();
		isDead = true;
		if (playerAnim != null)
		{
			playerAnim.Play("Death");
		}
		OnDeath.Invoke();
	}

	public void ApplyDamage(float damage, string hitObj)
	{
		lastHitObj = hitObj;
		if (painpanelCo == null)
		{
			painpanelCo = StartCoroutine(ActivatePainPanel());
		}
		if (Health <= 0f)
		{
			return;
		}
		Health -= damage;
		if (DamageSounds.Length != 0)
		{
			GetComponent<AudioSource>().PlayOneShot(DamageSounds[rand.Range(0, DamageSounds.Length)], Volume);
		}
		if (playerAnim != null)
		{
			playerAnim.Play("Take Hit");
		}
		if (regeneration)
		{
			StopCoroutine(Regenerate());
			regenCo = StartCoroutine(Regenerate());
		}
		if (Health <= lowHealth)
		{
			DisableCoroutines();
			bloodEffect.bloodAmount = maxPainAmount;
			_ = lowHealthSettings;
			lowHealthMode = true;
		}
		else
		{
			float num = bloodEffect.bloodAmount + 0.1f;
			if (num >= maxPainAmount)
			{
				num = maxPainAmount;
				bloodEffect.bloodAmount = num;
			}
			else
			{
				bloodEffect.bloodAmount = num;
			}
			DisableCoroutines();
			painfadeCo = StartCoroutine(PainFade(2f));
		}
		PlayImpactOnCam();
	}

	public void ApplyDamage(float damage, bool soundOn)
	{
		if (painpanelCo == null)
		{
			painpanelCo = StartCoroutine(ActivatePainPanel());
		}
		if (Health <= 0f)
		{
			return;
		}
		Health -= damage;
		if (soundOn && DamageSounds.Length != 0)
		{
			GetComponent<AudioSource>().PlayOneShot(DamageSounds[rand.Range(0, DamageSounds.Length)], Volume);
		}
		if (playerAnim != null)
		{
			playerAnim.Play("Take Hit");
		}
		if (regeneration)
		{
			StopCoroutine(Regenerate());
			regenCo = StartCoroutine(Regenerate());
		}
		if (Health <= lowHealth)
		{
			DisableCoroutines();
			bloodEffect.bloodAmount = maxPainAmount;
			_ = lowHealthSettings;
			lowHealthMode = true;
		}
		else
		{
			float num = bloodEffect.bloodAmount + 0.1f;
			if (num >= maxPainAmount)
			{
				num = maxPainAmount;
				bloodEffect.bloodAmount = num;
			}
			else
			{
				bloodEffect.bloodAmount = num;
			}
			DisableCoroutines();
			painfadeCo = StartCoroutine(PainFade(2f));
		}
		PlayImpactOnCam();
	}

	public void ApplyDamage(float damage)
	{
		if (painpanelCo == null)
		{
			painpanelCo = StartCoroutine(ActivatePainPanel());
		}
		if (Health <= 0f)
		{
			return;
		}
		Health -= damage;
		if (DamageSounds.Length != 0)
		{
			GetComponent<AudioSource>().PlayOneShot(DamageSounds[rand.Range(0, DamageSounds.Length)], Volume);
		}
		if (regeneration)
		{
			StopCoroutine(Regenerate());
			regenCo = StartCoroutine(Regenerate());
		}
		if (playerAnim != null)
		{
			playerAnim.Play("Take Hit");
		}
		if (Health <= lowHealth)
		{
			DisableCoroutines();
			bloodEffect.bloodAmount = maxPainAmount;
			_ = lowHealthSettings;
			lowHealthMode = true;
		}
		else
		{
			float num = bloodEffect.bloodAmount + 0.1f;
			if (num >= maxPainAmount)
			{
				num = maxPainAmount;
				bloodEffect.bloodAmount = num;
			}
			else
			{
				bloodEffect.bloodAmount = num;
			}
			DisableCoroutines();
			painfadeCo = StartCoroutine(PainFade(2f));
		}
		PlayImpactOnCam();
	}

	private void PlayImpactOnCam()
	{
		impactCamAnim.Play(impactAnims[UnityEngine.Random.Range(0, impactAnims.Count)]);
	}

	private void DisableCoroutines()
	{
		if (painfadeCo != null)
		{
			StopCoroutine(painfadeCo);
		}
		if (healCo != null)
		{
			StopCoroutine(healCo);
		}
		if (regenCo != null)
		{
			StopCoroutine(regenCo);
		}
	}

	private IEnumerator ActivatePainPanel()
	{
		painPanel.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(2f);
		painPanel.gameObject.SetActive(value: false);
		painpanelCo = null;
	}

	public void ApplyHeal(float heal)
	{
		if (Health > 0f && !isMaximum)
		{
			Health += heal;
			CurColor = AddHealthColor;
			healCo = StartCoroutine(HealEffect());
			GetComponent<AudioSource>().PlayOneShot(healSFX);
		}
		if (isMaximum)
		{
			CurColor = AddHealthColor;
			healCo = StartCoroutine(HealEffect());
			GetComponent<AudioSource>().PlayOneShot(healSFX);
		}
	}

	private IEnumerator HealEffect()
	{
		healFX.SetActive(value: true);
		yield return new WaitForSeconds(1f);
		healFX.SetActive(value: false);
	}

	public static float Seno(float rate, float amp, float offset = 0f)
	{
		return Mathf.Cos((Time.time + offset) * rate) * amp;
	}

	private IEnumerator PainFade(float wait)
	{
		yield return new WaitForSeconds(wait);
		float currentValue = bloodEffect.bloodAmount;
		float t = 0f;
		while (t < 1f)
		{
			t += Time.deltaTime / (painStopTime * 10f);
			bloodEffect.bloodAmount = Mathf.Lerp(currentValue, 0f, t);
			yield return null;
		}
	}

	private IEnumerator Regenerate()
	{
		yield return new WaitForSeconds(timeWaitAfterDamage);
		while (Health <= maxRegenerateHealth)
		{
			Health += Time.deltaTime * regenerationSpeed;
			yield return null;
		}
	}
}
