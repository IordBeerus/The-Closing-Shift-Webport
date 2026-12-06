using StateMechanics;

public class HeadSpider_LightOn : State<Enemy_AI>
{
	private static HeadSpider_LightOn _instance;

	private HeadSpider_Behavior headSpider;

	private bool isStunned;

	public static HeadSpider_LightOn Instance
	{
		get
		{
			if (_instance == null)
			{
				new HeadSpider_LightOn();
			}
			return _instance;
		}
	}

	private HeadSpider_LightOn()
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
		headSpider = master.GetComponent<HeadSpider_Behavior>();
		if (headSpider.slowlyWalk)
		{
			master.agent.SetDestination(master.player.transform.position);
			master.anim.SetBool("isRunning", value: true);
			master.anim.SetFloat("RunningSteps", 0.5f);
			master.agent.speed = headSpider.slowWalkSpd;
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
		if (headSpider.stunned)
		{
			master.agent.ResetPath();
			if (!isStunned)
			{
				isStunned = true;
				master.anim.Play("Burning");
			}
		}
		else if (!headSpider.stunned)
		{
			isStunned = false;
		}
	}
}
