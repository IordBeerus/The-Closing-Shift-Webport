using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SecurityCameras : MonoBehaviour
{
	public bool onInteract = true;

	public Animator Fade;

	public AudioClip Switch;

	public AudioClip move;

	public Vector2 moveCamClamp = new Vector2(-0.2f, 0.2f);

	public UnityEvent Start;

	public UnityEvent Exit;

	public Transform mainCamPos;

	public List<SecurityCameras_Set> cameras;

	private AudioSource AS;

	private Camera MainCam;

	private float oriFOV;

	private Coroutine co;

	private bool isIn;

	private int currentNum;

	private float mouseX;

	private float mouseY;

	private void Awake()
	{
		MainCam = Camera.main;
		oriFOV = MainCam.fieldOfView;
		AS = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (!isIn)
		{
			if (onInteract && InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.Instance.FireKey) && co == null)
			{
				co = StartCoroutine(PeepDelay());
				StartPeep();
			}
			return;
		}
		if (Input.GetKeyDown(InteractManager.Instance.FireKey) && co == null)
		{
			co = StartCoroutine(PeepDelay());
			ExitPeep();
		}
		SwitchCam();
		PeepHoleMovement();
	}

	private void SwitchCam()
	{
		if (isIn)
		{
			if (Input.GetAxis("Mouse X") > 0f || Input.GetAxis("Mouse Y") > 0f)
			{
				if (!AS.isPlaying)
				{
					AS.clip = move;
					AS.Play();
				}
			}
			else if (AS.isPlaying)
			{
				AS.Stop();
			}
		}
		else
		{
			AS.Stop();
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			GoNext();
		}
		else if (Input.GetKeyDown(KeyCode.A))
		{
			GoPrevious();
		}
	}

	public void GoNext()
	{
		if (cameras.Count - 1 <= currentNum)
		{
			currentNum = 0;
			mainCamPos.position = cameras[currentNum].camPos.position;
			mainCamPos.rotation = cameras[currentNum].camPos.rotation;
		}
		else
		{
			currentNum++;
			mainCamPos.position = cameras[currentNum].camPos.position;
			mainCamPos.rotation = cameras[currentNum].camPos.rotation;
		}
		cameras[currentNum].onSwitch.Invoke();
		AudioSource.PlayClipAtPoint(Switch, base.transform.position);
	}

	public void GoPrevious()
	{
		if (0 >= currentNum)
		{
			currentNum = cameras.Count - 1;
			mainCamPos.position = cameras[currentNum].camPos.position;
			mainCamPos.rotation = cameras[currentNum].camPos.rotation;
		}
		else
		{
			currentNum--;
			mainCamPos.position = cameras[currentNum].camPos.position;
			mainCamPos.rotation = cameras[currentNum].camPos.rotation;
		}
		cameras[currentNum].onSwitch.Invoke();
		AudioSource.PlayClipAtPoint(Switch, base.transform.position);
	}

	public void StartPeep()
	{
		if (MainCam == null)
		{
			MainCam = Camera.main;
		}
		co = StartCoroutine(PeepDelay());
		StartCoroutine(IN());
		isIn = true;
	}

	public void ExitPeep()
	{
		StartCoroutine(OUT());
		isIn = false;
	}

	private void PeepHoleMovement()
	{
		if (mainCamPos != null)
		{
			mouseX -= Input.GetAxis("Mouse X") * 0.004f;
			mouseY += Input.GetAxis("Mouse Y") * 0.004f;
			mouseX = Mathf.Clamp(mouseX, moveCamClamp.x, moveCamClamp.y);
			mouseY = Mathf.Clamp(mouseY, moveCamClamp.x, moveCamClamp.y);
			cameras[currentNum].LookAtPt.localPosition = new Vector3(mouseX, mouseY, cameras[currentNum].LookAtPt.transform.localPosition.z);
			mainCamPos.transform.LookAt(cameras[currentNum].LookAtPt);
			if (Input.GetKey(KeyCode.Mouse1))
			{
				MainCam.fieldOfView = 30f;
			}
			else
			{
				MainCam.fieldOfView = oriFOV;
			}
			if (Input.GetKeyDown(KeyCode.Mouse1))
			{
				AudioSource.PlayClipAtPoint(Switch, base.transform.position);
			}
			if (Input.GetKeyUp(KeyCode.Mouse1))
			{
				AudioSource.PlayClipAtPoint(Switch, base.transform.position);
			}
		}
	}

	private IEnumerator PeepDelay()
	{
		yield return new WaitForSeconds(4f);
		co = null;
	}

	private IEnumerator IN()
	{
		Fade.Play("FadeOut");
		yield return new WaitForSeconds(3f);
		Start.Invoke();
		currentNum = 0;
		mainCamPos.position = cameras[0].camPos.position;
		mainCamPos.rotation = cameras[0].camPos.rotation;
		Fade.Play("FadeIn");
	}

	private IEnumerator OUT()
	{
		Fade.Play("FadeOut");
		yield return new WaitForSeconds(3f);
		MainCam.enabled = true;
		mainCamPos.localPosition = Vector3.zero;
		mainCamPos.localRotation = Quaternion.identity;
		Fade.Play("FadeIn");
		Exit.Invoke();
	}
}
