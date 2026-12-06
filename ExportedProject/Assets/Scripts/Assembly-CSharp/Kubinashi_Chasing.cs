using StateMechanics;
using UnityEngine.AI;

public class Kubinashi_Chasing : State<Enemy_AI>
{
	private static Kubinashi_Chasing _instance;

	private NavMeshPath path = new NavMeshPath();

	public static Kubinashi_Chasing Instance
	{
		get
		{
			if (_instance == null)
			{
				new Kubinashi_Chasing();
			}
			return _instance;
		}
	}

	private Kubinashi_Chasing()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		master.state = "chasing";
		master.anim.SetBool("isRunning", value: true);
		master.agent.speed = master.runSpd;
		master.detectionAS.Play();
		if (master.detectionFX != null)
		{
			master.detectionFX.Play(master.detectionAnim);
		}
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isRunning", value: false);
		master.agent.isStopped = false;
	}

	public override void UpdateState(Enemy_AI master)
	{
		master.agent.CalculatePath(master.player.transform.position, path);
		if (!master.agent.pathPending)
		{
			if (master.idleCo != null)
			{
				master.StopCoroutine(master.idleCo);
				master.idleCo = null;
			}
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
	}
}
