using System;
using StateMechanics;
using UnityEngine;

public class Setsuna_HaraeUsed : State<Enemy_AI>
{
	private static Setsuna_HaraeUsed _instance;

	private int randoWp;

	private Vector3 gotPos;

	private Setsuna_City_AI setsunaCity;

	public static Setsuna_HaraeUsed Instance
	{
		get
		{
			if (_instance == null)
			{
				new Setsuna_HaraeUsed();
			}
			return _instance;
		}
	}

	private Setsuna_HaraeUsed()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		master.state = "RunningAway";
		master.anim.SetBool("isWalking", value: false);
		master.anim.SetBool("isRunning", value: true);
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		randoWp = UnityEngine.Random.Range(0, master.waypointLists[0].waypoints.Count);
		gotPos = master.waypointLists[0].waypoints[randoWp].position;
		setsunaCity = master.GetComponent<Setsuna_City_AI>();
		setsunaCity.runningAway = true;
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isWalking", value: false);
		master.anim.SetBool("isRunning", value: false);
	}

	public override void UpdateState(Enemy_AI master)
	{
		master.agent.SetDestination(gotPos);
		master.agent.speed = setsunaCity.fastSpdWhenPanic;
		if (Vector3.Distance(gotPos, master.transform.position) < master.WPDist)
		{
			UnityEngine.Random.InitState(DateTime.Now.Millisecond);
			int currentWP = UnityEngine.Random.Range(0, master.waypointLists[master.wpListNum].waypoints.Count);
			master.currentWP = currentWP;
			master.IdleDelay(master.idleTime);
			setsunaCity.runningAway = false;
			setsunaCity.PlayerLost();
			Debug.Log("setsuna runaway completed");
		}
	}
}
