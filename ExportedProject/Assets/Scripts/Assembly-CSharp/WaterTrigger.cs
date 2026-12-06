using System.Collections;
using System.Collections.Generic;
using ThunderWire.Utility;
using UnityEngine;
using WaterBuoyancy;

public class WaterTrigger : MonoBehaviour
{
	private Camera main;

	private Footsteps footsteps;

	public ParticleSystem WaterFoam;

	public GameObject WaterSplash;

	public float foamShowSpeed = 0.5f;

	public float foamHeight;

	public bool enableWaterFoam;

	public bool isParent;

	private List<WaterFoamClass> WaterFoams = new List<WaterFoamClass>();

	private bool canSplash;

	private void Start()
	{
		main = Tools.MainCamera();
		footsteps = main.transform.root.GetComponent<Footsteps>();
		StartCoroutine(SpalshWait());
	}

	private IEnumerator SpalshWait()
	{
		yield return new WaitForSeconds(1f);
		canSplash = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((bool)other.GetComponent<Rigidbody>() && other.GetComponent<Rigidbody>().useGravity)
		{
			if (canSplash)
			{
				Object.Instantiate(WaterSplash, other.gameObject.transform.position, other.gameObject.transform.rotation);
			}
			if ((bool)other.GetComponent<FloatingObject>() && other.GetComponent<FloatingObject>().enableFoam && enableWaterFoam)
			{
				WaterFoams.Add(new WaterFoamClass
				{
					FoamObject = other.gameObject,
					Foam = Object.Instantiate(WaterFoam, other.gameObject.transform.position, base.transform.rotation)
				});
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}
		if (footsteps.gameObject.GetComponent<PlayerController>().onLadder)
		{
			footsteps.inWater = false;
			return;
		}
		footsteps.inWater = true;
		if (isParent)
		{
			footsteps.gameObject.GetComponent<PlayerController>().PlayerInWater(base.transform.parent.position.y + foamHeight);
		}
		else
		{
			footsteps.gameObject.GetComponent<PlayerController>().PlayerInWater(base.transform.position.y + foamHeight);
		}
		footsteps.gameObject.GetComponent<PlayerController>().state = 0;
	}

	private void OnTriggerExit(Collider other)
	{
		for (int i = 0; i < WaterFoams.Count; i++)
		{
			if (WaterFoams[i].FoamObject == other.gameObject && WaterFoams.Count > 0)
			{
				Object.Destroy(WaterFoams[i].Foam.gameObject);
				WaterFoams.RemoveAt(i);
			}
		}
		if (other.gameObject == main.transform.root.gameObject)
		{
			footsteps.inWater = false;
		}
	}

	public void DestroyEvent()
	{
		GetComponent<Collider>().enabled = false;
		footsteps.inWater = false;
		if (isParent)
		{
			base.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (WaterFoams.Count <= 0)
		{
			return;
		}
		foreach (WaterFoamClass waterFoam in WaterFoams)
		{
			waterFoam.Foam.gameObject.name = "Foam_" + waterFoam.FoamObject.name;
			Vector3 position = waterFoam.FoamObject.transform.position;
			if (isParent)
			{
				position.y = base.transform.parent.position.y + foamHeight;
			}
			else
			{
				position.y = base.transform.position.y + foamHeight;
			}
			waterFoam.Foam.transform.position = position;
			if (waterFoam.FoamObject.GetComponent<Rigidbody>().velocity.magnitude > foamShowSpeed)
			{
				if (waterFoam.Foam.isStopped)
				{
					waterFoam.Foam.Play(withChildren: true);
				}
			}
			else if (waterFoam.Foam.isPlaying)
			{
				waterFoam.Foam.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
			}
		}
	}
}
