using System.Collections;
using UnityEngine;

public class Kubinashi_Behavior : Enemy_AI
{
	[Header("Fading Properties")]
	public Vector2 detectFadeInTimer = new Vector2(10f, 15f);

	public float fadeInAtkTimer = 2.5f;

	public float fadeInSpd = 0.6f;

	public float fadeOutSpd = 0.6f;

	public Material bodyMat;

	public Color defaultClr;

	public Color fadedClr;

	[Header("On Vanish")]
	public float vanishDur = 5f;

	[HideInInspector]
	public bool forceFadeOut;

	[HideInInspector]
	public bool vanishing;

	[HideInInspector]
	public bool timeReset;

	[HideInInspector]
	public bool slowlyWalk;

	[HideInInspector]
	public bool onceLit;

	[HideInInspector]
	public bool isFading;

	private float t;

	private float x;

	private FlashlightAttackManager flashlight;

	private Collider col;

	private Coroutine FadeInAtkCo;

	private Coroutine LightToleranceCo;

	public Coroutine VanishCo;

	public override void Start()
	{
		base.Start();
		flashlight = FlashlightAttackManager.Instance;
		col = GetComponent<Collider>();
		col.enabled = false;
		bodyMat.color = Color.clear;
		base.stateMachine.ChangeState(Patrolling.Instance);
	}

	public override void Update()
	{
		FadeInNOut();
		if (!vanishing)
		{
			FlashlightOnBehavior();
			base.Update();
		}
	}

	public override void AttackState()
	{
	}

	public override void OnTriggerEnter(Collider other)
	{
	}

	private void FlashlightOnBehavior()
	{
		if (state == "attacking" || flashlight.curWeapon == null)
		{
			return;
		}
		if (flashlight.affectedObjJustInTrg == base.gameObject && flashlight.curWeapon.name == "Flashlight")
		{
			onceLit = true;
			base.stateMachine.ChangeState(Kubinashi_LightOn.Instance);
			if (LightToleranceCo == null)
			{
				LightToleranceCo = StartCoroutine(LightTolerance());
			}
			if (FadeInAtkCo != null)
			{
				StopCoroutine(FadeInAtkCo);
				FadeInAtkCo = null;
			}
		}
		else
		{
			if (!onceLit)
			{
				return;
			}
			onceLit = false;
			if (LightToleranceCo != null)
			{
				StopCoroutine(LightToleranceCo);
				LightToleranceCo = null;
			}
			if (FadeInAtkCo == null)
			{
				FadeInAtkCo = StartCoroutine(Attack());
				return;
			}
			if (FadeInAtkCo != null)
			{
				StopCoroutine(FadeInAtkCo);
				FadeInAtkCo = null;
			}
			col.enabled = false;
			FadeInAtkCo = StartCoroutine(Attack());
		}
	}

	private IEnumerator LightTolerance()
	{
		slowlyWalk = true;
		yield return new WaitForSeconds(4f);
		FadeOut(litByPlayer: true);
		slowlyWalk = false;
		LightToleranceCo = null;
	}

	private void FadeInNOut()
	{
		if (!isFading)
		{
			if (timeReset)
			{
				timeReset = false;
				t = 0f;
			}
			t += Time.deltaTime * fadeOutSpd;
			bodyMat.color = Color.Lerp(defaultClr, fadedClr, Mathf.Lerp(0f, 1f, t));
		}
		else
		{
			if (timeReset)
			{
				timeReset = false;
				t = 0f;
			}
			t += Time.deltaTime * fadeInSpd;
			bodyMat.color = Color.Lerp(fadedClr, defaultClr, Mathf.Lerp(0f, 1f, t));
		}
	}

	public override void ChaseState()
	{
		if (!(state == "attacking") && !(state == "dead") && !(state == "takeDamage"))
		{
			if (CanSeePlayer() && state != "chasing")
			{
				base.stateMachine.ChangeState(Kubinashi_Chasing.Instance);
			}
			if (state == "chasing" && FadeInAtkCo == null)
			{
				FadeInAtkCo = StartCoroutine(PrepareToAttack());
			}
		}
	}

	private IEnumerator PrepareToAttack()
	{
		yield return new WaitForSeconds(Random.Range(detectFadeInTimer.x, detectFadeInTimer.y));
		col.enabled = true;
		timeReset = true;
		isFading = true;
		yield return new WaitForSeconds(fadeInAtkTimer);
		StartCoroutine(Attack());
	}

	private IEnumerator Attack()
	{
		col.enabled = false;
		base.stateMachine.ChangeState(Kubinashi_Attacking.Instance);
		yield return new WaitForSeconds(3.5f);
		FadeOut(litByPlayer: false);
		FadeInAtkCo = null;
	}

	public void FadeOut(bool litByPlayer)
	{
		VanishCo = StartCoroutine(FadeOutDuration(litByPlayer));
	}

	private IEnumerator FadeOutDuration(bool lit)
	{
		vanishing = true;
		col.enabled = false;
		timeReset = true;
		isFading = false;
		onceLit = false;
		base.stateMachine.ChangeState(Idling.Instance);
		yield return new WaitForSeconds(5f);
		agent.Warp(waypointLists[wpListNum].waypoints[Random.Range(0, waypointLists[wpListNum].waypoints.Count)].position);
		yield return new WaitForSeconds(vanishDur);
		vanishing = false;
		onceLit = false;
		base.stateMachine.ChangeState(Patrolling.Instance);
		VanishCo = null;
		FadeInAtkCo = null;
	}
}
