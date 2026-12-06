using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(Rigidbody))]
public class ImpactEffect : MonoBehaviour
{
	public AudioClip[] impactSounds;

	public float impactDetectAt;

	[HideInInspector]
	public bool Impact;

	private bool canHit;

	private void Start()
	{
		canHit = false;
		StartCoroutine(AntiSpam());
	}

	private void OnCollisionEnter(Collision col)
	{
		if (canHit)
		{
			float num = Mathf.Clamp(col.relativeVelocity.magnitude * 0.1f, 0f, 1f);
			if (impactSounds.Length != 0)
			{
				int num2 = Random.Range(0, impactSounds.Length);
				GetComponent<AudioSource>().PlayOneShot(impactSounds[num2], num);
			}
			canHit = false;
			Impact = num >= impactDetectAt;
			Debug.Log("Impact: " + Impact);
			StartCoroutine(AntiSpam());
			StartCoroutine(ImpactDetect());
		}
	}

	private IEnumerator AntiSpam()
	{
		yield return new WaitForSeconds(1f);
		canHit = true;
	}

	private IEnumerator ImpactDetect()
	{
		yield return new WaitForSeconds(3f);
		Impact = false;
	}
}
