using StateMechanics;

public class Kubinashi_LightOn : State<Enemy_AI>
{
	private static Kubinashi_LightOn _instance;

	private Kubinashi_Behavior_Boss kubinashi;

	private Kubinashi_Behavior kubinashiStalker;

	private bool isStunned;

	public static Kubinashi_LightOn Instance
	{
		get
		{
			if (_instance == null)
			{
				new Kubinashi_LightOn();
			}
			return _instance;
		}
	}

	private Kubinashi_LightOn()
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
		kubinashi = master.GetComponent<Kubinashi_Behavior_Boss>();
		kubinashiStalker = master.GetComponent<Kubinashi_Behavior>();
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
		KubinashiBoss();
		KubinashiStalker();
	}

	private void KubinashiStalker()
	{
		if (kubinashiStalker == null)
		{
			return;
		}
		if (kubinashiStalker.vanishing)
		{
			kubinashiStalker.agent.ResetPath();
			if (!isStunned)
			{
				isStunned = true;
				kubinashiStalker.anim.Play("Burning");
			}
		}
		else if (!kubinashiStalker.vanishing)
		{
			isStunned = false;
		}
	}

	private void KubinashiBoss()
	{
		if (kubinashi == null)
		{
			return;
		}
		if (kubinashi.vanishing)
		{
			kubinashi.agent.ResetPath();
			if (!isStunned)
			{
				isStunned = true;
				kubinashi.anim.Play("Burning");
			}
		}
		else if (!kubinashi.vanishing)
		{
			isStunned = false;
		}
	}
}
