using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomSFXStarter : MonoBehaviour
{
	public List<AudioSource> Sfxs;

	public Vector2 minMax = new Vector2(40f, 60f);

	private Coroutine co;

	private void Update()
	{
		if (co == null)
		{
			co = StartCoroutine(RandomTimer());
		}
	}

	private IEnumerator RandomTimer()
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		int index = UnityEngine.Random.Range(0, Sfxs.Count);
		Sfxs[index].Play();
		yield return new WaitForSeconds(UnityEngine.Random.Range(minMax.x, minMax.y));
		co = null;
	}
}
