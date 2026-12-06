using StateMechanics;
using UnityEngine.AI;

public class Chasing : State<Enemy_AI>
{
	private static Chasing _instance;

	private bool playedDetectAS;

	private AnxietySystem anxiety;

	private NavMeshPath path = new NavMeshPath();

	public static Chasing Instance
	{
		get
		{
			if (_instance == null)
			{
				new Chasing();
			}
			return _instance;
		}
	}

	private Chasing()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		if (master.state != "attacking")
		{
			PlayDetection(master);
		}
		master.state = "chasing";
		master.anim.SetBool("isRunning", value: true);
		master.agent.speed = master.runSpd;
		if (master.detectionFX != null)
		{
			master.detectionFX.Play(master.detectionAnim);
		}
	}

	private void PlayDetection(Enemy_AI master)
	{
		if (master.fov.canSeePlayer && !playedDetectAS)
		{
			master.PlayDetectionSound();
			playedDetectAS = true;
		}
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isRunning", value: false);
		master.agent.isStopped = false;
		playedDetectAS = false;
	}

	public override void UpdateState(Enemy_AI master)
	{
		master.agent.CalculatePath(master.player.transform.position, path);
		PlayDetection(master);
		if (master.idleCo != null)
		{
			master.StopCoroutine(master.idleCo);
			master.idleCo = null;
		}
		if (master.DistanceToPlayer() > master.attackRange - master.attackRange / 5f)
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
