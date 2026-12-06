using System.Collections;
using I2.Loc;
using ThunderWire.Helpers;
using UnityEngine;
using UnityEngine.UI;

public class AnxietySystem : MonoBehaviour
{
	public bool DisableScript;

	public string intInfoDuringPanic = "I have no time for this!";

	public Localize infoPanicLoc;

	public Text itemInfoText;

	[Header("Player Panic Properties")]
	public float panicDur = 7f;

	public float spdMultiply = 1.5f;

	public float sensDullMultiply = 0.5f;

	public float inDarkIncrSpd = 0.001f;

	public float healSpd = 0.002f;

	public Slider gauge;

	private Image gaugeRedBar;

	private Color gaugeDefaultClr;

	public Text panicLabel;

	public LayerMask litRayMask;

	[HideInInspector]
	public Animator playerBodyAnim;

	[Header("Audio")]
	public AudioSource anxietyAS;

	public AudioSource playerPanicAS;

	public AudioSource playerDamageAS;

	public AudioSource gaugeWarningM;

	public AudioSource gaugeWarningL;

	private RandomHelper rand = new RandomHelper();

	private float level;

	private float playerDist;

	private Vector3 dir;

	private float oriRunSpd;

	private float enemyOriRunSpd;

	private HFPS_GameManager gameManager;

	private PlayerController playerController;

	private HealthManager healthManager;

	private InteractManager intManager;

	private Coroutine panicSFXco;

	private Light lite;

	private Setsuna_AI setsuna;

	private MouseLook mouseLook;

	private bool gotDefaultSens;

	private float defaultSens;

	private Coroutine panicCo;

	public static AnxietySystem Instance;

	public bool inLight;

	public bool inPanic;

	[HideInInspector]
	public int playerLayer;

