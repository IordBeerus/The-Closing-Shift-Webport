using StateMechanics;
using UnityEngine;

public class Hanako_LightOn : State<Enemy_AI>
{
	private static Hanako_LightOn _instance;

	private Hanako_Behavior hanako;

	private Hanako_BossMode hanakoBoss;

	private bool isStunned;

	public static Hanako_LightOn Instance
	{
		get
		{
			if (_instance == null)
			{
				new Hanako_LightOn();
			}
			return _instance;
		}
	}

	private Hanako_LightOn()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		master.state = "LightOn";
		master.anim.SetBool("isLightOn", value: true);
		master.anim.SetBool("isRunning", value: true);
		master.anim.SetFloat("RunningSteps", 0.7f);
		master.agent.speed = 1.5f;
		hanakoBoss = master.GetComponent<Hanako_BossMode>();
		hanako = master.GetComponent<Hanako_Behavior>();
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isLightOn", value: false);
		master.anim.SetBool("isRunning", value: false);
		master.agent.updateRotation = true;
		master.anim.SetFloat("RunningSteps", 1f);
		master.agent.acceleration = 8f;
		hanako.agent.speed = 7f;
	}

	public override void UpdateState(Enemy_AI master)
	{
		if (hanako.dodge)
		{
			hanako.agent.speed = 7f;
			hanako.agent.acceleration = hanako.dodgeSpd;
			hanako.agent.SetDestination(hanako.dodgePos);
			hanako.agent.updateRotation = false;
			if (hanako.kagamiOn)
			{
				master.agent.acceleration = 60f;
			}
			Vector3 forward = master.player.transform.position - master.transform.position;
			hanako.transform.rotation = Quaternion.Slerp(master.transform.rotation, Quaternion.LookRotation(forward), 5f * Time.deltaTime);
			hanako.anim.Play("StandingDodge");
			if (Mathf.Abs(hanako.transform.position.x - hanako.dodgePos.x) < 0.3f && Mathf.Abs(hanako.transform.position.z - hanako.dodgePos.z) < 0.3f)
			{
				master.agent.ResetPath();
			}
		}
		else
		{
			hanako.agent.updateRotation = true;
			master.agent.acceleration = 60f;
			master.agent.speed = 1.5f;
			hanako.agent.SetDestination(hanako.player.transform.position);
		}
		if (hanako.runaway)
		{
			hanako.agent.ResetPath();
			master.anim.SetBool("isLightOn", value: false);
			master.anim.SetBool("isRunning", value: false);
		}
	}
}
