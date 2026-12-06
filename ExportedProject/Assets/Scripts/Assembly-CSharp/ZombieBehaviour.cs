using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using ThunderWire.Helpers;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NPCHealth))]
public class ZombieBehaviour : MonoBehaviour, ISaveable
{
	public enum npcStates
	{
		Patrol = 0,
		Walk = 1,
		Run = 2,
		Attack = 3
	}

	private NPCHealth npcHealth;

	private NavMeshAgent _agent;

	private GameObject playerObject;

	private RandomHelper rand = new RandomHelper();

	private AnimatorStateInfo stateInfo;

	private AnimatorTransitionInfo transInfo;

	private GameObject PlayerCam;

	[Header("Main Setup")]
	public Animator _Animator;

	public LayerMask searchMask;

	public LayerMask attractionMask;

	public PatrolPoint[] patrolPoints;

	[Header("Sensors")]
	public WaypointGroup Waypoints;

	public Vector3 NPCHead;

	[Header("Sensor Settings")]
	[Range(0f, 179f)]
	public float FOVAngle = 110f;

	public float attackColliderHeight = 0.3f;

	public float smoothLookAt = 3f;

	public float smoothStopAgent = 2f;

	public bool enableLookAt;

	[Header("AI Settings")]
	[Range(0f, 2f)]
	public int intelligence;

	[Tooltip("Patrol Time (From-To)")]
	public Vector2 patrolTime = new Vector2(1f, 2f);

	public float patrolPointTime = 6f;

	public float walkSpeed = 0.4f;

	public float runSpeed = 5.5f;

	public float turnStateCutTime;

	public bool walkInPlace;

	public bool randomPatrol;

	public bool waypointPatrol;

	public bool enableGizmos;

	[Header("AI Damage Settings")]
	[Tooltip("Attack Damage given to Player (From-To)")]
	public Vector2 AttackDamage;

	[Header("Distance Settings")]
	public float stoppingDistance = 0.6f;

	public float changeStateDistance = 1f;

	public float seeDistance = 15f;

	public float chaseDistance = 4f;

	public float chaseAttackDistance = 1.5f;

	public float attackDistance = 1.7f;

	public float attractionDistance = 15f;

	public float patrolPointDetect = 2f;

	[Header("AI Sounds")]
	public AudioClip[] AttackSound;

	private bool isAttracted;

	private bool isBlocked;

	private bool isDead;

	private bool lookAt;

	private bool rootPosition;

	private bool playerChased;

	private bool goLastPos;

	private bool pathComplete;

	private bool playerDead;

	private bool patrolPending;

	private bool disablePending;

	private bool isTurning;

	private bool patrol;

	private bool turn;

	private bool load;

	private int waypoint;

	private Vector3 lastPlayerPos;

	private Vector3 patrolPointPos;

	private Vector3 playerHeadPos;

	private Vector3 npcHeadPos;

	private void Awake()
	{
		_agent = GetComponent<NavMeshAgent>();
		playerObject = Camera.main.transform.root.gameObject;
		patrolPoints = Object.FindObjectsOfType<PatrolPoint>();
		if ((bool)GetComponent<NPCHealth>())
		{
			npcHealth = GetComponent<NPCHealth>();
		}
		PlayerCam = Camera.main.gameObject;
	}

	private void Start()
	{
		_agent.stoppingDistance = stoppingDistance;
		_agent.updatePosition = false;
		_agent.updateRotation = true;
		_agent.isStopped = false;
		rootPosition = true;
	}

