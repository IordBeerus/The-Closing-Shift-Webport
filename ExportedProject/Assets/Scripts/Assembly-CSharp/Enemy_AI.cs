using System;
using System.Collections;
using System.Collections.Generic;
using StateMechanics;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(FieldOfView))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class Enemy_AI : MonoBehaviour
{
	public string enemyName;

	[Space]
	public GameObject player;

	public string state = "patrolling";

	[Header("Waypoint system")]
	public float WPDist = 0.5f;

	public int wpListNum;

	public List<WaypointLists> waypointLists;

	[Header("Enemy Properties")]
	public float idleTime = 1f;

	public float runSpd = 3f;

	public float walkSpd = 1f;

	public float chaseTimer = 7f;

	public float attackRange = 0.5f;

	public float attackDur = 1f;

	public float loseDist = 5f;

	[Header("OnLook system('Sanity system')")]
	public LayerMask BlockMask;

	public float viewDist;

	public float lookTimer;

	[Header("Audio")]
	public AudioSource chaseAS;

	public AudioSource detectionAS;

	public AudioSource footstepAS;

	private AudioSource footstep2;

	private AudioSource footstep3;

	private AudioSource footstep4;

	public float walkInterval;

	public float runInterval;

	public List<AudioClip> footsteps;

	public List<AudioClip> detections;

	[Header("Camera FX")]
	public Animator detectionFX;

	public string detectionAnim = "Detection";

	[Header("Debug")]
	public bool rotateToTarget;

	public bool endingTriggered;

	[HideInInspector]
	public Vector3 alertedPos;

	[HideInInspector]
	public static Enemy_AI Instance;

	[HideInInspector]
	public Collider enemyCol;

	[HideInInspector]
	public NavMeshAgent agent;

	[HideInInspector]
	public FieldOfView fov;

	[HideInInspector]
	public Animator anim;

	public int currentWP;

	[HideInInspector]
	public HealthManager playerHealth;

	private EnemyLookAtPlayer[] lookAtScripts;

	private HFPS_GameManager gameManager;

	private bool lookAtScriptsActive;

	private bool playerDead;

	private bool enemyFroze;

	protected float distToPlayer;

	protected Camera playerCam;

	public Coroutine idleCo;

	protected Coroutine chaseCo;

	protected Coroutine attackCo;

	protected Coroutine footstepCo;

	private int altFS;

	public StateMachine<Enemy_AI> stateMachine { get; set; }

	public virtual void Awake()
	{
		Instance = this;
		agent = GetComponent<NavMeshAgent>();
		fov = GetComponent<FieldOfView>();
		anim = GetComponent<Animator>();
		playerHealth = player.GetComponent<HealthManager>();
		enemyCol = base.gameObject.GetComponent<Collider>();
		base.gameObject.tag = "Enemy";
		if (!base.gameObject.CompareTag("Enemy"))
		{
			Debug.LogError("enemy tag missing");
		}
	}

	private void OnEnable()
	{
		if (stateMachine == null)
		{
			stateMachine = new StateMachine<Enemy_AI>(this);
		}
	}

	public virtual void Start()
	{
		if (stateMachine == null)
		{
			stateMachine = new StateMachine<Enemy_AI>(this);
		}
		stateMachine.ChangeState(Patrolling.Instance);
		gameManager = Singleton<HFPS_GameManager>.Instance;
		playerCam = Camera.main;
		SetUpNewFootStepAS();
		lookAtScripts = base.gameObject.GetComponentsInChildren<EnemyLookAtPlayer>();
	}

	private void SetUpNewFootStepAS()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		footstep2 = gameObject.AddComponent<AudioSource>();
		footstep2.spatialBlend = footstepAS.spatialBlend;
		footstep2.volume = footstepAS.volume;
		footstep2.rolloffMode = AudioRolloffMode.Linear;
		footstep2.minDistance = 0f;
		GameObject gameObject2 = new GameObject();
		gameObject2.transform.parent = base.transform;
		gameObject2.transform.localPosition = Vector3.zero;
		footstep3 = gameObject2.AddComponent<AudioSource>();
		footstep3.spatialBlend = footstepAS.spatialBlend;
		footstep3.volume = footstepAS.volume;
		footstep3.rolloffMode = AudioRolloffMode.Linear;
		footstep3.minDistance = 0f;
		GameObject gameObject3 = new GameObject();
		gameObject3.transform.parent = base.transform;
		gameObject3.transform.localPosition = Vector3.zero;
		footstep4 = gameObject3.AddComponent<AudioSource>();
		footstep4.spatialBlend = footstepAS.spatialBlend;
		footstep4.volume = footstepAS.volume;
		footstep4.rolloffMode = AudioRolloffMode.Linear;
		footstep4.minDistance = 0f;
	}

	public void FootstepPropChange(float volume, float maxDistance)
	{
		footstepAS.volume = volume;
		footstepAS.maxDistance = maxDistance;
		footstep2.volume = volume;
		footstep2.maxDistance = maxDistance;
		footstep3.volume = volume;
		footstep3.maxDistance = maxDistance;
		footstep4.volume = volume;
		footstep4.maxDistance = maxDistance;
	}

	public virtual void Update()
	{
		if (playerHealth.isDead || endingTriggered)
		{
			if (!playerDead)
			{
				playerDead = true;
				stateMachine.ChangeState(Idling.Instance);
			}
			return;
		}
		if (gameManager.isPlayerLocked && !gameManager.isPaused)
		{
			if (!enemyFroze)
			{
				enemyFroze = true;
				stateMachine.ChangeState(Idling.Instance);
			}
			return;
		}
		if (enemyFroze)
		{
			enemyFroze = false;
			stateMachine.ChangeState(Patrolling.Instance);
		}
		distToPlayer = Vector3.Distance(base.transform.position, playerCam.transform.position);
		stateMachine.Update();
		DisplayCurrentState();
		ChaseState();
		AttackState();
		Audio();
		LookAtPlayerScript();
	}

	private void LookAtPlayerScript()
	{
		if (state == "chasing" || state == "attacking")
		{
			if (lookAtScriptsActive)
			{
				for (int i = 0; i < lookAtScripts.Length; i++)
				{
					lookAtScripts[i].dontFacePlayer = false;
				}
				lookAtScriptsActive = false;
			}
		}
		else if (!lookAtScriptsActive)
		{
			for (int j = 0; j < lookAtScripts.Length; j++)
			{
				lookAtScripts[j].dontFacePlayer = true;
			}
			lookAtScriptsActive = true;
		}
	}

	public virtual void Audio()
	{
		if (state == "chasing" || state == "attacking")
		{
			chaseAS.volume = 1f;
		}
		else
		{
			chaseAS.volume = 0f;
		}
		if (anim.GetBool("isRunning") && !anim.GetBool("isWalking") && footstepCo == null)
		{
			footstepCo = StartCoroutine(FootStepInterval(runInterval));
		}
		else if (!anim.GetBool("isRunning") && anim.GetBool("isWalking") && footstepCo == null)
		{
			footstepCo = StartCoroutine(FootStepInterval(walkInterval));
		}
	}

	protected IEnumerator FootStepInterval(float interval)
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		int index = UnityEngine.Random.Range(0, footsteps.Count - 1);
		if (altFS == 0)
		{
			footstepAS.clip = footsteps[index];
			footstepAS.Play();
			altFS++;
		}
		else if (altFS == 1)
		{
			footstep2.clip = footsteps[index];
			footstep2.Play();
			altFS++;
		}
		else if (altFS == 2)
		{
			footstep3.clip = footsteps[index];
			footstep3.Play();
			altFS++;
		}
		else if (altFS == 3)
		{
			footstep4.clip = footsteps[index];
			footstep4.Play();
			altFS = 0;
		}
		yield return new WaitForSeconds(interval);
		footstepCo = null;
	}

	public void PlayDetectionSound()
	{
		Debug.Log("Play detection sound");
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		int index = UnityEngine.Random.Range(0, detections.Count);
		detectionAS.clip = detections[index];
		detectionAS.Play();
	}

	public virtual void AttackState()
	{
		if ((!(state != "chasing") || !(state != "takeDamage")) && DistanceToPlayer() < attackRange && state != "attacking" && attackCo == null)
		{
			attackCo = StartCoroutine(AttackDuration());
		}
	}

	public virtual IEnumerator AttackDuration()
	{
		stateMachine.ChangeState(Attacking.Instance);
		yield return new WaitForSeconds(attackDur);
		if (state != "chasing" && state != "takeDamage")
		{
			stateMachine.ChangeState(Chasing.Instance);
		}
		attackCo = null;
	}

	public virtual void ChaseState()
	{
		if (state == "attacking" || state == "dead" || state == "takeDamage")
		{
			return;
		}
		if (CanSeePlayer() && state != "chasing")
		{
			stateMachine.ChangeState(Chasing.Instance);
		}
		if (!(state == "chasing"))
		{
			return;
		}
		if (DistanceToPlayer() > loseDist)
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

	public virtual IEnumerator LoseTimer()
	{
		yield return new WaitForSeconds(chaseTimer);
		Debug.Log("lost player");
		PlayerLost();
	}

	public virtual void PlayerLost()
	{
		idleCo = StartCoroutine(IdleDelayCoroutine(idleTime));
		chaseCo = null;
	}

	public virtual void IdleDelay(float dur)
	{
		idleCo = StartCoroutine(IdleDelayCoroutine(dur));
	}

	public IEnumerator IdleDelayCoroutine(float dur)
	{
		stateMachine.ChangeState(Idling.Instance);
		yield return new WaitForSeconds(dur);
		idleCo = StartCoroutine(RotateBeforePatrolling());
	}

	private IEnumerator RotateBeforePatrolling()
	{
		rotateToTarget = true;
		yield return new WaitForSeconds(1.5f);
		stateMachine.ChangeState(Patrolling.Instance);
	}

	public virtual void TakeHit()
	{
		stateMachine.ChangeState(TakeDamage.Instance);
	}

	public bool CheckIfInView()
	{
		if (!CheckIfBlocked() && OnScreen() && distToPlayer < viewDist)
		{
			return true;
		}
		return false;
	}

	public void DisplayCurrentState()
	{
		base.gameObject.name = state;
	}

	public float DistanceToPlayer()
	{
		return Vector3.Distance(base.transform.position, player.transform.position);
	}

	protected bool CanSeePlayer()
	{
		if (gameManager.isPlayerTalking || gameManager.isPlayerInCutscene)
		{
			return false;
		}
		return fov.canSeePlayer;
	}

	private bool CheckIfBlocked()
	{
		Vector3 direction = playerCam.transform.position - (base.transform.position + Vector3.up);
		if (Physics.Raycast(base.transform.position + Vector3.up, direction, out var _, distToPlayer, BlockMask))
		{
			return true;
		}
		return false;
	}

	private bool OnScreen()
	{
		Vector3 vector = playerCam.WorldToViewportPoint(base.transform.position + Vector3.up);
		if (vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f)
		{
			return vector.y < 1f;
		}
		return false;
	}

	public void TeleportAgent(Transform pos)
	{
		agent.Warp(pos.position);
	}

	public void ChangeWaypointIndex(int index)
	{
		currentWP = 0;
		wpListNum = index;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		Okaeri_DoorScript component = other.GetComponent<Okaeri_DoorScript>();
		AdvancedDoorScript component2 = other.GetComponent<AdvancedDoorScript>();
		if (component != null)
		{
			component.OpenDoor(muteAudio: false);
		}
		if (component2 != null)
		{
			component2.OpenDoor(muteAudio: false);
		}
	}
}
