using UnityEngine;

public class ChangeCameraClearFlags : MonoBehaviour
{
	private Camera cam;

	[Header("skybox mats")]
	public Material noon;

	public Material evening;

	public Material night;

	public Material midnight;

	private void Start()
	{
		cam = Camera.main;
	}

	private void Update()
	{
	}

	public void ChangeToNoon()
	{
		RenderSettings.skybox = noon;
	}

	public void ChangeToEvening()
	{
		RenderSettings.skybox = evening;
	}

	public void ChangeToNight()
	{
		RenderSettings.skybox = night;
	}

	public void ChangeToMidnight()
	{
		RenderSettings.skybox = midnight;
	}
}
