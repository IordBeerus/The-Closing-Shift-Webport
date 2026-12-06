using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadSpider_Trap : MonoBehaviour
{
	public Vector2 trapDur = new Vector2(60f, 120f);

	public Animation anim;

	public string deathAnim;

	[Header("QTE")]
	public string damageColor = "Blue";

	public float decreaseSpd = 0.01f;

	public float increaseSpd = 0.03f;

	[Header("Sounds")]
	public List<AudioClip> attack;

	public List<AudioClip> shakeOff;

	public AudioClip playerFreeze;

	public AudioClip death;

	public HeadSpider_Behavior master;

	private Collider col;

	private PlayerController player;

	private Coroutine hurtCo;

	private Coroutine aliveDurCo;

	private HFPS_GameManager gameManager;

	private InputController input;

	private KeyCode UseKey;

	private float playerDist;

	private bool caught;

	private bool dead;

	private bool playerUnlock;

	private bool frozen;

	public float hp = 100f;

	private void Start()
	{
		aliveDurCo = StartCoroutine(TrapDuration());
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!dead && other.CompareTag("Player"))
		{
			caught = true;
			AudioSource.PlayClipAtPoint(shakeOff[Random.Range(0, shakeOff.Count - 1)], base.transform.position);
		}
	}

	private void FixedUpdate()
	{
		if (caught)
		{
			master.fillImage.gameObject.SetActive(value: true);
			master.escapeText.gameObject.SetActive(value: true);
			master.fillImage.fillAmount -= decreaseSpd;
		}
		else
		{
			master.fillImage.gameObject.SetActive(value: false);
			master.escapeText.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		if (caught)
		{
			ActivateQTE();
			if (aliveDurCo != null)
			{
				StopCoroutine(aliveDurCo);
			}
		}
		if (!caught && !dead && playerUnlock)
		{
			playerUnlock = false;
			player.controllable = true;
		}
	}

	private void ActivateQTE()
	{
		playerUnlock = true;
		player.controllable = false;
		gameManager.isPlayerCaught = true;
		if (!frozen)
		{
			frozen = true;
			AudioSource.PlayClipAtPoint(playerFreeze, base.transform.position);
		}
		if (Input.GetKeyDown(UseKey))
		{
			AudioSource.PlayClipAtPoint(shakeOff[Random.Range(0, shakeOff.Count - 1)], base.transform.position);
			master.fillImage.fillAmount += increaseSpd;
		}
		if (master.fillImage.fillAmount >= 1f && !dead)
		{
			dead = true;
			Die();
		}
	}

	public void Die()
	{
		if (hurtCo != null)
		{
			StopCoroutine(hurtCo);
			hurtCo = null;
		}
		gameManager.isPlayerCaught = false;
		master.fillImage.fillAmount = 0f;
		caught = false;
		AudioSource.PlayClipAtPoint(death, base.transform.position);
		col.enabled = false;
		if (playerUnlock)
		{
			playerUnlock = false;
			player.controllable = true;
		}
		StartCoroutine(Death());
		master.TrapRemoved();
	}

	private IEnumerator Death()
	{
		anim.Play(deathAnim);
		yield return new WaitForSeconds(1f);
		StartCoroutine(PostDeath());
	}

	private IEnumerator PostDeath()
	{
		yield return new WaitForSeconds(1.5f);
		base.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		if (input == null)
		{
			input = Singleton<InputController>.Instance;
			gameManager = Singleton<HFPS_GameManager>.Instance;
			player = gameManager.Player.GetComponent<PlayerController>();
			col = GetComponent<Collider>();
		}
		hp = 100f;
		col.enabled = true;
		dead = false;
		frozen = false;
	}

	private IEnumerator HurtVisualEffect()
	{
		yield return new WaitForSeconds(1.5f);
		AudioSource.PlayClipAtPoint(attack[Random.Range(0, attack.Count - 1)], base.transform.position);
		gameManager.healthManager.ApplyDamage(0.25f, soundOn: false);
		Singleton<HFPS_GameManager>.Instance.healthManager.painPanel.GetComponent<Animator>().Play(damageColor);
		hurtCo = null;
	}

	public void DisableSlime()
	{
		base.gameObject.SetActive(value: false);
	}

	private IEnumerator TrapDuration()
	{
		yield return new WaitForSeconds(Random.Range(trapDur.x, trapDur.y));
		StartCoroutine(Death());
		master.TrapRemoved();
	}
}
