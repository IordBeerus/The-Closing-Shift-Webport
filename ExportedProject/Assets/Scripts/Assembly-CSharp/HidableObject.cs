using System.Collections;
using UnityEngine;

public class HidableObject : MonoBehaviour
{
	public bool crouchOnEnter;

	public Transform hidePos;

	public Transform exitPos;

	public float hideDelay = 2f;

	[Header("Animation")]
	public Animator anim;

	public string openAnim;

	public string closeAnim;

	[Header("audio")]
	public AudioClip detectOpen;

	public AudioClip open;

	public AudioClip close;

	[Header("Message")]
	public int enter;

	public int exit = 1;

	[HideInInspector]
	private bool hidden;

	private GameObject player;

	private PlayerController controller;

	private Coroutine blockCo;

	private InteractMessage message;

	private InputController input;

	private HFPS_GameManager gameManager;

	private KeyCode UseKey;

	private bool openingHidingSpot;

	private Coroutine MovePlayerCo;

	private void Start()
	{
		message = GetComponent<InteractMessage>();
		input = Singleton<InputController>.Instance;
		player = Singleton<HFPS_GameManager>.Instance.Player;
		controller = player.GetComponent<PlayerController>();
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		if (!openingHidingSpot && InteractManager.InteractingObject == base.gameObject && blockCo == null && !gameManager.isPlayerCaught && !gameManager.inventoryOpen && Input.GetKeyDown(UseKey))
		{
			Hide();
		}
	}

	private void Hide()
	{
		blockCo = StartCoroutine(HideDelay());
		StartCoroutine(OpenNClose());
		if (!hidden)
		{
			if (crouchOnEnter)
			{
				controller.state = 1;
			}
			message.ChangeMessageNum(exit);
			player.transform.position = hidePos.position;
			player.transform.rotation = hidePos.rotation;
			hidden = true;
		}
		else
		{
			if (crouchOnEnter)
			{
				controller.state = 0;
			}
			message.ChangeMessageNum(enter);
			player.transform.position = exitPos.position;
			player.transform.rotation = exitPos.rotation;
			hidden = false;
		}
		Singleton<HFPS_GameManager>.Instance.IsPlayerHidden(hidden, base.gameObject.GetComponent<HidableObject>());
	}

	private IEnumerator HideDelay()
	{
		yield return new WaitForSeconds(hideDelay);
		blockCo = null;
	}

	private IEnumerator OpenNClose()
	{
		anim.Play(openAnim);
		AudioSource.PlayClipAtPoint(open, base.transform.position);
		yield return new WaitForSeconds(0.5f);
		AudioSource.PlayClipAtPoint(close, base.transform.position);
		anim.Play(closeAnim);
	}

	public void PlayerFound()
	{
		StartCoroutine(PlayerFoundOpenNClose());
		if (MovePlayerCo == null)
		{
			MovePlayerCo = StartCoroutine(MovePlayerOut());
		}
		AudioSource.PlayClipAtPoint(detectOpen, base.transform.position);
	}

	private IEnumerator MovePlayerOut()
	{
		yield return new WaitForSeconds(1.5f);
		player.transform.position = exitPos.position;
		player.transform.rotation = exitPos.rotation;
		MovePlayerCo = null;
	}

	private IEnumerator PlayerFoundOpenNClose()
	{
		openingHidingSpot = true;
		anim.Play(openAnim);
		AudioSource.PlayClipAtPoint(open, base.transform.position);
		hidden = false;
		Singleton<HFPS_GameManager>.Instance.IsPlayerHidden(hidden, base.gameObject.GetComponent<HidableObject>());
		yield return new WaitForSeconds(10f);
		AudioSource.PlayClipAtPoint(close, base.transform.position);
		anim.Play(closeAnim);
		message.ChangeMessageNum(enter);
		openingHidingSpot = false;
	}
}
