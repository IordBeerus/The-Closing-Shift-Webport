using StateMechanics;
using UnityEngine;

public class Grandma_GoToClockRoom : State<Enemy_AI>
{
	private static Grandma_GoToClockRoom _instance;

	private Grandma_AI grandma;

	public static Grandma_GoToClockRoom Instance
	{
		get
		{
			if (_instance == null)
			{
				new Grandma_GoToClockRoom();
			}
			return _instance;
		}
	}

	private Grandma_GoToClockRoom()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		if (grandma == null)
		{
			grandma = master.GetComponent<Grandma_AI>();
		}
		master.state = "check the clock";
		master.anim.SetBool("isRunning", value: true);
		master.agent.speed = master.runSpd;
	}

	public override void ExitState(Enemy_AI master)
	{
	}

	public override void UpdateState(Enemy_AI master)
	{
		if (!(grandma != null))
		{
			return;
		}
		if (grandma.currentClockWP != null)
		{
			if (Vector3.Distance(grandma.transform.position, grandma.currentClockWP.position) < 0.8f)
			{
				grandma.currentClock.ResetPuzzle();
				grandma.currentClockWP = null;
				grandma.anim.Play("Interact");
				grandma.clockResetCo = grandma.StartCoroutine(grandma.ResettingClock());
				grandma.agent.ResetPath();
			}
			else
			{
				grandma.agent.SetDestination(grandma.currentClockWP.position);
			}
		}
		else if (grandma.clockResetCo == null && grandma.currentTaskWP != null)
		{
			if (Vector3.Distance(grandma.transform.position, grandma.currentTaskWP.position) < 0.8f)
			{
				grandma.agent.Warp(grandma.currentTaskWP.position);
				grandma.transform.rotation = grandma.currentTaskWP.rotation;
				grandma.currentTaskWP = null;
				grandma.anim.Play(grandma.currentTask);
				grandma.currentTask = null;
				grandma.currentClock = null;
				grandma.agent.ResetPath();
				grandma.anim.SetBool("isRunning", value: false);
				grandma.anim.SetBool("isWalking", value: false);
			}
			else
			{
				grandma.agent.SetDestination(grandma.currentTaskWP.position);
			}
		}
	}
}
