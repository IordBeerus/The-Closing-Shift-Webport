using System.Collections;
using UnityEngine;

public class FlashlightAttack_trigger : MonoBehaviour
{
	[HideInInspector]
	public FlashlightAttack master;

	private GameObject spawnedPar;

	private Collider col;

	private Coroutine co;

	private bool lightIn;

	private FlashlightAttackManager manager;

	private Collider hitEnemy;

	private void Start()
	{
		col = GetComponent<Collider>();
		manager = FlashlightAttackManager.Instance;
	}

	private void Update()
	{
		master.master.affectedObject = null;
		master.master.affectedObjJustInTrg = null;
		if (!lightIn)
		{
			return;
		}
		if (!hitEnemy.gameObject.CompareTag("Enemy"))
		{
			master.master.affectedObject = null;
			master.master.affectedObjJustInTrg = null;
			lightIn = false;
			master.lightIn = false;
			Debug.Log("Not tagged as enemy any more!");
			return;
		}
		if (!hitEnemy.enabled)
		{
			master.master.affectedObject = null;
			master.master.affectedObjJustInTrg = null;
			lightIn = false;
			master.lightIn = false;
			Debug.Log("Collider is disabled!");
			return;
		}
		master.master.affectedObjJustInTrg = hitEnemy.gameObject;
		Vector3 forward = master.spotlight.transform.forward;
		Vector3.Distance(hitEnemy.bounds.center, master.col.bounds.center);
		if (!Physics.Raycast(master.col.bounds.center, forward, out var hitInfo, master.spotlight.range, master.master.atkRayMask))
		{
			return;
		}
		if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Default"))
		{
			master.master.affectedObject = null;
		}
		else if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			master.master.affectedObject = hitEnemy.gameObject;
			lightIn = true;
			master.lightIn = true;
			if (co == null)
			{
				co = StartCoroutine(ParticleSpawnInterval());
			}
		}
	}

	private IEnumerator ParticleSpawnInterval()
	{
		master.particlePos = manager.affectedObject.GetComponent<Collider>().bounds.center;
		spawnedPar = Object.Instantiate(master.hitParticle);
		spawnedPar.transform.position = master.particlePos;
		yield return new WaitForSeconds(1f);
		co = null;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Enemy"))
		{
			master.master.curWeapon = master;
			hitEnemy = other;
			lightIn = true;
			master.lightIn = true;
		}
	}

	private void OnEnable()
	{
		co = null;
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Enemy"))
		{
			master.master.affectedObjJustInTrg = null;
			master.master.affectedObject = null;
			master.master.curWeapon = null;
			lightIn = false;
			master.lightIn = false;
		}
	}

	private void OnDisable()
	{
		master.master.affectedObjJustInTrg = null;
		master.master.affectedObject = null;
		master.master.curWeapon = null;
		lightIn = false;
		master.lightIn = false;
	}
}
