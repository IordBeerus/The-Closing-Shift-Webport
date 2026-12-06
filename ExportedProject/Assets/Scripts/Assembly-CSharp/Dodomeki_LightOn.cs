using StateMechanics;

public class Dodomeki_LightOn : State<Enemy_AI>
{
	private static Dodomeki_LightOn _instance;

	private Dodomeki_Behavior dodomeki;

	private bool isStunned;

	public static Dodomeki_LightOn Instance
	{
		get
		{
			if (_instance == null)
			{
				new Dodomeki_LightOn();
			}
			return _instance;
		}
	}

	private Dodomeki_LightOn()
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
		dodomeki = master.GetComponent<Dodomeki_Behavior>();
		if (dodomeki.slowlyWalk)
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
