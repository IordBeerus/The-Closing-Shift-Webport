using System;
using System.Collections;
using UnityEngine;

public class Setsuna_City_AI : Setsuna_AI
{
	[Header("City Setsuna Properties")]
	public Vector2 periodAttackTimer = new Vector2(120f, 180f);

	private Coroutine periodicAttack;

	public bool runningAway;

	public bool periodicChase;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		base.Start();
	}

	public override void Update()
	{
		if (runningAway)
		{
			if (state == "RunningAway")
			{
				DisplayCurrentState();
				base.stateMachine.Update();
			}
			else
			{
				base.stateMachine.ChangeState(Setsuna_HaraeUsed.Instance);
			}
		}
		else
		{
			base.Update();
			if (periodicAttack == null && !goFindPlayer)
			{
				periodicAttack = StartCoroutine(PeriodicallyAttack());
			}
		}
	}

	private IEnumerator PeriodicallyAttack()
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		yield return new WaitForSeconds(UnityEngine.Random.Range(periodAttackTimer.x, periodAttackTimer.y));
		Debug.Log("periodic chase");
		periodicChase = true;
		goFindPlayer = true;
		periodicAttack = null;
	}

	public void HaraeUsed()
	{
		if (!runningAway)
		{
			Debug.Log("harae used");
			runningAway = true;
			base.stateMachine.ChangeState(Setsuna_HaraeUsed.Instance);
		}
	}

	public override void ChaseState()
	{
		if (state == "attacking" || state == "dead" || state == "takeDamage")
		{
			return;
		}
		if ((CanSeePlayer() || goFindPlayer) && state != "chasing")
		{
			base.stateMachine.ChangeState(Chasing.Instance);
			if (!periodicChase)
			{
				anxietySystem.PlayerDetected();
			}
		}
		if (CanSeePlayer())
		{
			if (goFindPlayer)
			{
				goFindPlayer = false;
				agent.speed = runSpd;
				if (periodicChase)
				{
					anxietySystem.PlayerDetected();
					periodicChase = false;
				}
			}
		}
		else if (goFindPlayer)
		{
			agent.speed = fastSpdWhenPanic;
		}
		if (!(state == "chasing"))
		{
			return;
		}
		if (DistanceToPlayer() > loseDist && !goFindPlayer)
		{
			if (chaseCo == null)
			{
				chaseCo = StartCoroutine(LoseTimer());
			}
		}
		else if (chaseCo != null)
		{
			StopCoroutine(chaseCo);
			chaseCo = null;
		}
	}
}
