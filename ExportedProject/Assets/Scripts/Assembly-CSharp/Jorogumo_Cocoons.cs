using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Jorogumo_Cocoons : MonoBehaviour
{
	public UnityEvent onTakeDown;

	private FlashlightAttackManager flashlight;

	public float takeDmg = 0.1f;

	public float health = 100f;

	public Transform fallenPt;

	public float chance = 0.5f;

	public GameObject chanceToSpwn;

	[HideInInspector]
	public bool dead;

	private Animator anim;

	private Jorogumo_CocoonManager master;

	private void Start()
	{
		anim = GetComponent<Animator>();
		master = Jorogumo_CocoonManager.Instance;
		flashlight = FlashlightAttackManager.Instance;
	}

	private void Update()
	{
		if (!dead)
		{
			if (flashlight.affectedObject == base.gameObject)
			{
				anim.Play("LightOn");
				health -= Time.deltaTime * takeDmg;
			}
			else
			{
				anim.Play("New State");
			}
			if (health <= 0f)
			{
				DestroyCocoon();
			}
		}
	}

	public void DestroyCocoon()
	{
		dead = true;
		onTakeDown.Invoke();
		anim.Play("New State");
		anim.enabled = false;
		master.CocoonDestroyed(fallenPt);
		StartCoroutine(WaitForLand());
	}

	private IEnumerator WaitForLand()
	{
		yield return new WaitForSeconds(2f);
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		if (chance < UnityEngine.Random.Range(0f, 1f))
		{
			UnityEngine.Object.Instantiate(chanceToSpwn).transform.position = fallenPt.position;
		}
	}
}
