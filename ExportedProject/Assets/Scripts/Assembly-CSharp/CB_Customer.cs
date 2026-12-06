using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(DialogueTrigger), typeof(NavMeshAgent), typeof(Animator))]
public class CB_Customer : MonoBehaviour
{
	public delegate void FinishedEverything();

	public delegate void FinishEverythingPassCustomer(CB_Customer customer);

	private Transform player;

	public bool setupLookatScript = true;

	public List<GameObject> bodyParts;

	public bool customSetting;

	public float clamp = 60f;

	public float lookSpd = 4f;

	public float returnlookSpd = 0.5f;

	public float enableDistance = 7f;

	[Header("Animation")]
	public EnemyLookAtPlayer headTurnScript;

	public bool getAnimOnThis = true;

	public Animator anim;

	public string WalkBool = "isWalking";

	[Header("Audio")]
	public float interval = 0.5f;

	public AudioSource footstepAS;

	public List<AudioClip> sound;

	[Header("Movement")]
	public bool moving = true;

	public UnityEvent StartMovingEvent;

	public float firstIdleTime = 3f;

	public float wpDist = 0.5f;

	public bool loopWP;

	public List<CB_Customer_Waypoints> waypoints;

	public bool ActivateOnLoad_FinishEvent;

	public UnityEvent FinishEvent;

	public FinishedEverything dele_FinishedEverything;

	public FinishEverythingPassCustomer dele_FinishEverythingPassCustomer;

	[Header("Debug")]
	private float distToWP;

	private int currentWPNum;

	public GameObject currentWPGO;

	private bool reachedEnd;

	private bool started;

	private bool slowlyRotating;

	private Transform slowRotFaceObj;

	private Coroutine slowRotCo;

	[HideInInspector]
	public NavMeshAgent agent;

	[HideInInspector]
	public DialogueTrigger diaTrig;

	private Coroutine stopCo;

	private Coroutine WalkCo;

	private void Load()
	{
		SaveSystemManager instance = SaveSystemManager.Instance;
		instance.save = (SaveSystemManager.Save)Delegate.Combine(instance.save, new SaveSystemManager.Save(Save));
		if (ES3.KeyExists(base.transform.name + "CurrentWPNum", SaveSystemManager.Instance.TempFile))
		{
			LoadVariables(SaveSystemManager.Instance.TempFile);
		}
		else if (ES3.KeyExists(base.transform.name + "CurrentWPNum", SaveSystemManager.Instance.CurrentFile))
		{
			LoadVariables(SaveSystemManager.Instance.CurrentFile);
		}
	}

