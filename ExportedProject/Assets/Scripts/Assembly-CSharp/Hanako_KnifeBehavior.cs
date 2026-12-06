using System.Collections;
using UnityEngine;

public class Hanako_KnifeBehavior : MonoBehaviour
{
	public float dieInSec = 1f;

	private Transform playerCam;

	private FlashlightAttackManager flashlight;

	private Coroutine lightCo;

	private bool lightOn;

	private bool move;

	private void Start()
	{
		playerCam = Camera.main.transform;
		StartCoroutine(MoveTimer());
		flashlight = FlashlightAttackManager.Instance;
	}

	private IEnumerator MoveTimer()
	{
		yield return new WaitForSeconds(3f);
		move = true;
	}

	private void Update()
	{
		if (flashlight.affectedObject == base.gameObject)
		{
			if (lightCo == null)
			{
				lightCo = StartCoroutine(LightOn());
				return;
			}
			StopCoroutine(lightCo);
			lightCo = null;
		}
		else if (move)
		{
			Quaternion b = Quaternion.LookRotation(playerCam.position - base.transform.position);
			base.transform.parent.rotation = Quaternion.Slerp(base.transform.parent.rotation, b, Time.deltaTime * 1f);
			base.transform.parent.Translate(base.transform.parent.transform.forward * 0.3f);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!collision.gameObject.CompareTag("Player"))
		{
			Object.Destroy(base.transform.parent.gameObject);
		}
	}

	private IEnumerator LightOn()
	{
		yield return new WaitForSeconds(dieInSec);
		Object.Destroy(base.transform.parent.gameObject);
	}

	public void HitPlayer()
	{
		StartCoroutine(DestroyOnTimer());
	}

	private IEnumerator DestroyOnTimer()
	{
		yield return new WaitForSeconds(1f);
		Object.Destroy(base.transform.parent.gameObject);
	}
}
