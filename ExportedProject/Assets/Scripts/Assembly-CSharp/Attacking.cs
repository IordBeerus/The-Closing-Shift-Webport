using StateMechanics;
using UnityEngine;

public class Attacking : State<Enemy_AI>
{
	private static Attacking _instance;

	public static Attacking Instance
	{
		get
		{
			if (_instance == null)
			{
				new Attacking();
			}
			return _instance;
		}
	}

	private Attacking()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		master.state = "attacking";
		master.anim.SetBool("isWalking", value: true);
		master.anim.SetBool("isRunning", value: false);
		master.anim.SetBool("isAttacking", value: true);
		master.agent.speed = master.walkSpd + master.walkSpd * 0.3f;
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isAttacking", value: false);
		master.anim.SetBool("isWalking", value: false);
	}

	public override void UpdateState(Enemy_AI master)
	{
	}

	private void RotateToTarget(Enemy_AI master)
	{
		Vector3 forward = master.player.transform.position - master.transform.position;
		master.transform.rotation = Quaternion.Slerp(master.transform.rotation, Quaternion.LookRotation(forward), 2f * Time.deltaTime);
	}
}
