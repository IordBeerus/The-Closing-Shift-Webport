using System;
using System.Collections;
using UnityEngine;

public class RandomBGMStarter : MonoBehaviour
{
	public Vector2 minMax = new Vector2(0f, 10f);

	private void Start()
	{
		StartCoroutine(RandomStart());
	}

	private IEnumerator RandomStart()
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		UnityEngine.Random.Range(minMax.x, minMax.y);
		yield return new WaitForSeconds(UnityEngine.Random.Range(minMax.x, minMax.y));
		GetComponent<AudioSource>().Play();
	}
}
