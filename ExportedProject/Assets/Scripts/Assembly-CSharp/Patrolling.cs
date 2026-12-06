using System;
using StateMechanics;
using UnityEngine;

public class Patrolling : State<Enemy_AI>
{
	private static Patrolling _instance;

	public static Patrolling Instance
	{
		get
		{
			if (_instance == null)
			{
				new Patrolling();
			}
			return _instance;
		}
	}

	private Patrolling()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		master.state = "patrolling";
		master.anim.SetBool("isWalking", value: true);
		master.agent.speed = master.walkSpd;
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		master.currentWP = UnityEngine.Random.Range(0, master.waypointLists[master.wpListNum].waypoints.Count);
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isWalking", value: false);
	}

	public override void UpdateState(Enemy_AI master)
	{
		if (Vector3.Distance(master.waypointLists[master.wpListNum].waypoints[master.currentWP].position, master.transform.position) < master.WPDist)
		{
			UnityEngine.Random.InitState(DateTime.Now.Millisecond);
			int currentWP = UnityEngine.Random.Range(0, master.waypointLists[master.wpListNum].waypoints.Count);
			master.currentWP = currentWP;
			master.IdleDelay(master.idleTime);
		}
		master.agent.SetDestination(master.waypointLists[master.wpListNum].waypoints[master.currentWP].position);
	}
}
