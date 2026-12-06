using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HeadSpider_Behavior : Enemy_AI
{
	[Header("HeadSpider")]
	public FieldOfView lookBehindFov;

	public HeadSpider_Trap trap;

	public Image fillImage;

	public Text escapeText;

	public int maxTraps = 7;

	public Vector2 layTrapIntvl = new Vector2(15f, 60f);

	public float slowWalkSpd = 1.5f;

	[Header("Debug")]
	public int layedTraps;

	public bool onceAffected;

	public bool slowlyWalk;

	public bool stunned;

	private Coroutine rotateCo;

	private Coroutine LightOnCo;

	private Coroutine LightOnAtkCo;

	private Coroutine layTrapCo;

	private FlashlightAttackManager flashlight;

	public override void Start()
	{
		base.Start();
		flashlight = FlashlightAttackManager.Instance;
	}

	public override void Update()
	{
		if (stunned)
		{
			base.stateMachine.Update();
			return;
		}
		base.Update();
		PlaceTraps();
		LookBack();
		FlashlightOnBehavior();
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

	private void FlashlightOnBehavior()
	{
		if (state == "attacking")
		{
			return;
		}
		if (flashlight.affectedObject == base.gameObject && flashlight.curWeapon.name == "Flashlight")
		{
			onceAffected = true;
			base.stateMachine.ChangeState(HeadSpider_LightOn.Instance);
			if (LightOnCo == null)
			{
				LightOnCo = StartCoroutine(LightTolerance());
			}
			if (LightOnAtkCo == null && distToPlayer < attackRange)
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

	private IEnumerator LightOnAttack()
	{
		base.stateMachine.ChangeState(Attacking.Instance);
		yield return new WaitForSeconds(attackDur);
		if (flashlight.affectedObject == base.gameObject)
		{
			base.stateMachine.ChangeState(HeadSpider_LightOn.Instance);
		}
		else
		{
			base.stateMachine.ChangeState(Chasing.Instance);
		}
		LightOnAtkCo = null;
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

	private void PlaceTraps()
	{
		if (layedTraps != maxTraps && state == "patrolling")
		{
			_ = layTrapCo;
		}
	}

	private IEnumerator layTrapInterval()
	{
		yield return new WaitForSeconds(Random.Range(layTrapIntvl.x, layTrapIntvl.y));
		SpawnTrap();
		layedTraps++;
		layTrapCo = null;
	}

	public void SpawnTrap()
	{
		HeadSpider_Trap headSpider_Trap = Object.Instantiate(trap);
		headSpider_Trap.transform.position = base.transform.position;
		headSpider_Trap.master = this;
	}

	public void TrapRemoved()
	{
		layedTraps--;
	}
}
