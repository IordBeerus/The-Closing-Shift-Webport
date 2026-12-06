using System.Collections;
using UnityEngine;

public class Hanako_BossMode_RestroomStalls : MonoBehaviour
{
	public Transform warpPos;

	public Okaeri_DoorScript door;

	public ActivationScript interact;

	public InteractMessage msg;

	private bool isInStall;

	private Hanako_BossMode_RestroomStalls_Manager manager;

	private void Start()
	{
		manager = Hanako_BossMode_RestroomStalls_Manager.Instance;
		DeactivateStall();
	}

	public void ActivateStall()
	{
		msg.enabled = true;
		interact.enabled = true;
	}

	public void DeactivateStall()
	{
		msg.enabled = false;
		interact.enabled = false;
		door.CloseDoor(muteAudio: false);
		isInStall = false;
	}

	public void HanakoTeleportInStall(Hanako_BossMode hanako)
	{
		manager.hanakoBoss.agent.Warp(warpPos.position);
		manager.hanakoBoss.transform.rotation = warpPos.rotation;
		isInStall = true;
	}

	public void PlayerKnock()
	{
		if (isInStall)
		{
			StartCoroutine(WaitAMomentBeforeChasing());
			manager.DeactivateAllStalls();
		}
		else
		{
			DeactivateStall();
		}
	}

	private IEnumerator WaitAMomentBeforeChasing()
	{
		yield return new WaitForSeconds(2f);
		manager.hanakoBoss.inStall = false;
		door.ForceOpenDoor(muteAudio: false);
		yield return new WaitForSeconds(0.7f);
		manager.hanakoBoss.stateMachine.ChangeState(Chasing.Instance);
		yield return new WaitForSeconds(3f);
		DeactivateStall();
	}
}
