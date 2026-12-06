using UnityEngine;

public class Setsuna_AI : Enemy_AI
{
	[Header("Setsuna Properties")]
	public bool goFindPlayer;

	public AudioSource setsunaChaseAS;

	public float chaseFootstepIncre = 40f;

	public float fastSpdWhenPanic = 6f;

	protected float oriFootstepRange;

	protected float oriFootstepVolume;

	protected float oriSpd;

	protected float oriRunSpd;

	[HideInInspector]
	public AnxietySystem anxietySystem;

	public static Setsuna_AI setsunaInstance;

	public override void Awake()
	{
		setsunaInstance = this;
		base.Awake();
	}

	public override void Start()
	{
		base.Start();
		anxietySystem = AnxietySystem.Instance;
		oriSpd = agent.speed;
		oriRunSpd = runSpd;
		oriFootstepRange = footstepAS.maxDistance;
		oriFootstepVolume = footstepAS.volume;
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Audio()
	{
		if ((state == "chasing" || state == "attacking") && CanSeePlayer())
		{
			if (!setsunaChaseAS.isPlaying)
			{
				setsunaChaseAS.Play();
			}
			chaseAS.volume = 1f;
		}
		else
		{
			chaseAS.volume = 0f;
		}
		if (anim.GetBool("isRunning") && !anim.GetBool("isWalking") && footstepCo == null)
		{
			footstepCo = StartCoroutine(FootStepInterval(runInterval));
			FootstepPropChange(1f, chaseFootstepIncre);
		}
		else if (!anim.GetBool("isRunning") && anim.GetBool("isWalking") && footstepCo == null)
		{
			footstepCo = StartCoroutine(FootStepInterval(walkInterval));
			FootstepPropChange(oriFootstepVolume, oriFootstepRange);
		}
	}

	public void CouldntFindPlayer()
	{
		base.stateMachine.ChangeState(Patrolling.Instance);
		goFindPlayer = false;
		agent.speed = runSpd;
	}

	public override void ChaseState()
	{
		if (state == "attacking" || state == "dead" || state == "takeDamage")
		{
			return;
		}
		if ((CanSeePlayer() || goFindPlayer) && state != "chasing")
		{
			base.stateMachine.ChangeState(Chasing.Instance);
			anxietySystem.PlayerDetected();
		}
		if (CanSeePlayer())
		{
			if (goFindPlayer)
			{
				goFindPlayer = false;
				agent.speed = runSpd;
			}
		}
		else if (goFindPlayer)
		{
			agent.speed = runSpd;
		}
		if (goFindPlayer)
		{
			runSpd = fastSpdWhenPanic;
		}
		else
		{
			runSpd = oriRunSpd;
		}
		if (!(state == "chasing"))
		{
			return;
		}
		if (DistanceToPlayer() > loseDist && !goFindPlayer)
		{
			if (chaseCo == null)
			{
				chaseCo = StartCoroutine(LoseTimer());
			}
		}
		else if (chaseCo != null)
		{
			StopCoroutine(chaseCo);
			chaseCo = null;
		}
	}

	public virtual void ForceChaseState()
	{
		base.stateMachine.ChangeState(Chasing.Instance);
		anxietySystem.PlayerDetected();
		goFindPlayer = true;
	}

	public void ForceRunAway()
	{
		base.stateMachine.ChangeState(Setsuna_HaraeUsed.Instance);
	}

	public override void PlayerLost()
	{
		base.PlayerLost();
		anxietySystem.StopPanic();
		if (setsunaChaseAS.isPlaying)
		{
			setsunaChaseAS.Stop();
		}
	}
}
