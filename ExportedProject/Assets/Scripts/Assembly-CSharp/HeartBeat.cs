using ThunderWire.Helpers;
using UnityEngine;
using UnityEngine.UI;

public class HeartBeat : MonoBehaviour
{
	public GameObject m_animation;

	public Text healthText;

	[Space(5f)]
	public string heartAnimation;

	public float beatSpeed = 1f;

	[Space(5f)]
	public HeartBeatSpeed[] heartBeatSpeeds;

	private void Start()
	{
		m_animation.GetComponent<Animation>().Play(heartAnimation);
	}

	private void Update()
	{
		int num = Parser.Convert<int>(healthText.text);
		if (heartBeatSpeeds.Length != 0)
		{
			HeartBeatSpeed[] array = heartBeatSpeeds;
			foreach (HeartBeatSpeed heartBeatSpeed in array)
			{
				if (num <= heartBeatSpeed.health)
				{
					m_animation.GetComponent<Animation>()[heartAnimation].speed = heartBeatSpeed.speed;
				}
			}
			if (num >= heartBeatSpeeds[0].health)
			{
				m_animation.GetComponent<Animation>()[heartAnimation].speed = beatSpeed;
			}
		}
		else
		{
			m_animation.GetComponent<Animation>()[heartAnimation].speed = beatSpeed;
		}
	}

	private void OnEnable()
	{
		m_animation.GetComponent<Animation>().Play(heartAnimation);
	}
}
