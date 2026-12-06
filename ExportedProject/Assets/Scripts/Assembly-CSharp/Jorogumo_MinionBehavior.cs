using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Jorogumo_MinionBehavior : MonoBehaviour
{
	private string state = "walking";

	public List<Transform> waypoints;

	public float walkSpd = 1f;

	public float runSpd = 2f;

	public float stunDur = 20f;

	public FieldOfView fov;

	public AudioSource footstepAS;

	public AudioSource attackAS;

	private NavMeshAgent agent;

	private Animator anim;

	private PlayerController player;

	private FlashlightAttackManager flashlight;

	private Coroutine loseCo;

	private Coroutine attackCo;

	private Coroutine lightOnCo;

	private Coroutine stunCo;

	private float playerDist;

	private float wpDist;

	private bool stunned;

	private int curWp;

	private bool lightOn;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		anim = GetComponent<Animator>();
		player = Singleton<PlayerController>.Instance;
	}

	private void Update()
	{
		State();
		Animation();
		Agent();
		Audio();
	}

	private void Audio()
	{
		if (state == "walking" || state == "chasing")
		{
			if (!footstepAS.isPlaying)
			{
				footstepAS.Play();
			}
		}
		else
		{
			footstepAS.Stop();
		}
		if (state == "attacking")
		{
			if (!attackAS.isPlaying)
			{
				attackAS.Play();
			}
		}
		else
		{
			attackAS.Stop();
		}
	}

	private void FlashlightAffected()
	{
		if (stunned)
		{
			return;
		}
		if (flashlight == null)
		{
			flashlight = FlashlightAttackManager.Instance;
		}
		else if (flashlight.affectedObject == base.gameObject)
		{
			if (lightOnCo == null)
			{
				lightOnCo = StartCoroutine(LightOn());
			}
		}
		else if (lightOnCo != null)
		{
			lightOn = false;
			StopCoroutine(lightOnCo);
			lightOnCo = null;
		}
	}

	private IEnumerator LightOn()
	{
		lightOn = true;
		state = "lighton";
		yield return new WaitForSeconds(2f);
		lightOn = false;
		stunned = true;
		lightOnCo = null;
	}

	private void Agent()
	{
		playerDist = Vector3.Distance(base.transform.position, player.transform.position);
		wpDist = Vector3.Distance(base.transform.position, waypoints[curWp].position);
		if (state == "lighton" || state == "stunned")
		{
			agent.ResetPath();
			return;
		}
		if (state == "walking")
		{
			agent.speed = walkSpd;
			agent.SetDestination(waypoints[curWp].position);
			if (wpDist < 1f)
			{
				curWp = Random.Range(0, waypoints.Count);
			}
		}
		if (state == "chasing")
		{
			agent.speed = runSpd;
			agent.SetDestination(player.transform.position);
		}
		_ = state == "attacking";
	}

	private void Animation()
	{
		if (state == "walking")
		{
			anim.Play("Walk");
		}
		if (state == "chasing")
		{
			anim.Play("Chase");
		}
		if (state == "attacking")
		{
			anim.Play("Attack");
		}
		if (state == "lighton")
		{
			anim.Play("Hit");
		}
		if (state == "stunned")
		{
			anim.Play("Stunned");
		}
	}

	private IEnumerator StunDur()
	{
		state = "stunned";
		yield return new WaitForSeconds(stunDur);
		state = "walking";
		stunCo = null;
		stunned = false;
	}

	private void State()
	{
		FlashlightAffected();
		if (lightOn)
		{
			return;
		}
		if (stunned)
		{
			if (stunCo == null)
			{
				stunCo = StartCoroutine(StunDur());
			}
		}
		else if (fov.canSeePlayer)
		{
			if (playerDist < 1.5f)
			{
				agent.ResetPath();
				if (attackCo == null)
				{
					attackCo = StartCoroutine(Attacking());
				}
			}
			else
			{
				state = "chasing";
			}
		}
		else if (state == "chasing")
		{
			if (loseCo == null)
			{
				loseCo = StartCoroutine(LoseTimer());
			}
		}
		else
		{
			state = "walking";
		}
	}

	private IEnumerator LoseTimer()
	{
		yield return new WaitForSeconds(6f);
		loseCo = null;
		state = "walking";
	}

	private IEnumerator Attacking()
	{
		state = "attacking";
		yield return new WaitForSeconds(1.5f);
		state = "chasing";
		attackCo = null;
	}
}
