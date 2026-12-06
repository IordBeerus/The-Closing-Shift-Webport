using UnityEngine;

public class AudioVolumeController : MonoBehaviour
{
	private ConfigHandler configHandler;

	private void Awake()
	{
		configHandler = GetComponent<ConfigHandler>();
	}

	private void Update()
	{
		if (configHandler.ContainsSection("Game") && configHandler.ContainsSectionKey("Game", "Volume"))
		{
			AudioListener.volume = float.Parse(configHandler.Deserialize("Game", "Volume"));
		}
	}
}
