using System.Collections;
using Colorful;
using UnityEngine;

public class EnemySensePlayerNearby : MonoBehaviour
{
	public float ignoreYRange = 1.5f;

	public float closeRange;

	public float farRange;

	[Space]
	public AudioSource farBGM;

	public AudioSource closeBGM;

	[Space]
	public Animator visionAnim;

	public DoubleVision vision;

	public Animator anim;

	public string far = "Far";

	public string close = "Close";

	public string defaultState = "New State";

	private Enemy_AI enemy;

	private Coroutine delayCo;

	private Transform player;

	private HFPS_GameManager gameManager;

	private float dist;

	private void Start()
	{
		gameManager = Singleton<HFPS_GameManager>.Instance;
		player = gameManager.Player.transform;
		enemy = GetComponent<Enemy_AI>();
	}

	private void Update()
	{
		dist = Vector3.Distance(player.position, base.transform.position);
		if (enemy.state != "chasing")
		{
			visionAnim.SetBool("DoubleVision", value: false);
			if (dist < farRange && dist > closeRange && Mathf.Abs(player.position.y - base.transform.position.y) < ignoreYRange)
			{
				if (delayCo == null)
				{
					delayCo = StartCoroutine(DelayedPresence(close: false));
				}
				return;
			}
			if (dist < closeRange && Mathf.Abs(player.position.y - base.transform.position.y) < ignoreYRange)
			{
				if (delayCo == null)
				{
					delayCo = StartCoroutine(DelayedPresence(close: true));
				}
				return;
			}
			if (delayCo != null)
			{
				StopCoroutine(delayCo);
				delayCo = null;
			}
			farBGM.Stop();
			closeBGM.Stop();
			anim.Play(defaultState);
		}
		else
		{
			if (closeBGM.isPlaying)
			{
				closeBGM.Stop();
			}
			if (farBGM.isPlaying)
			{
				farBGM.Stop();
			}
			visionAnim.SetBool("DoubleVision", value: true);
		}
	}

	private IEnumerator DelayedPresence(bool close)
	{
		yield return new WaitForSeconds(1.5f);
		if (close)
		{
			WhenClose();
		}
		else
		{
			WhenFar();
		}
		delayCo = null;
	}

	private void WhenFar()
	{
		if (!farBGM.isPlaying)
		{
			anim.Play(far);
			closeBGM.Stop();
			farBGM.Play();
		}
	}

	private void WhenClose()
	{
		if (!closeBGM.isPlaying)
		{
			anim.Play(close);
			farBGM.Stop();
			closeBGM.Play();
		}
	}
}
