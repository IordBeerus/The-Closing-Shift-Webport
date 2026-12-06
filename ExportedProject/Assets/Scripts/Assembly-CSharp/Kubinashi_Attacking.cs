using StateMechanics;
using UnityEngine;
using UnityEngine.AI;

public class Kubinashi_Attacking : State<Enemy_AI>
{
	private static Kubinashi_Attacking _instance;

	private NavMeshPath path = new NavMeshPath();

	public static Kubinashi_Attacking Instance
	{
		get
		{
			if (_instance == null)
			{
				new Kubinashi_Attacking();
			}
			return _instance;
		}
	}

	private Kubinashi_Attacking()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		master.state = "attacking";
		master.anim.SetBool("isRunning", value: true);
		master.anim.SetBool("isAttacking", value: true);
		master.anim.SetFloat("RunningSteps", 0.5f);
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isAttacking", value: false);
		master.anim.SetBool("isRunning", value: false);
		master.agent.updateRotation = true;
		master.anim.SetFloat("RunningSteps", 1f);
	}

	public override void UpdateState(Enemy_AI master)
	{
		if (master.DistanceToPlayer() > master.attackRange)
		{
			master.anim.SetBool("isRunning", value: true);
			master.agent.SetDestination(master.player.transform.position);
			master.agent.isStopped = false;
		}
		else
		{
			master.anim.SetBool("isRunning", value: false);
			master.agent.ResetPath();
			master.agent.isStopped = true;
		}
	}

	private void RotateToTarget(Enemy_AI master)
	{
		Vector3 forward = master.player.transform.position - master.transform.position;
		master.transform.rotation = Quaternion.Slerp(master.transform.rotation, Quaternion.LookRotation(forward), 2f * Time.deltaTime);
	}
}
