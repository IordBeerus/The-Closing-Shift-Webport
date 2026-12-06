using StateMechanics;

public class Dead : State<Enemy_AI>
{
	private static Dead _instance;

	public static Dead Instance
	{
		get
		{
			if (_instance == null)
			{
				new Dead();
			}
			return _instance;
		}
	}

	private Dead()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
		master.state = "dead";
		master.anim.Play("Dead");
		master.agent.ResetPath();
	}

	public override void ExitState(Enemy_AI master)
	{
	}

	public override void UpdateState(Enemy_AI master)
	{
	}
}
