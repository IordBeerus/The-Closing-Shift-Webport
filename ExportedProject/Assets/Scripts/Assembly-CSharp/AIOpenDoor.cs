using UnityEngine;

public class AIOpenDoor : MonoBehaviour
{
	public AudioSource openDoorSFX;

	private void Start()
	{
		base.gameObject.layer = 2;
	}

	private void OnTriggerEnter(Collider other)
	{
		AdvancedDoorScript component = other.GetComponent<AdvancedDoorScript>();
		if (component != null && !component.opened && !component.locked)
		{
			component.OpenDoor(muteAudio: false);
			if (openDoorSFX != null)
			{
				openDoorSFX.Play();
			}
		}
	}
}
