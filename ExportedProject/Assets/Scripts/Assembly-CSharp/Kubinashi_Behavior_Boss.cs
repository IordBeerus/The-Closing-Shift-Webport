using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Kubinashi_Behavior_Boss : Enemy_AI
{
	[Header("Kubinashi boss Properties")]
	public UnityEvent OnDefeat;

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

	[Header("On Death")]
	public Material placedHeadMat;

	public Material placedHeadHairMat;

	[HideInInspector]
	public bool forceFadeOut;

	[HideInInspector]
	public bool dead;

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

	private Kubinashi_Mannequin_Manager mannequinManager;

	private FlashlightAttackManager flashlight;

	private Collider col;

	private Coroutine FadeInAtkCo;

	private Coroutine LightToleranceCo;

	public Coroutine VanishCo;

	public override void Start()
	{
		base.Start();
		flashlight = FlashlightAttackManager.Instance;
		mannequinManager = Kubinashi_Mannequin_Manager.Instance;
		col = GetComponent<Collider>();
		col.enabled = false;
		bodyMat.color = Color.clear;
	}

	public override void Update()
	{
		if (dead)
		{
			Dead();
			return;
		}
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
			if (FadeInAtkCo == null)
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
		yield return new WaitForSeconds(vanishDur);
		agent.Warp(waypointLists[wpListNum].waypoints[Random.Range(0, waypointLists[wpListNum].waypoints.Count)].position);
		vanishing = false;
		base.stateMachine.ChangeState(Patrolling.Instance);
		VanishCo = null;
		FadeInAtkCo = null;
		mannequinManager.OnVanish(lit);
	}

	public void Defeated()
	{
		dead = true;
		anim.Play("Dead");
		OnDefeat.Invoke();
	}

	private void Dead()
	{
		if (forceFadeOut)
		{
			x += Time.deltaTime * 0.2f;
			bodyMat.color = Color.Lerp(Color.white, fadedClr, Mathf.Lerp(0f, 1f, x));
			placedHeadMat.color = Color.Lerp(Color.white, fadedClr, Mathf.Lerp(0f, 1f, x));
			placedHeadHairMat.color = Color.Lerp(Color.white, fadedClr, Mathf.Lerp(0f, 1f, x));
		}
	}

	public void ChangeMode()
	{
		fadeInAtkTimer /= 2f;
		fadeInSpd *= 1.5f;
	}

	public void ForceFadeOut()
	{
		forceFadeOut = true;
	}
}
