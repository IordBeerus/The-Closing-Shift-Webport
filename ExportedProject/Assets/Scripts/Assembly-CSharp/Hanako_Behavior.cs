using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Hanako_Behavior : Enemy_AI
{
	[Header("Hanako Properties")]
	public FieldOfView lookBehindFov;

	public float portalHeightOffset = 0.7f;

	public float dodgeSpd = 16f;

	public GameObject PortalParticle;

	public UnityEvent OnDeath;

	[Header("Hanako: Portal")]
	public List<GameObject> playerFloorCheck;

	public float teleportTime = 30f;

	public UnityEvent OnTeleport;

	[Header("Debug")]
	public Transform DodgePos;

	public bool flashlightOn;

	public bool runaway;

	public bool dodge;

	public bool preparing;

	public bool kagamiOn;

	public bool dead;

	public int dodgedNum;

	public Vector3 dodgePos;

	[HideInInspector]
	protected bool onceAffected;

	protected Coroutine LightOnCo;

	protected Coroutine rotateCo;

	protected Coroutine teleportCo;

	public FlashlightAttackManager flashlight;

	public override void Awake()
	{
		base.Awake();
	}

	public override void Start()
	{
		base.Start();
		flashlight = FlashlightAttackManager.Instance;
		for (int i = 0; i < playerFloorCheck.Count; i++)
		{
			playerFloorCheck[i].AddComponent<Hanako_PortalFloorCheck>().master = this;
		}
	}

	public override void Update()
	{
		if (!dead)
		{
			if (runaway || dodge)
			{
				base.stateMachine.Update();
				Audio();
				return;
			}
			base.Update();
			LookBack();
			FlashlightOnBehavior();
			OnCloseToPlayer();
			TeleportCheck();
		}
	}

	public override IEnumerator LoseTimer()
	{
		yield return new WaitForSeconds(chaseTimer);
		chaseCo = null;
	}

	private void TeleportCheck()
	{
		if (state != "patrolling" && teleportCo != null)
		{
			StopCoroutine(teleportCo);
			teleportCo = null;
		}
	}

	public void PlayerEnteredFloor(Hanako_PortalFloorCheck floor)
	{
		if (state != "patrolling")
		{
			return;
		}
		for (int i = 0; i < playerFloorCheck.Count; i++)
		{
			if (playerFloorCheck[i] == floor)
			{
				wpListNum = i;
			}
		}
		teleportCo = StartCoroutine(TeleportTimer());
	}

	private IEnumerator TeleportTimer()
	{
		yield return new WaitForSeconds(teleportTime);
		Teleport();
	}

	private void Teleport()
	{
		agent.Warp(waypointLists[wpListNum].waypoints[Random.Range(0, waypointLists[wpListNum].waypoints.Count)].position);
		StartCoroutine(SpawnPortal());
	}

	public IEnumerator SpawnPortal()
	{
		GameObject portal = Object.Instantiate(PortalParticle);
		portal.transform.position = base.transform.position + Vector3.up * portalHeightOffset;
		yield return new WaitForSeconds(5f);
		if (portal != null)
		{
			Object.Destroy(portal);
		}
	}

	private void OnCloseToPlayer()
	{
		if (distToPlayer < 2f && state == "chasing")
		{
			anim.SetBool("isCloseToPlayer", value: true);
		}
		else
		{
			anim.SetBool("isCloseToPlayer", value: false);
		}
	}

	private void LookBack()
	{
		if (state != "patrolling")
		{
			return;
		}
		if (DistanceToPlayer() < lookBehindFov.viewRadius)
		{
			lookBehindFov.enabled = true;
			if (CanSeePlayerBehind())
			{
				if (idleCo != null)
				{
					StopCoroutine(idleCo);
					idleCo = null;
				}
				if (rotateCo == null)
				{
					rotateCo = StartCoroutine(LookBehind());
				}
			}
		}
		else
		{
			lookBehindFov.enabled = false;
		}
	}

	private IEnumerator LookBehind()
	{
		base.stateMachine.ChangeState(Idling.Instance);
		rotateToTarget = true;
		yield return new WaitForSeconds(3f);
		rotateToTarget = false;
		if (!CanSeePlayer())
		{
			base.stateMachine.ChangeState(Patrolling.Instance);
		}
		rotateCo = null;
	}

	private bool CanSeePlayerBehind()
	{
		if (state != "chasing" && state != "attacking" && lookBehindFov.canSeePlayer)
		{
			return true;
		}
		return false;
	}

	public virtual void FlashlightOnBehavior()
	{
		if (flashlight.affectedObject == base.gameObject)
		{
			onceAffected = true;
			base.stateMachine.ChangeState(Hanako_LightOn.Instance);
			if (flashlight.curWeapon.name == "Flashlight" && LightOnCo == null)
			{
				LightOnCo = StartCoroutine(LightTolerance());
			}
			return;
		}
		if (LightOnCo != null)
		{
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

	private IEnumerator LightTolerance()
	{
		yield return new WaitForSeconds(2f);
		float MoveTime;
		if (dodgedNum > 1)
		{
			runaway = true;
			MoveTime = 2f;
			StartCoroutine(SpawnPortal());
			yield return new WaitForSeconds(1f);
			agent.Warp(waypointLists[wpListNum].waypoints[Random.Range(0, waypointLists[wpListNum].waypoints.Count)].position);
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
			dodgedNum++;
			dodge = true;
			MoveTime = 0.3f;
		}
		yield return new WaitForSeconds(MoveTime);
		if (runaway)
		{
			dodgedNum = 0;
			runaway = false;
			base.stateMachine.ChangeState(Patrolling.Instance);
		}
		if (dodge)
		{
			dodge = false;
			DodgePos.gameObject.SetActive(value: false);
			base.stateMachine.ChangeState(Chasing.Instance);
		}
	}
}
