using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Video;

public class CreditVideoEvents : MonoBehaviour
{
	public UnityEvent OnVideoFinish;

	private VideoPlayer videoPlayer;

	private void Start()
	{
		videoPlayer = GetComponent<VideoPlayer>();
		StartCoroutine(VideoPlayer(videoPlayer.length));
	}

	private IEnumerator VideoPlayer(double dur)
	{
		yield return new WaitForSeconds((float)dur);
		OnVideoFinish.Invoke();
	}
}
