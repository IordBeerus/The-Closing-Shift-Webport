using System.Collections;
using UnityEngine;

public class Setsuna_Rural_AI : Setsuna_AI
{
	[Header("Rural ai properties")]
	public Vector2 teleportInterval = new Vector2(5f, 10f);

	public Transform teleportPt;

	private Coroutine teleportCo;

	public bool teleporting;

	public override void Update()
	{
		base.Update();
		Teleport();
	}

	private void Teleport()
	{
		if (teleporting)
		{
			agent.Warp(teleportPt.position);
		}
	}

	private IEnumerator TeleportInterval()
	{
		Debug.Log("teleporting...");
		yield return new WaitForSeconds(Random.Range(teleportInterval.x, teleportInterval.y));
		teleporting = true;
		anim.Play("Teleported");
		yield return new WaitForSeconds(1f);
		base.transform.rotation = teleportPt.rotation;
		base.stateMachine.ChangeState(Idling.Instance);
		teleporting = false;
		Debug.Log("teleported");
		yield return new WaitForSeconds(1f);
		ForceChaseState();
		teleportCo = null;
	}

	public override void ForceChaseState()
	{
		base.ForceChaseState();
		anxietySystem.PlayerDetected();
	}

	public override void ChaseState()
	{
		if (state == "attacking" || state == "dead" || state == "takeDamage")
		{
			return;
		}
		if (!teleporting && (CanSeePlayer() || goFindPlayer) && state != "chasing")
		{
			base.stateMachine.ChangeState(Chasing.Instance);
			anxietySystem.PlayerDetected();
		}
		if (CanSeePlayer())
		{
			if (goFindPlayer)
			{
				goFindPlayer = false;
				agent.speed = runSpd;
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
