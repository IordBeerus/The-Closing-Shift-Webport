using StateMechanics;

public class TakeDamage : State<Enemy_AI>
{
	private static TakeDamage _instance;

	public static TakeDamage Instance
	{
		get
		{
			if (_instance == null)
			{
				new TakeDamage();
			}
			return _instance;
		}
	}

	private TakeDamage()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	public override void EnterState(Enemy_AI master)
	{
	}

	public override void ExitState(Enemy_AI master)
	{
	}

	public override void UpdateState(Enemy_AI master)
	{
	}
}
