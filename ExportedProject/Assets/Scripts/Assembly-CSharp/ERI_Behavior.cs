using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class ERI_Behavior : MonoBehaviour
{
	public Transform goToPos;

	public UnityEvent OnReach;

	private NavMeshAgent agent;

	private Animator anim;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		anim = GetComponent<Animator>();
	}

	private void Update()
	{
		agent.SetDestination(goToPos.position);
		if (Vector3.Distance(base.transform.position, goToPos.position) < 1f)
		{
			agent.ResetPath();
			anim.Play("Scared");
			OnReach.Invoke();
		}
		else
		{
			anim.Play("Run");
		}
	}
}