	private Coroutine flickerCo;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		setsuna = Setsuna_AI.setsunaInstance;
		gameManager = Singleton<HFPS_GameManager>.Instance;
		playerController = gameManager.Player.GetComponent<PlayerController>();
		healthManager = HealthManager.Instance;
		playerLayer = LayerMask.NameToLayer("Player");
		lite = GetComponent<Light>();
		oriRunSpd = playerController.runningSpeed;
		mouseLook = MouseLook.Instance;
		intManager = InteractManager.Instance;
		playerBodyAnim = BodyAnimator.Instance.anim;
		FindEnemy();
		gaugeRedBar = gauge.GetComponentInChildren<Image>();
		gaugeDefaultClr = gaugeRedBar.color;
		intInfoDuringPanic = infoPanicLoc.mTranslation;
	}

	private void FindEnemy()
	{
		setsuna = Setsuna_AI.setsunaInstance;
		if (setsuna != null)
		{
			enemyOriRunSpd = setsuna.runSpd;
		}
	}

	private void Update()
	{
		if (!DisableScript)
		{
			InNOutLight();
			AnxietyCheck();
			PanicPlayerAnimation();
			PanicAudio();
			PanicEffectOnPlayer();
			DisableItemInfoTextDuringPanic();
			PanicMeterWarning();
			PlayerCalmDown();
		}
	}

	private void PlayerCalmDown()
	{
		if (setsuna == null)
		{
			FindEnemy();
		}
		else if (!setsuna.gameObject.activeSelf)
		{
			FindEnemy();
		}
		if (inPanic && panicCo == null)
		{
			panicCo = StartCoroutine(PanicDuration());
		}
	}

	private void PanicMeterWarning()
	{
		if (gauge.value > 0.7f)
		{
			if (gauge.value >= 1f)
			{
				if (flickerCo != null)
				{
					gaugeRedBar.color = gaugeDefaultClr;
					StopCoroutine(flickerCo);
					flickerCo = null;
				}
				if (gaugeWarningL.isPlaying)
				{
					gaugeWarningL.Stop();
				}
				if (gaugeWarningM.isPlaying)
				{
					gaugeWarningM.Stop();
				}
			}
			else if (gauge.value > 0.9f)
			{
				if (flickerCo == null)
				{
					flickerCo = StartCoroutine(Flicker(0.05f));
				}
				if (!gaugeWarningL.isPlaying)
				{
					gaugeWarningL.Play();
				}
				if (gaugeWarningM.isPlaying)
				{
					gaugeWarningM.Stop();
				}
			}
			else
			{
				if (flickerCo == null)
				{
					flickerCo = StartCoroutine(Flicker(0.1f));
				}
				if (!gaugeWarningM.isPlaying)
				{
					gaugeWarningM.Play();
				}
				if (gaugeWarningL.isPlaying)
				{
					gaugeWarningL.Stop();
				}
			}
		}
		else
		{
			if (gaugeWarningL.isPlaying)
			{
				gaugeWarningL.Stop();
			}
			if (gaugeWarningM.isPlaying)
			{
				gaugeWarningM.Stop();
			}
		}
	}

	private IEnumerator Flicker(float flickerSpd)
	{
		gaugeRedBar.color = Color.clear;
		yield return new WaitForSeconds(flickerSpd);
		gaugeRedBar.color = gaugeDefaultClr;
		flickerCo = null;
	}

	private void DisableItemInfoTextDuringPanic()
	{
		if (inPanic)
		{
			if (intManager.hittingObj)
			{
				itemInfoText.text = intInfoDuringPanic;
			}
			else
			{
				itemInfoText.text = "";
			}
		}
		else if (itemInfoText.text == intInfoDuringPanic)
		{
			itemInfoText.text = "";
		}
	}

	private void PanicEffectOnPlayer()
	{
		if (inPanic)
		{
			playerController.runningSpeed = oriRunSpd * spdMultiply;
			if (!gotDefaultSens)
			{
				defaultSens = mouseLook.sensitivityX;
				mouseLook.sensitivityX = defaultSens * sensDullMultiply;
				mouseLook.sensitivityY = defaultSens * sensDullMultiply;
				gotDefaultSens = true;
			}
		}
		else
		{
			playerController.runningSpeed = oriRunSpd;
			if (gotDefaultSens)
			{
				mouseLook.sensitivityX = defaultSens;
				mouseLook.sensitivityY = defaultSens;
				gotDefaultSens = false;
			}
		}
	}

	public void DisableAnxiety()
	{
		DisableScript = true;
	}

	public void EnableAnxiety()
	{
		DisableScript = false;
	}

	private void PanicAudio()
	{
		if (healthManager.isDead)
		{
			if (anxietyAS.isPlaying)
			{
				anxietyAS.Stop();
				playerPanicAS.Stop();
			}
			return;
		}
		if (inPanic)
		{
			if (panicSFXco == null)
			{
				panicSFXco = StartCoroutine(PlayerPanicSFXInterval());
			}
			if (!anxietyAS.isPlaying)
			{
				anxietyAS.Play();
				playerPanicAS.Play();
			}
			return;
		}
		if (panicSFXco != null)
		{
			StopCoroutine(panicSFXco);
			panicSFXco = null;
		}
		if (anxietyAS.isPlaying)
		{
			anxietyAS.Stop();
			playerPanicAS.Stop();
		}
	}

	private IEnumerator PlayerPanicSFXInterval()
	{
		if (healthManager.DamageSounds.Length != 0)
		{
			playerDamageAS.PlayOneShot(healthManager.DamageSounds[rand.Range(0, healthManager.DamageSounds.Length)], healthManager.Volume);
		}
		yield return new WaitForSeconds(6f);
		panicSFXco = null;
	}

	private void PanicPlayerAnimation()
	{
		if (inPanic)
		{
			playerBodyAnim.SetBool("Panic", value: true);
		}
		else
		{
			playerBodyAnim.SetBool("Panic", value: false);
		}
	}

	private void InNOutLight()
	{
		if (!gameManager.isPlayerTalking && !gameManager.isPlayerInCutscene)
		{
			if (!inLight)
			{
				gauge.value += inDarkIncrSpd * Time.deltaTime;
			}
			else if (!inPanic)
			{
				gauge.value -= healSpd * Time.deltaTime;
			}
			if (gauge.value == 0f)
			{
				gauge.gameObject.SetActive(value: false);
			}
			else
			{
				gauge.gameObject.SetActive(value: true);
			}
		}
	}

	private void AnxietyCheck()
	{
		if (gauge.value == 1f)
		{
			StartPanic();
		}
		if (inPanic)
		{
			panicLabel.gameObject.SetActive(value: true);
		}
		else
		{
			panicLabel.gameObject.SetActive(value: false);
		}
	}

	private void StartPanic()
	{
		if (!inPanic)
		{
			setsuna.goFindPlayer = true;
			inPanic = true;
		}
	}

	private IEnumerator PanicDuration()
	{
		yield return new WaitForSeconds(panicDur);
		if (setsuna != null)
		{
			if (setsuna.goFindPlayer)
			{
				setsuna.CouldntFindPlayer();
				StopPanic();
			}
			if (setsuna.state == "patrolling")
			{
				setsuna.CouldntFindPlayer();
				StopPanic();
			}
		}
		else
		{
			StopPanic();
		}
		panicCo = null;
	}

	public void StopPanic()
	{
		gauge.value = 0f;
		inPanic = false;
	}

	public void PlayerDetected()
	{
		if (setsuna == null)
		{
			FindEnemy();
		}
		else if (!setsuna.gameObject.activeSelf)
		{
			FindEnemy();
		}
		if (setsuna != null)
		{
			if (!setsuna.goFindPlayer && panicCo != null)
			{
				StopCoroutine(panicCo);
				panicCo = null;
			}
		}
		else if (panicCo != null)
		{
			StopCoroutine(panicCo);
			panicCo = null;
		}
		inPanic = true;
		gauge.value = 1f;
	}
}
