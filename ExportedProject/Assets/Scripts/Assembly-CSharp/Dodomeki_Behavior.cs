using System.Collections;
using UnityEngine;

public class Dodomeki_Behavior : Enemy_AI
{
	[Header("Dodomeki")]
	public FieldOfView lookBehindFov;

	public float slowWalkSpd = 0.5f;

	public float onLightAtkRange = 1.25f;

	[Header("Debug")]
	private bool flashlightOn;

	public bool slowlyWalk;

	public bool stunned;

	public bool dead;

	private bool onceAffected;

	private Coroutine LightOnAtkCo;

	private Coroutine LightOnCo;

	private Coroutine rotateCo;

	private FlashlightAttackManager flashlight;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		base.Start();
		flashlight = FlashlightAttackManager.Instance;
	}

	public override void Update()
	{
		if (!dead)
		{
			if (stunned)
			{
				base.stateMachine.Update();
				Audio();
			}
			else
			{
				base.Update();
				LookBack();
				FlashlightOnBehavior();
			}
		}
	}

	private void LookBack()
	{
		if (DistanceToPlayer() < lookBehindFov.viewRadius)
		{
			lookBehindFov.enabled = true;
			if (CanSeePlayerBehind())
			{
				if (idleCo != null)
				{
					StopCoroutine(idleCo);
					idleCo = null;
				}
				if (rotateCo == null)
				{
					rotateCo = StartCoroutine(LookBehind());
				}
			}
		}
		else
		{
			lookBehindFov.enabled = false;
		}
	}

	private IEnumerator LookBehind()
	{
		base.stateMachine.ChangeState(Idling.Instance);
		rotateToTarget = true;
		yield return new WaitForSeconds(3f);
		rotateToTarget = false;
		if (!CanSeePlayer())
		{
			base.stateMachine.ChangeState(Patrolling.Instance);
		}
		rotateCo = null;
	}

	private bool CanSeePlayerBehind()
	{
		if (state != "chasing" && state != "attacking" && lookBehindFov.canSeePlayer)
		{
			return true;
		}
		return false;
	}

	private IEnumerator LightOnAttack()
	{
		base.stateMachine.ChangeState(Attacking.Instance);
		yield return new WaitForSeconds(attackDur);
		if (flashlight.affectedObject == base.gameObject)
		{
			base.stateMachine.ChangeState(Dodomeki_LightOn.Instance);
		}
		else
		{
			base.stateMachine.ChangeState(Chasing.Instance);
		}
		LightOnAtkCo = null;
	}

	private void FlashlightOnBehavior()
	{
		if (state == "attacking")
		{
			return;
		}
		if (flashlight.affectedObject == base.gameObject && flashlight.curWeapon.name == "Flashlight")
		{
			onceAffected = true;
			base.stateMachine.ChangeState(Dodomeki_LightOn.Instance);
			if (LightOnCo == null)
			{
				LightOnCo = StartCoroutine(LightTolerance());
			}
			if (LightOnAtkCo == null && distToPlayer < onLightAtkRange)
			{
				LightOnAtkCo = StartCoroutine(LightOnAttack());
			}
			return;
		}
		if (LightOnCo != null)
		{
			StopCoroutine(LightOnCo);
			LightOnCo = null;
		}
		if (!onceAffected)
		{
			return;
		}
		onceAffected = false;
		if (CanSeePlayer())
		{
			if (state != "chasing")
			{
				base.stateMachine.ChangeState(Chasing.Instance);
			}
		}
		else
		{
			IdleDelay(2f);
		}
	}

	private IEnumerator LightTolerance()
	{
		slowlyWalk = true;
		yield return new WaitForSeconds(3f);
		stunned = true;
		slowlyWalk = false;
		yield return new WaitForSeconds(5f);
		stunned = false;
	}
}
