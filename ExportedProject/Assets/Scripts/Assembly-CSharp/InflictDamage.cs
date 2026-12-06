using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class InflictDamage : MonoBehaviour
{
	private PlayerController player;

	private HealthManager playerHealth;

	public bool sfxOnEnable;

	public AudioClip[] AttackSound;

	public float damageDelay = 1.5f;

	public float damageAmount = 30f;

	public GameObject bloodParticle;

	public UnityEvent OnHitSuccess;

	private Coroutine co;

	private bool inTrigger;

	private Collider col;

	public bool activateViaScript;

	private void Start()
	{
		col = GetComponent<Collider>();
		player = Singleton<PlayerController>.Instance;
		playerHealth = HealthManager.Instance;
	}

	private void OnDisable()
	{
		if (co != null)
		{
			StopCoroutine(co);
			co = null;
		}
	}

	private void Update()
	{
		if (inTrigger && !activateViaScript)
		{
			OnHitSuccess.Invoke();
			if (co == null)
			{
				co = StartCoroutine(DmgDelay());
			}
		}
	}

	public void ApplyDmg()
	{
		if (bloodParticle != null)
		{
			Object.Instantiate(bloodParticle).transform.position = base.transform.position;
		}
		if (AttackSound.Length != 0 && !sfxOnEnable)
		{
			AudioSource.PlayClipAtPoint(AttackSound[Random.Range(0, AttackSound.Length)], base.transform.position);
		}
		playerHealth.ApplyDamage(damageAmount);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && co == null && col.enabled)
		{
			inTrigger = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && col.enabled)
		{
			inTrigger = false;
		}
	}

	private IEnumerator DmgDelay()
	{
		ApplyDmg();
		if (AttackSound.Length != 0)
		{
			AudioSource.PlayClipAtPoint(AttackSound[Random.Range(0, AttackSound.Length)], base.transform.position);
		}
		inTrigger = false;
		yield return new WaitForSeconds(damageDelay);
		co = null;
	}
}
