using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hanako_BossMode : Hanako_Behavior
{
	[Header("Boss mode")]
	public string specialWeaponName = "YataNoKagami";

	public float onLightAtkRange = 1f;

	public AudioSource inStallAS;

	public int hitDeadCnt = 7;

	public int kagamiHitCnt;

	public bool vanished;

	public bool runTowardsPlayer;

	public bool inStall;

	[Header("Audios")]
	public AudioSource dashAS;

	public AudioSource deathAS;

	public List<Transform> StallPositions;

	private Coroutine LightOnAtkCo;

	private MeshRenderer[] HanakoRend;

	private Hanako_BossMode_RestroomStalls_Manager stallsManager;

	public override void Start()
	{
		base.Start();
		HanakoRend = GetComponentsInChildren<MeshRenderer>();
		stallsManager = Hanako_BossMode_RestroomStalls_Manager.Instance;
	}

	public override void Update()
	{
		if (!vanished)
		{
			BossAudio();
			if (inStall)
			{
				base.stateMachine.ChangeState(Idling.Instance);
			}
			else
			{
				base.Update();
			}
		}
	}

	private void BossAudio()
	{
		if (inStall)
		{
			if (inStallAS.volume < 0.15f)
			{
				inStallAS.volume += Time.deltaTime * 0.05f;
			}
		}
		else
		{
			inStallAS.volume -= Time.deltaTime * 0.1f;
		}
	}

	public override void FlashlightOnBehavior()
	{
		if (flashlight.affectedObject == base.gameObject)
		{
			if (flashlight.curWeapon.name == specialWeaponName)
			{
				onceAffected = true;
				if (state != "LightOn")
				{
					base.stateMachine.ChangeState(Hanako_LightOn.Instance);
				}
				kagamiOn = true;
				if (LightOnCo == null)
				{
					LightOnCo = StartCoroutine(KagamiTolerance());
				}
				if (LightOnAtkCo == null && distToPlayer < onLightAtkRange)
				{
					Debug.Log("attacking while light on");
					LightOnAtkCo = StartCoroutine(LightOnAttack());
				}
			}
			return;
		}
		if (LightOnCo != null)
		{
			kagamiOn = false;
			StopCoroutine(LightOnCo);
			LightOnCo = null;
		}
		if (onceAffected)
		{
			onceAffected = false;
			if (state != "chasing")
			{
				base.stateMachine.ChangeState(Chasing.Instance);
			}
		}
	}

	public override IEnumerator LoseTimer()
	{
		yield return new WaitForSeconds(0f);
	}

	private IEnumerator LightOnAttack()
	{
		base.stateMachine.ChangeState(Attacking.Instance);
		yield return new WaitForSeconds(attackDur);
		if (flashlight.affectedObject == base.gameObject)
		{
			base.stateMachine.ChangeState(Hanako_LightOn.Instance);
		}
		else
		{
			base.stateMachine.ChangeState(Chasing.Instance);
		}
		LightOnAtkCo = null;
	}

	private IEnumerator KagamiTolerance()
	{
		yield return new WaitForSeconds(Random.Range(0.5f, 2f));
		float DodgeTime = 0f;
		if (dodgedNum > 2)
		{
			runaway = true;
			kagamiHitCnt++;
			if (kagamiHitCnt > hitDeadCnt)
			{
				IfDead();
				yield break;
			}
			StartCoroutine(SpawnPortal());
			yield return new WaitForSeconds(1f);
			StartCoroutine(Teleport());
		}
		else
		{
			Vector2 vector = Random.insideUnitCircle * Random.Range(2, 6);
			dodgePos = new Vector3(player.transform.position.x + vector.x, base.transform.position.y, player.transform.position.z + vector.y);
			if (DodgePos != null)
			{
				DodgePos.gameObject.SetActive(value: true);
				DodgePos.position = dodgePos;
			}
			if (dashAS.isPlaying)
			{
				dashAS.Stop();
			}
			dashAS.Play();
			dodgedNum++;
			dodge = true;
			DodgeTime = 0.3f;
		}
		yield return new WaitForSeconds(DodgeTime);
		if (dodge)
		{
			dodge = false;
			DodgePos.gameObject.SetActive(value: false);
			base.stateMachine.ChangeState(Chasing.Instance);
		}
	}

	private IEnumerator Teleport()
	{
		vanished = true;
		for (int i = 0; i < HanakoRend.Length; i++)
		{
			HanakoRend[i].enabled = false;
		}
		float num = Random.Range(0f, 1f);
		if (num < 0.33f)
		{
			agent.Warp(waypointLists[wpListNum].waypoints[Random.Range(0, waypointLists[wpListNum].waypoints.Count)].position);
		}
		else if (num < 0.66f)
		{
			agent.Warp(StallPositions[Random.Range(0, waypointLists[wpListNum].waypoints.Count)].position);
			runTowardsPlayer = true;
		}
		else
		{
			stallsManager.ActivateAllStalls();
			stallsManager.hanakoStalls[Random.Range(0, stallsManager.hanakoStalls.Count)].HanakoTeleportInStall(this);
			inStall = true;
		}
		yield return new WaitForSeconds(Random.Range(3, 4));
		vanished = false;
		for (int j = 0; j < HanakoRend.Length; j++)
		{
			HanakoRend[j].enabled = true;
		}
		PostTeleport();
	}

	private void IfDead()
	{
		deathAS.Play();
		dead = true;
		base.stateMachine.ChangeState(Dead.Instance);
		GetComponentInChildren<EnemyLookAtPlayer>().dontFacePlayer = true;
		enemyCol.enabled = false;
		OnDeath.Invoke();
	}

	private void PostTeleport()
	{
		dodgedNum = 0;
		runaway = false;
		base.stateMachine.ChangeState(Patrolling.Instance);
		if (runTowardsPlayer)
		{
			runTowardsPlayer = false;
			base.stateMachine.ChangeState(Chasing.Instance);
		}
	}
}
