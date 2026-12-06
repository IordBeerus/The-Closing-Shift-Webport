using UnityEngine;

public class DragSound : MonoBehaviour
{
	public dragSoundType soundType;

	public AudioClip dragSound;

	[Range(0f, 1f)]
	public float dragVolume;

	[SaveableField("")]
	[HideInInspector]
	public bool isPlayed;

	private bool once;

	public void OnRigidbodyDrag()
	{
		if (!once)
		{
			if (soundType == dragSoundType.Default)
			{
				AudioSource.PlayClipAtPoint(dragSound, base.transform.position, dragVolume);
			}
			else if (!isPlayed)
			{
				AudioSource.PlayClipAtPoint(dragSound, base.transform.position, dragVolume);
				isPlayed = true;
			}
			once = true;
		}
	}

	public void OnRigidbodyRelease()
	{
		once = false;
	}
}
