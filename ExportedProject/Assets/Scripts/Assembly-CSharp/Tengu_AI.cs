using System.Collections;
using UnityEngine;

public class Tengu_AI : Enemy_AI
{
	public static Tengu_AI TenguInstance;

	public override void Awake()
	{
		base.Awake();
		TenguInstance = this;
	}

	public override void Start()
	{
		base.Start();
	}

	public override void Update()
	{
		if (!(state == "dead"))
		{
			base.Update();
		}
	}

	public override void ChaseState()
	{
		if (!(state == "attacking") && !(state == "dead") && !(state == "takeDamage") && state != "chasing")
		{
			base.stateMachine.ChangeState(Chasing.Instance);
		}
	}

	public void TriggeredFlickeringLight(Transform spawnPoint)
	{
		StartCoroutine(SpawnTengu(spawnPoint));
	}

	private IEnumerator SpawnTengu(Transform spawnPoint)
	{
		yield return new WaitForSeconds(0.5f);
		agent.Warp(spawnPoint.position);
	}

	public void EndingTriggered()
	{
		endingTriggered = true;
	}
}
