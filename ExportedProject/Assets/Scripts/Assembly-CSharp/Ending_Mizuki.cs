using UnityEngine;
using UnityEngine.AI;

public class Ending_Mizuki : MonoBehaviour
{
	private NavMeshAgent agent;

	private Animator anim;

	public Transform behindPlayerPt;

	public Transform backToPt;

	public Transform player;

	private bool runaway;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		anim = GetComponent<Animator>();
	}

	private void Update()
	{
		if (!runaway)
		{
			if (agent.pathStatus == NavMeshPathStatus.PathInvalid || agent.pathStatus == NavMeshPathStatus.PathPartial)
			{
				if (Vector3.Distance(base.transform.position, backToPt.position) > 2f)
				{
					agent.speed = 3.5f;
				}
				else
				{
					agent.speed = 1.5f;
				}
				if (Vector3.Distance(base.transform.position, backToPt.position) > 1f)
				{
					agent.SetDestination(backToPt.position);
					anim.SetBool("isWalking", value: true);
				}
				else
				{
					anim.SetBool("isWalking", value: false);
				}
			}
			else
			{
				if (Vector3.Distance(base.transform.position, behindPlayerPt.position) > 2f)
				{
					agent.speed = 3.5f;
				}
				else
				{
					agent.speed = 1.5f;
				}
				if (Vector3.Distance(base.transform.position, behindPlayerPt.position) > 1f)
				{
					anim.SetBool("isWalking", value: true);
					agent.SetDestination(behindPlayerPt.position);
				}
				else
				{
					anim.SetBool("isWalking", value: false);
				}
			}
		}
		else
		{
			agent.SetDestination(backToPt.position);
			anim.SetBool("isWalking", value: true);
			agent.speed = 3.5f;
			if (Vector3.Distance(base.transform.position, backToPt.position) < 1f)
			{
				base.gameObject.SetActive(value: false);
			}
		}
	}

	public void RunAwayNDisappear()
	{
		runaway = true;
	}
}
