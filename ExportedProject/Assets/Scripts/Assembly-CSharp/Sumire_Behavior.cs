using System.Collections;
using UnityEngine;

public class Sumire_Behavior : Enemy_AI
{
	[Header("Sumire")]
	public float chargeDur = 3f;

	[Header("Debug")]
	public bool charging;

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
		base.Update();
	}

	public override void AttackState()
	{
		if ((!(state != "chasing") || !(state != "takeDamage")) && DistanceToPlayer() < attackRange && (state != "attacking" || state != "charging") && attackCo == null)
		{
			attackCo = StartCoroutine(AttackDuration());
		}
	}

	public override IEnumerator AttackDuration()
	{
		charging = true;
		base.stateMachine.ChangeState(Attacking.Instance);
		yield return new WaitForSeconds(chargeDur);
		charging = false;
		yield return new WaitForSeconds(attackDur);
		if (state != "chasing" && state != "takeDamage")
		{
			base.stateMachine.ChangeState(Chasing.Instance);
		}
		attackCo = null;
	}
}
