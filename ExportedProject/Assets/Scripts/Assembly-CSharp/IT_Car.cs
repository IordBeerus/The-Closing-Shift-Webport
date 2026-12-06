using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class IT_Car : MonoBehaviour
{
	public enum TireRotation
	{
		x = 0,
		y = 1,
		z = 2
	}

	public bool moving = true;

	[Space]
	public GameObject carlights;

	public TireRotation tireRotation;

	public float tireSpd = 0.5f;

	public Transform tire1;

	public Transform tire2;

	public Transform tire3;

	public Transform tire4;

	[Space]
	public AudioClip StartEngine;

	public AudioSource Engine;

	[Space]
	public UnityEvent OnStart;

	public UnityEvent OnStop;

	[Space]
	public float wpDist = 0.5f;

	public List<CB_Customer_Waypoints> waypoints;

	public UnityEvent FinishEvent;

	private bool halted;

	private bool reachedEnd;

	private int currentWPNum;

	private Coroutine stopCo;

	private Coroutine WalkCo;

	private NavMeshAgent agent;

	private Coroutine engineWarmUpCo;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		if (Engine != null)
		{
			Engine.Stop();
		}
		if (carlights != null)
		{
			carlights.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		CarOnAndOff();
		MovingAndStopping();
		EndReachedCheck();
	}

	private void EndReachedCheck()
	{
		if (!reachedEnd && Vector3.Distance(base.transform.position, waypoints[currentWPNum].waypoint.position) < wpDist)
		{
			if (currentWPNum == waypoints.Count - 1)
			{
				waypoints[currentWPNum].reachEvent.Invoke();
				ReachedEnd();
			}
			else
			{
				stopCo = StartCoroutine(IdleTime(waypoints[currentWPNum].stopTime, waypoints[currentWPNum].halt));
				waypoints[currentWPNum].reachEvent.Invoke();
				currentWPNum++;
			}
		}
	}

	private void MovingAndStopping()
	{
		if (moving)
		{
			if (halted)
			{
				halted = false;
			}
			if (tire1 != null)
			{
				if (tireRotation == TireRotation.x)
				{
					tire1.Rotate(Vector3.right * tireSpd, Space.Self);
					tire2.Rotate(Vector3.right * tireSpd, Space.Self);
					tire3.Rotate(Vector3.right * tireSpd, Space.Self);
					tire4.Rotate(Vector3.right * tireSpd, Space.Self);
				}
				else if (tireRotation == TireRotation.y)
				{
					tire1.Rotate(Vector3.up * tireSpd, Space.Self);
					tire2.Rotate(Vector3.up * tireSpd, Space.Self);
					tire3.Rotate(Vector3.up * tireSpd, Space.Self);
					tire4.Rotate(Vector3.up * tireSpd, Space.Self);
				}
				else if (tireRotation == TireRotation.z)
				{
					tire1.Rotate(Vector3.forward * tireSpd, Space.Self);
					tire2.Rotate(Vector3.forward * tireSpd, Space.Self);
					tire3.Rotate(Vector3.forward * tireSpd, Space.Self);
					tire4.Rotate(Vector3.forward * tireSpd, Space.Self);
				}
			}
			agent.SetDestination(waypoints[currentWPNum].waypoint.position);
		}
		else if (agent.hasPath)
		{
			agent.ResetPath();
		}
	}

	private void CarOnAndOff()
	{
		if (halted)
		{
			if (Engine != null && Engine.isPlaying)
			{
				Engine.Stop();
			}
			if (carlights != null)
			{
				carlights.SetActive(value: false);
			}
		}
		else if (moving)
		{
			if (Engine != null && !Engine.isPlaying)
			{
				Engine.Play();
			}
			if (carlights != null)
			{
				carlights.SetActive(value: true);
			}
		}
	}

	private IEnumerator IdleTime(float dur, bool halt)
	{
		StopMoving();
		yield return new WaitForSeconds(dur);
		if (!halt)
		{
			StartMoving();
			stopCo = null;
		}
		else
		{
			halted = true;
		}
	}

	private void ReachedEnd()
	{
		reachedEnd = true;
		StopMoving();
		FinishEvent.Invoke();
	}

	private IEnumerator WarmUpEngine()
	{
		if (StartEngine != null)
		{
			AudioSource.PlayClipAtPoint(StartEngine, base.transform.position);
		}
		yield return new WaitForSeconds(3f);
		OnStart?.Invoke();
		moving = true;
		engineWarmUpCo = null;
	}

	public void StartMoving()
	{
		Debug.Log("starting car");
		if (engineWarmUpCo == null)
		{
			engineWarmUpCo = StartCoroutine(WarmUpEngine());
		}
	}

	public void StopMoving()
	{
		OnStop?.Invoke();
		moving = false;
	}

	public void ChangeSpd(float spd)
	{
		agent.speed = spd;
	}
}