	private void Update()
	{
		playerDead = playerObject.GetComponentInChildren<HealthManager>().isDead;
		stateInfo = _Animator.GetCurrentAnimatorStateInfo(0);
		transInfo = _Animator.GetAnimatorTransitionInfo(0);
		Vector3 position = PlayerCam.transform.position;
		playerHeadPos = new Vector3(PlayerCam.transform.root.position.x, position.y, PlayerCam.transform.root.position.z);
		Vector3 vector = _agent.nextPosition - base.transform.position;
		_agent.nextPosition = base.transform.position + 0.9f * vector;
		if (!npcHealth || isDead || load)
		{
			return;
		}
		npcHeadPos = base.transform.position;
		npcHeadPos += NPCHead;
		if (SearchForPlayer())
		{
			lastPlayerPos = playerObject.transform.position;
			SetNewDestination(playerObject.transform.position);
			rootPosition = false;
			_agent.speed = runSpeed;
			if (!disablePending)
			{
				DisablePendingAnimations();
				disablePending = true;
			}
			if (PlayerDistance() <= attackDistance)
			{
				SetAnimatorState(npcStates.Attack, state: true, disableOthers: false);
				lookAt = enableLookAt;
			}
			else
			{
				SetAnimatorState(npcStates.Attack, state: false, disableOthers: false);
				lookAt = false;
			}
			if (PlayerDistance() >= chaseAttackDistance)
			{
				SetAnimatorState(npcStates.Run, state: true, disableOthers: false);
				SetAnimatorState(npcStates.Patrol, state: false, disableOthers: false);
				StopAgent(state: false);
			}
			else
			{
				SetAnimatorState(npcStates.Run, state: false, disableOthers: false);
				SetAnimatorState(npcStates.Patrol, state: true, disableOthers: false);
				StopAgent(state: true);
			}
			playerChased = true;
			goLastPos = false;
		}
		else
		{
			StopAgent(state: false);
			if (playerChased)
			{
				if (!goLastPos)
				{
					SetNewDestination(lastPlayerPos);
					goLastPos = true;
				}
				if (patrolPoints.Length != 0)
				{
					PatrolPoint[] array = patrolPoints;
					foreach (PatrolPoint patrolPoint in array)
					{
						if (patrolPoint.InTrigger)
						{
							patrolPointPos = patrolPoint.transform.position;
						}
					}
				}
				if (PathCompleted())
				{
					if (intelligence > 0 && patrolPointPos != Vector3.zero)
					{
						float num = Vector3.Distance(lastPlayerPos, patrolPointPos);
						Debug.Log("Current distance: " + num + " Detect at: " + patrolPointDetect);
						if (num <= patrolPointDetect)
						{
							Debug.Log("Setting Destination to Patrol Point");
							patrol = true;
							rootPosition = true;
							StopAllCoroutines();
							StartCoroutine(PatrolPointSequence());
							PatrolPoint[] array = patrolPoints;
							for (int i = 0; i < array.Length; i++)
							{
								array[i].zombieInTrigger = false;
							}
						}
					}
					playerChased = false;
					isAttracted = false;
				}
			}
			else if (!patrol)
			{
				if (!isAttracted)
				{
					disablePending = false;
					playerChased = false;
					rootPosition = !walkInPlace;
					_agent.speed = walkSpeed;
					WaypointSequence();
				}
				else if (isAttracted && !turn && !isTurning)
				{
					StartCoroutine(Patrol(7));
				}
			}
			if (turn)
			{
				rootPosition = true;
			}
		}
		if (intelligence > 0 && npcHealth.damageTaken && !isAttracted)
		{
			AttractZombie(playerObject.transform.position);
			isAttracted = true;
		}
		if (intelligence > 1 && !isAttracted)
		{
			Vector3 vector2 = SoundDetection();
			if (vector2 != Vector3.zero)
			{
				SoundAttract(vector2);
				isAttracted = true;
				patrol = true;
			}
		}
	}

