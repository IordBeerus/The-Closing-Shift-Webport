using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Kubinashi_Mannequin_Manager : MonoBehaviour
{
	private int vanishNum;

	public int vanishDefeatNum = 7;

	public int changeModeVanishNum = 4;

	public UnityEvent OnChangeMode;

	public UnityEvent OnDefeat;

	public Transform deathPos;

	public Material placedManneHeadHairMat;

	public Material placedManneHeadMat;

	public static Kubinashi_Mannequin_Manager Instance;

	public List<Kubinashi_Mannequin> mannequins;

	public Kubinashi_Behavior_Boss kubinashi;

	private bool dead;

	private float t;

	private bool fadeOutPlaceHead;

	private void Awake()
	{
		Instance = this;
	}

	public void MannquinHeadPickUp(Kubinashi_Mannequin chosenMannequin)
	{
		chosenMannequin.correctOne = true;
	}

	private void Update()
	{
		if (kubinashi.state == "patrolling" && kubinashi.state != "attacking" && kubinashi.stateMachine != null)
		{
			kubinashi.stateMachine.ChangeState(Kubinashi_Chasing.Instance);
		}
		if (!dead)
		{
			return;
		}
		if (kubinashi.forceFadeOut)
		{
			if (!fadeOutPlaceHead)
			{
				t = 0f;
				fadeOutPlaceHead = true;
			}
			t += Time.deltaTime * 0.2f;
			kubinashi.bodyMat.color = Color.Lerp(Color.white, kubinashi.fadedClr, Mathf.Lerp(0f, 1f, t));
		}
		if (t < 1f && !kubinashi.forceFadeOut)
		{
			t += Time.deltaTime * 0.2f;
			kubinashi.bodyMat.color = Color.Lerp(kubinashi.fadedClr, Color.white, Mathf.Lerp(0f, 1f, t));
		}
		if (kubinashi.VanishCo != null)
		{
			StopCoroutine(kubinashi.VanishCo);
			kubinashi.VanishCo = null;
		}
	}

	public void OnVanish(bool onHit)
	{
		Debug.Log("kubinashi vanished");
		if (onHit)
		{
			vanishNum++;
		}
		if (vanishNum == changeModeVanishNum)
		{
			OnChangeMode.Invoke();
		}
		if (vanishNum == vanishDefeatNum)
		{
			kubinashi.agent.Warp(deathPos.position);
			kubinashi.enemyCol.isTrigger = false;
			dead = true;
			OnDefeat.Invoke();
			kubinashi.Defeated();
		}
		else
		{
			kubinashi.gameObject.SetActive(value: false);
			ChooseRandomOne();
		}
	}

	public void ChooseRandomOne()
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		mannequins[UnityEngine.Random.Range(0, mannequins.Count - 1)].correctOne = true;
	}
}
