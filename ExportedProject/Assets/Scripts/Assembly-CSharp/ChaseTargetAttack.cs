using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class ChaseTargetAttack : MonoBehaviour
{
	public Transform target;

	public float atkRange = 1.3f;

	public UnityEvent OnAttack;

	private bool attacking;

	private bool attacked;

	private HFPS_GameManager gameManager;

	private NavMeshAgent agent;

	private Animator anim;

	private Animation anima;

	private void Start()
	{
		gameManager = Singleton<HFPS_GameManager>.Instance;
		agent = GetComponent<NavMeshAgent>();
		anim = GetComponent<Animator>();
		anima = GetComponent<Animation>();
	}

	private void Update()
	{
		if (Vector3.Distance(target.position, base.transform.position) < atkRange)
		{
			if (!attacking && !attacked)
			{
				StartCoroutine(attack());
			}
		}
		else if (!attacked)
		{
			agent.SetDestination(target.position);
		}
		if (attacked)
		{
			agent.ResetPath();
		}
	}

	private IEnumerator attack()
	{
		attacked = true;
		attacking = true;
		if (anim != null)
		{
			anim.Play("Attack");
		}
		if (anima != null)
		{
			anima.Play("Attack");
		}
		OnAttack.Invoke();
		yield return new WaitForSeconds(2f);
		attacking = false;
	}

	public void playAnimation(string name)
	{
		anima.Play(name);
	}
}