	private void OnAnimatorMove()
	{
		Vector3 position = _Animator.rootPosition;
		position.y = _agent.nextPosition.y;
		_agent.updatePosition = !rootPosition;
		if (rootPosition)
		{
			base.transform.position = position;
			base.transform.rotation = _Animator.rootRotation;
		}
		else if (lookAt)
		{
			Quaternion b = Quaternion.LookRotation(playerObject.transform.position - base.transform.position);
			Quaternion rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime * smoothLookAt);
			rotation.x = 0f;
			rotation.z = 0f;
			base.transform.rotation = rotation;
		}
	}

	private void WaypointSequence()
	{
		if (!PathCompleted())
		{
			return;
		}
		if (waypointPatrol)
		{
			if (!patrolPending)
			{
				WalkToDestination(Waypoints.Waypoints[NextWaypoint()].position);
			}
			else
			{
				StartCoroutine(Patrol(Mathf.RoundToInt(Random.Range(patrolTime.x, patrolTime.y))));
			}
			patrolPending = true;
		}
		else
		{
			WalkToDestination(Waypoints.Waypoints[NextWaypoint()].position);
		}
	}

	private void StartTurn(Vector3 target)
	{
		Vector3 vector = base.transform.InverseTransformPoint(target);
		int num = Mathf.RoundToInt(Mathf.Atan2(vector.x, vector.z) * 57.29578f);
		StartCoroutine(TurnAngle(num));
	}

	private IEnumerator TurnAngle(float angle)
	{
		if (!isTurning)
		{
			turn = true;
			_agent.updateRotation = false;
			DisablePendingAnimations();
			_Animator.SetFloat("Angle", angle);
			_Animator.SetTrigger("Turn");
			isTurning = true;
		}
		if (angle >= 45f || angle <= -45f)
		{
			yield return new WaitForSeconds(stateInfo.length - turnStateCutTime);
		}
		turn = false;
		isTurning = false;
		yield return null;
	}

	private IEnumerator Patrol(int wait)
	{
		SetAnimatorState(npcStates.Patrol, state: true, disableOthers: true);
		patrol = true;
		yield return new WaitForSeconds(wait);
		patrol = false;
		patrolPending = false;
		isAttracted = false;
		yield return null;
	}

	private int NextWaypoint()
	{
		if (randomPatrol && Waypoints.Waypoints.Count > 1)
		{
			return waypoint = rand.Range(0, Waypoints.Waypoints.Count);
		}
		if (waypoint != Waypoints.Waypoints.Count - 1)
		{
			return waypoint + 1;
		}
		return 0;
	}

	private void WalkToDestination(Vector3 destination)
	{
		pathComplete = false;
		rootPosition = !walkInPlace;
		SetNewDestination(destination);
		_agent.speed = walkSpeed;
		SetAnimatorState(npcStates.Walk, state: true, disableOthers: true);
	}

	private void RunToDestination(Vector3 destination)
	{
		rootPosition = false;
		_agent.speed = runSpeed;
		SetNewDestination(destination);
		SetAnimatorState(npcStates.Run, state: true, disableOthers: true);
	}

	private void AttractZombie(Vector3 AttractPos)
	{
		StartTurn(AttractPos);
		npcHealth.damageTaken = false;
	}

	private void SoundAttract(Vector3 target)
	{
		isAttracted = true;
		patrol = false;
		patrolPending = false;
		StopAllCoroutines();
		StartTurn(target);
		StartCoroutine(SoundAttractSequence(target));
	}

	private IEnumerator SoundAttractSequence(Vector3 target)
	{
		yield return new WaitUntil(() => !turn);
		if (DistanceTo(target) >= 3f)
		{
			RunToDestination(target);
		}
		else
		{
			WalkToDestination(target);
		}
		yield return new WaitUntil(() => DistanceTo(target) <= changeStateDistance);
		SetAnimatorState(npcStates.Patrol, state: true, disableOthers: true);
		yield return new WaitForSeconds(4f);
		StartCoroutine(TurnAngle(RandomAngle(90, 180)));
		yield return new WaitUntil(() => !turn);
		SetAnimatorState(npcStates.Patrol, state: true, disableOthers: true);
		yield return new WaitForSeconds(4f);
		patrol = false;
		isAttracted = false;
		patrolPending = false;
		yield return null;
	}

	private float RandomAngle(int from, int to)
	{
		if (Random.Range(-1, 1) >= 0)
		{
			return Random.Range(from, to);
		}
		return Random.Range(-to, -from);
	}

	private IEnumerator PatrolPointSequence()
	{
		pathComplete = false;
		SetAnimatorState(npcStates.Patrol, state: true, disableOthers: true);
		yield return new WaitForSeconds(3f);
		WalkToDestination(patrolPointPos);
		yield return new WaitUntil(() => PathCompleted());
		SetAnimatorState(npcStates.Patrol, state: true, disableOthers: true);
		yield return new WaitForSeconds(patrolPointTime);
		patrol = false;
		patrolPointPos = Vector3.zero;
		yield return null;
	}

	private void SetNewDestination(Vector3 destination)
	{
		pathComplete = false;
		_agent.isStopped = false;
		_agent.updateRotation = true;
		_agent.SetDestination(destination);
	}

	public void AttackPlayer()
	{
		if (inAttackCollider())
		{
			float damage = Random.Range(AttackDamage.x, AttackDamage.y);
			playerObject.GetComponent<HealthManager>().ApplyDamage(damage, "Zombie");
		}
		AudioSource.PlayClipAtPoint(AttackSound[rand.Range(0, AttackSound.Length)], base.transform.position);
	}

	private bool inAttackCollider()
	{
		Vector3 position = base.transform.position;
		position.z -= 0.35f;
		position.y += GetComponent<CapsuleCollider>().height / 2f;
		RaycastHit[] array = Physics.SphereCastAll(position, attackColliderHeight, base.transform.forward);
		if (playerDead)
		{
			return false;
		}
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit in array2)
		{
			if (raycastHit.collider.gameObject == playerObject)
			{
				return true;
			}
		}
		return false;
	}

	public void StateMachine(bool enabled)
	{
		if (!enabled)
		{
			isDead = true;
			_Animator.enabled = false;
			_agent.isStopped = true;
			GetComponent<CapsuleCollider>().enabled = false;
		}
		else
		{
			isDead = false;
			_Animator.enabled = true;
			_agent.isStopped = false;
			GetComponent<CapsuleCollider>().enabled = true;
		}
	}

	private void SetAnimatorState(npcStates npcState, bool state, bool disableOthers)
	{
		if (disableOthers)
		{
			_Animator.SetBool("Patrol", value: false);
			_Animator.SetBool("isRunning", value: false);
			_Animator.SetBool("isWalking", value: false);
			_Animator.SetBool("isAttacking", value: false);
		}
		switch (npcState)
		{
		case npcStates.Patrol:
			_Animator.SetBool("Patrol", state);
			break;
		case npcStates.Walk:
			_Animator.SetBool("isWalking", state);
			break;
		case npcStates.Run:
			_Animator.SetBool("isRunning", state);
			break;
		case npcStates.Attack:
			_Animator.SetBool("isAttacking", state);
			break;
		}
	}

	private void DisablePendingAnimations()
	{
		_Animator.SetBool("Patrol", value: false);
		_Animator.SetBool("isRunning", value: false);
		_Animator.SetBool("isWalking", value: false);
		_Animator.SetBool("isAttacking", value: false);
	}

	private bool SearchForPlayer()
	{
		if (playerDead)
		{
			return false;
		}
		if (Physics.Linecast(npcHeadPos, playerHeadPos, out var hitInfo, searchMask, QueryTriggerInteraction.Collide))
		{
			if (hitInfo.collider.CompareTag("Player"))
			{
				isBlocked = false;
				if (isInSeeDistance())
				{
					return isDetected();
				}
				return false;
			}
			return false;
		}
		isBlocked = true;
		if (isInSeeDistance())
		{
			return isDetected();
		}
		return false;
	}

	private bool isInSeeDistance()
	{
		return PlayerDistance() <= seeDistance;
	}

	private bool isDetected()
	{
		if (isInNpcFOV())
		{
			return true;
		}
		if (playerChased && PlayerDistance() <= chaseDistance)
		{
			return true;
		}
		return false;
	}

	private Vector3 SoundDetection()
	{
		RaycastHit[] array = Physics.SphereCastAll(new Ray(base.transform.position, base.transform.forward), attractionDistance, attractionDistance, attractionMask);
		ImpactEffect impactEffect = null;
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit = array2[i];
			if ((bool)raycastHit.collider.GetComponent<ImpactEffect>())
			{
				impactEffect = raycastHit.collider.GetComponent<ImpactEffect>();
			}
			if ((bool)impactEffect && impactEffect.Impact)
			{
				impactEffect.Impact = false;
				if (Physics.Linecast(npcHeadPos, impactEffect.transform.position, out var hitInfo, searchMask, QueryTriggerInteraction.Collide) && (bool)hitInfo.collider.gameObject.GetComponent<ImpactEffect>())
				{
					return impactEffect.gameObject.transform.position;
				}
			}
		}
		return Vector3.zero;
	}

	private float PlayerDistance()
	{
		return Vector3.Distance(base.transform.position, playerObject.transform.position);
	}

	private float DistanceTo(Vector3 target)
	{
		return Vector3.Distance(base.transform.position, target);
	}

	private bool isInNpcFOV()
	{
		float num = Mathf.Min(FOVAngle, 359.9999f) / 2f;
		float num2 = Vector3.Dot(base.transform.forward, (playerObject.transform.position - base.transform.position).normalized);
		if ((1f - num2) * 90f <= num)
		{
			return true;
		}
		return false;
	}

	private bool PathCompleted()
	{
		if (!pathComplete)
		{
			if (Vector3.Distance(_agent.destination, _agent.transform.position) <= _agent.stoppingDistance + 0.5f && _agent.velocity.sqrMagnitude <= 0.05f)
			{
				pathComplete = true;
				return true;
			}
			return false;
		}
		return true;
	}

	private void StopAgent(bool state)
	{
		if (state)
		{
			_agent.velocity = Vector3.Lerp(_agent.velocity, Vector3.zero, Time.deltaTime * (smoothStopAgent * 10f));
		}
		_agent.isStopped = state;
	}

	private void OnDrawGizmosSelected()
	{
		float num = 10f;
		float num2 = FOVAngle / 2f;
		if (enableGizmos)
		{
			if (Application.isPlaying)
			{
				Vector3 vector = npcHeadPos - playerHeadPos;
				Gizmos.DrawRay(npcHeadPos, -vector);
			}
			Vector3 position = base.transform.position;
			position.z -= 0.35f;
			position.y += GetComponent<CapsuleCollider>().height / 2f;
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(position, attackColliderHeight);
			Vector3 center = base.transform.position + NPCHead;
			Gizmos.color = Color.cyan;
			Gizmos.DrawWireSphere(center, 0.05f);
			Quaternion quaternion = Quaternion.AngleAxis(0f - num2, Vector3.up);
			Quaternion quaternion2 = Quaternion.AngleAxis(num2, Vector3.up);
			Vector3 vector2 = quaternion * base.transform.forward;
			Vector3 vector3 = quaternion2 * base.transform.forward;
			Gizmos.color = Color.green;
			Gizmos.DrawRay(base.transform.position, vector2 * num);
			Gizmos.DrawRay(base.transform.position, vector3 * num);
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(base.transform.position, attractionDistance);
		}
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object>
		{
			{
				"position",
				base.transform.localPosition
			},
			{ "patrolPointPos", patrolPointPos },
			{ "lastSeenPos", lastPlayerPos },
			{
				"rotation",
				base.transform.localEulerAngles.y
			},
			{ "isDead", isDead },
			{ "npcHealth", npcHealth.Health },
			{ "isAttracted", isAttracted },
			{ "path", waypoint },
			{ "patrolPending", patrolPending },
			{ "patrol", patrol },
			{ "playerChased", playerChased },
			{ "turn", turn }
		};
	}

	public void OnLoad(JToken token)
	{
		load = true;
		isDead = (bool)token["isDead"];
		bool flag = (bool)token["patrol"];
		patrolPending = (bool)token["patrolPending"];
		playerChased = (bool)token["playerChased"];
		turn = (bool)token["turn"];
		if (isDead)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			base.transform.localPosition = token["position"].ToObject<Vector3>();
			base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, (float)token["rotation"], base.transform.eulerAngles.z);
			GetComponent<NPCHealth>().Health = (int)token["npcHealth"];
			patrolPointPos = token["patrolPointPos"].ToObject<Vector3>();
			lastPlayerPos = token["lastSeenPos"].ToObject<Vector3>();
			isAttracted = (bool)token["isAttracted"];
			waypoint = (int)token["path"];
			if (patrolPending && !flag && !isAttracted)
			{
				WalkToDestination(Waypoints.Waypoints[waypoint].position);
			}
		}
		load = false;
	}
}