	private void LoadVariables(string fileName)
	{
		if (ES3.KeyExists(base.transform.name + "CurrentWPNum", fileName))
		{
			currentWPNum = ES3.Load<int>(base.transform.name + "CurrentWPNum", fileName);
		}
		if (ES3.KeyExists(base.transform.name + "Transform", fileName))
		{
			Vector3 newPosition = ES3.Load<Vector3>(base.transform.name + "Transform", fileName);
			agent.Warp(newPosition);
		}
		if (ES3.KeyExists(base.transform.name + "Moving", fileName))
		{
			moving = ES3.Load<bool>(base.transform.name + "Moving", fileName);
		}
		if (ES3.KeyExists(base.transform.name + "ActivationList", fileName))
		{
			List<bool> list = ES3.Load<List<bool>>(base.transform.name + "ActivationList", fileName);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] && waypoints[i].activateOnLoad)
				{
					waypoints[i].reachEvent?.Invoke();
					waypoints[i].activated = true;
				}
			}
		}
		if (ES3.KeyExists(base.transform.name + "ReachedEnd", fileName) && ActivateOnLoad_FinishEvent)
		{
			reachedEnd = ES3.Load<bool>(base.transform.name + "ReachedEnd", fileName);
			if (reachedEnd)
			{
				FinishEvent?.Invoke();
			}
		}
	}

	private void Save()
	{
		ES3.Save(base.transform.name + "CurrentWPNum", currentWPNum, SaveSystemManager.Instance.TempFile);
		ES3.Save(base.transform.name + "Transform", base.transform.position, SaveSystemManager.Instance.TempFile);
		ES3.Save(base.transform.name + "Moving", moving, SaveSystemManager.Instance.TempFile);
		List<bool> list = new List<bool>();
		for (int i = 0; i < waypoints.Count; i++)
		{
			list.Add(waypoints[i].activated);
		}
		ES3.Save(base.transform.name + "ActivationList", list, SaveSystemManager.Instance.TempFile);
		ES3.Save(base.transform.name + "ReachedEnd", reachedEnd, SaveSystemManager.Instance.TempFile);
	}

	private void OnTriggerEnter(Collider other)
	{
		AdvancedDoorScript component = other.GetComponent<AdvancedDoorScript>();
		if (component != null)
		{
			component.OpenDoor(muteAudio: false);
		}
	}

	private void Awake()
	{
		if (getAnimOnThis)
		{
			anim = GetComponent<Animator>();
		}
	}

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		agent.updateRotation = true;
		agent.updateUpAxis = true;
		diaTrig = GetComponent<DialogueTrigger>();
		player = Singleton<PlayerController>.Instance.transform;
		if (moving)
		{
			StartMoving();
		}
		if (setupLookatScript && bodyParts.Count > 0)
		{
			for (int i = 0; i < bodyParts.Count; i++)
			{
				EnemyLookAtPlayer enemyLookAtPlayer = bodyParts[i].AddComponent<EnemyLookAtPlayer>();
				enemyLookAtPlayer.target = Singleton<HFPS_GameManager>.Instance.PlayerCamera.transform;
				enemyLookAtPlayer.clamp = clamp;
				enemyLookAtPlayer.lookSpd = lookSpd;
				enemyLookAtPlayer.returnlookSpd = returnlookSpd;
				enemyLookAtPlayer.enableDistance = enableDistance;
			}
		}
	}

	private IEnumerator Footstep()
	{
		footstepAS.clip = sound[UnityEngine.Random.Range(0, sound.Count - 1)];
		footstepAS.pitch = UnityEngine.Random.Range(0.7f, 1f);
		footstepAS.Play();
		yield return new WaitForSeconds(interval);
		WalkCo = null;
	}

	private void Update()
	{
		Footsteps();
		CheckWaypoint();
		Movement();
		SlowlyRotate();
	}

	private void Footsteps()
	{
		if (agent == null)
		{
			agent = GetComponent<NavMeshAgent>();
		}
		if (moving)
		{
			agent.updateUpAxis = false;
			if (!started)
			{
				started = true;
				StartMovingEvent.Invoke();
			}
			if (WalkCo == null && sound.Count > 0)
			{
				WalkCo = StartCoroutine(Footstep());
			}
		}
		else
		{
			started = false;
			if (WalkCo != null)
			{
				StopCoroutine(WalkCo);
				WalkCo = null;
			}
		}
	}

	private void Movement()
	{
		if (!agent.isOnNavMesh)
		{
			return;
		}
		if (moving)
		{
			if (agent.isStopped)
			{
				agent.isStopped = false;
			}
			agent.SetDestination(waypoints[currentWPNum].waypoint.position);
		}
		else if (base.gameObject.activeSelf && agent.isOnNavMesh && !agent.isStopped)
		{
			agent.velocity = Vector3.zero;
			agent.ResetPath();
			agent.isStopped = true;
		}
	}

	private void CheckWaypoint()
	{
		distToWP = Vector3.Distance(base.transform.position, waypoints[currentWPNum].waypoint.position);
		if (!moving || reachedEnd || !(distToWP < wpDist))
		{
			return;
		}
		if (currentWPNum == waypoints.Count - 1)
		{
			waypoints[currentWPNum].activated = true;
			FaceObject();
			TeleportTo();
			if (!loopWP)
			{
				stopCo = StartCoroutine(IdleTime(waypoints[currentWPNum].stopTime, halt: true));
				ReachedEnd();
			}
			else
			{
				stopCo = StartCoroutine(IdleTime(waypoints[currentWPNum].stopTime, waypoints[currentWPNum].halt));
				currentWPNum = 0;
			}
		}
		else
		{
			stopCo = StartCoroutine(IdleTime(waypoints[currentWPNum].stopTime, waypoints[currentWPNum].halt));
			waypoints[currentWPNum].activated = true;
			FaceObject();
			TeleportTo();
			currentWPGO = waypoints[currentWPNum].waypoint.gameObject;
			currentWPNum++;
		}
	}

	private void LateUpdate()
	{
		if (moving && agent.velocity != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(agent.velocity.normalized);
		}
	}

	private void SlowlyRotate()
	{
		if (slowlyRotating)
		{
			Quaternion b = Quaternion.LookRotation(slowRotFaceObj.position - base.transform.position);
			b.eulerAngles = Vector3.up * b.eulerAngles.y;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, 1f * Time.deltaTime);
		}
	}

	private void FaceObject()
	{
		if (waypoints[currentWPNum].faceObj != null)
		{
			Vector3 forward = waypoints[currentWPNum].faceObj.position - base.transform.position;
			forward.y = 0f;
			base.transform.rotation = Quaternion.LookRotation(forward);
			StartCoroutine(LookAtDuration(waypoints[currentWPNum].faceObj));
		}
	}

	public void TeleportTo()
	{
		if (waypoints[currentWPNum].teleportTo != null)
		{
			if (waypoints[currentWPNum].warpAgent)
			{
				agent.Warp(waypoints[currentWPNum].teleportTo.position);
			}
			if (waypoints[currentWPNum].parentObj)
			{
				base.transform.SetParent(waypoints[currentWPNum].teleportTo);
			}
			if (waypoints[currentWPNum].deparentObj)
			{
				base.transform.SetParent(null);
			}
			agent.velocity = Vector3.zero;
			agent.isStopped = true;
			agent.enabled = false;
			base.transform.rotation = waypoints[currentWPNum].teleportTo.rotation;
			base.transform.position = waypoints[currentWPNum].teleportTo.position;
		}
	}

	public void FaceObject(Transform obj)
	{
		Vector3 forward = obj.position - base.transform.position;
		forward.y = 0f;
		base.transform.rotation = Quaternion.LookRotation(forward);
		if (slowRotCo != null)
		{
			StopCoroutine(slowRotCo);
		}
		if (bodyParts.Count > 0)
		{
			for (int i = 0; i < bodyParts.Count; i++)
			{
				bodyParts[i].GetComponent<EnemyLookAtPlayer>().target = obj;
			}
		}
	}

	public void FaceObjectSlowly(Transform obj)
	{
		slowRotFaceObj = obj;
		slowRotCo = StartCoroutine(FaceObjectSlowlyDur());
		if (bodyParts.Count > 0)
		{
			for (int i = 0; i < bodyParts.Count; i++)
			{
				bodyParts[i].GetComponent<EnemyLookAtPlayer>().target = obj;
			}
		}
	}

	private IEnumerator FaceObjectSlowlyDur()
	{
		slowlyRotating = true;
		yield return new WaitForSeconds(1f);
		slowlyRotating = false;
	}

	private IEnumerator LookAtDuration(Transform target)
	{
		if (headTurnScript != null)
		{
			headTurnScript.target = target;
		}
		yield return new WaitForSeconds(3f);
		if (headTurnScript != null)
		{
			headTurnScript.target = null;
		}
	}

	private IEnumerator IdleTime(float dur, bool halt)
	{
		anim.SetBool(WalkBool, value: false);
		if (waypoints[currentWPNum].changeDiaType)
		{
			diaTrig.activationType = waypoints[currentWPNum].diaTypeChange;
		}
		waypoints[currentWPNum].reachEvent?.Invoke();
		moving = false;
		yield return new WaitForSeconds(dur);
		if (!halt)
		{
			StartMoving();
			stopCo = null;
		}
	}

	private void ReachedEnd()
	{
		reachedEnd = true;
		moving = false;
		FinishEvent.Invoke();
		if (dele_FinishedEverything != null)
		{
			dele_FinishedEverything();
			dele_FinishedEverything = null;
		}
		if (dele_FinishEverythingPassCustomer != null)
		{
			dele_FinishEverythingPassCustomer(this);
			dele_FinishEverythingPassCustomer = null;
		}
	}

	public void StartMoving()
	{
		agent.enabled = true;
		agent.isStopped = false;
		anim.SetBool(WalkBool, value: true);
		moving = true;
	}

	public void StartMovingWithDelay(float time)
	{
		StartCoroutine(MoveWithDelay(time));
	}

	private IEnumerator MoveWithDelay(float time)
	{
		yield return new WaitForSeconds(time);
		StartMoving();
	}

	public void StartMovingSetWP(int index)
	{
		agent.enabled = true;
		currentWPNum = index;
		anim.SetBool(WalkBool, value: true);
		moving = true;
	}

	public void StopMoving()
	{
		agent.enabled = false;
		agent.isStopped = false;
		anim.SetBool(WalkBool, value: false);
		moving = false;
	}

	public void ChangeSpeed(float spd)
	{
		agent.speed = spd;
	}
}
