using StateMechanics;
using UnityEngine;

public class LightOn : State<Enemy_AI>
{
	private static LightOn _instance;

	private Dodomeki_Behavior dodomeki;

	private Hanako_Behavior hanako;

	private bool isStunned;

	public static LightOn Instance
	{
		get
		{
			if (_instance == null)
			{
				new LightOn();
			}
			return _instance;
		}
	}

	private LightOn()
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
		master.agent.ResetPath();
		if (hanako == null)
		{
			hanako = master.GetComponent<Hanako_Behavior>();
		}
		DodomekiEnterState(master);
	}

	private void DodomekiEnterState(Enemy_AI master)
	{
		if (dodomeki == null)
		{
			dodomeki = master.GetComponent<Dodomeki_Behavior>();
		}
		if (dodomeki != null && dodomeki.slowlyWalk)
		{
			master.agent.SetDestination(master.player.transform.position);
			master.anim.SetBool("isRunning", value: true);
			master.anim.SetFloat("RunningSteps", 0.5f);
			master.agent.speed = dodomeki.slowWalkSpd;
		}
	}

	public override void ExitState(Enemy_AI master)
	{
		master.anim.SetBool("isLightOn", value: false);
		master.anim.SetBool("isWalking", value: false);
		master.agent.updateRotation = true;
		master.anim.SetFloat("RunningSteps", 1f);
	}

	public override void UpdateState(Enemy_AI master)
	{
		DodomekiUpdateState(master);
		HanakoUpdateState(master);
	}

	private void HanakoUpdateState(Enemy_AI master)
	{
		if (!(hanako != null))
		{
			return;
		}
		if (hanako.dodge)
		{
			hanako.agent.speed = 7f;
			hanako.agent.acceleration = hanako.dodgeSpd;
			hanako.agent.SetDestination(hanako.dodgePos);
			hanako.agent.updateRotation = false;
			if (hanako.kagamiOn)
			{
				hanako.agent.acceleration = 60f;
			}
			Vector3 forward = master.player.transform.position - master.transform.position;
			master.transform.rotation = Quaternion.Slerp(master.transform.rotation, Quaternion.LookRotation(forward), 5f * Time.deltaTime);
			master.anim.Play("StandingDodge");
			if (Mathf.Abs(hanako.transform.position.x - hanako.dodgePos.x) < 0.3f && Mathf.Abs(hanako.transform.position.z - hanako.dodgePos.z) < 0.3f)
			{
				hanako.agent.ResetPath();
			}
		}
		else
		{
			hanako.agent.updateRotation = true;
			hanako.agent.acceleration = 8f;
		}
		if (hanako.runaway)
		{
			hanako.agent.ResetPath();
		}
	}

	private void DodomekiUpdateState(Enemy_AI master)
	{
		if (!(dodomeki != null))
		{
			return;
		}
		if (dodomeki.stunned)
		{
			master.agent.ResetPath();
			if (!isStunned)
			{
				isStunned = true;
				master.anim.Play("Burning");
			}
		}
		else if (!dodomeki.stunned)
		{
			isStunned = false;
		}
	}
}
