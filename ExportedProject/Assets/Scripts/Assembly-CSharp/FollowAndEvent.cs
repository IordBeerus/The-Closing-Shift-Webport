using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class FollowAndEvent : MonoBehaviour
{
	public Transform FollowPos;

	public bool moveOnPush;

	public bool moving;

	public bool run;

	public bool stopOnReach;

	public float followDist = 2.4f;

	public int curEventNum;

	public List<UnityEvent> OnReach;

	[Space]
	public AudioSource footstepAS;

	public float currentInterval;

	public float walkInterval = 0.8f;

	public float runInterval = 0.6f;

	public List<AudioClip> footsteps;

	private PlayerController player;

	private float reachDist;

	private bool reached;

	private bool moveAway;

	private bool isMoving;

	private NavMeshAgent agent;

	private Animator anim;

	private Coroutine playerPushCo;

	private Coroutine fsCo;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		anim = GetComponent<Animator>();
		player = Singleton<PlayerController>.Instance;
	}

	public void TeleportTo(Transform pos)
	{
		if (agent.pathStatus != NavMeshPathStatus.PathInvalid)
		{
			agent.ResetPath();
		}
		agent.velocity = Vector3.zero;
		base.transform.position = pos.position;
		base.transform.rotation = pos.rotation;
	}

	private void Update()
	{
		if (stopOnReach && reached)
		{
			return;
		}
		reachDist = Vector3.Distance(base.transform.position, FollowPos.position);
		if (!moving)
		{
			isMoving = false;
			return;
		}
		Audio();
		if (moveAway)
		{
			Vector3 vector = base.transform.position - player.transform.position;
			Vector3 destination = base.transform.position + vector;
			agent.SetDestination(destination);
			if (!run)
			{
				anim.SetBool("isWalking", value: true);
			}
			else
			{
				anim.SetBool("isRunning", value: true);
			}
		}
		else if (reachDist < 1f && moveOnPush)
		{
			if (playerPushCo == null)
			{
				playerPushCo = StartCoroutine(IsPlayerPushing());
			}
		}
		else if (reachDist < followDist)
		{
			if (!run)
			{
				anim.SetBool("isWalking", value: false);
			}
			else
			{
				anim.SetBool("isRunning", value: false);
			}
			agent.ResetPath();
			isMoving = false;
			if (!reached)
			{
				reached = true;
				if (OnReach.Count > 0)
				{
					OnReach[curEventNum]?.Invoke();
				}
			}
		}
		else
		{
			isMoving = true;
			agent.SetDestination(FollowPos.position);
			if (!run)
			{
				anim.SetBool("isWalking", value: true);
			}
			else
			{
				anim.SetBool("isRunning", value: true);
			}
			if (reached)
			{
				reached = false;
			}
		}
	}

	public void ChangeOnReachEvent(int index)
	{
		curEventNum = index;
	}

	private void Audio()
	{
		if (run)
		{
			currentInterval = runInterval;
		}
		else
		{
			currentInterval = walkInterval;
		}
		if (isMoving && fsCo == null)
		{
			fsCo = StartCoroutine(FootstepInterval());
		}
	}

	private IEnumerator FootstepInterval()
	{
		footstepAS.clip = footsteps[Random.Range(0, footsteps.Count)];
		footstepAS.Play();
		yield return new WaitForSeconds(currentInterval);
		fsCo = null;
	}

	private IEnumerator IsPlayerPushing()
	{
		yield return new WaitForSeconds(1f);
		moveAway = true;
		yield return new WaitForSeconds(0.3f);
		moveAway = false;
		RotateToTarget(player.transform);
		playerPushCo = null;
	}

	public void SwitchFollow(Transform newPos)
	{
		FollowPos = newPos;
	}

	public void ChangeReachDistance(float dist)
	{
		followDist = dist;
	}

	public void RotateToTarget(Transform pos)
	{
		Vector3 forward = pos.position - base.transform.position;
		base.transform.rotation = Quaternion.LookRotation(forward);
	}

	public void Warp(Transform newPos)
	{
		Start();
		agent.Warp(newPos.position);
	}

	public void Scared()
	{
		anim.SetBool("isScared", value: true);
	}

	public void Unscared()
	{
		anim.SetBool("isScared", value: false);
	}

	public void WalkToMove()
	{
		run = false;
		agent.speed = 1.5f;
	}

	public void RunToMove()
	{
		run = true;
		agent.speed = 1.5f;
	}

	public void ToggleMove()
	{
		moving = !moving;
	}

	private void OnDisable()
	{
		StopMove();
	}

	public void StopMove()
	{
		agent.velocity = Vector3.zero;
		if (agent.pathStatus != NavMeshPathStatus.PathInvalid)
		{
			agent.ResetPath();
		}
		else if (agent.isOnNavMesh)
		{
			agent.isStopped = true;
		}
		moving = false;
		anim.SetBool("isWalking", value: false);
		anim.SetBool("isRunning", value: false);
	}

	public void StartMove()
	{
		moving = true;
	}

	public void ToggleMoveOnPush()
	{
		moveOnPush = !moveOnPush;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		Okaeri_DoorScript component = other.GetComponent<Okaeri_DoorScript>();
		if (component != null)
		{
			component.OpenDoor(muteAudio: false);
		}
	}
}
