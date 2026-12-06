using Colorful;
using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
	public static CutsceneManager Instance;

	[HideInInspector]
	public Letterbox letterbox;

	public Transform playerCamCSPivot;

	public CanvasGroup canvasGroup;

	public GameObject hidePlayerModel;

	private HFPS_GameManager gameManager;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (MouseLook.Instance != null && MouseLook.Instance.cmra != null)
		{
			letterbox = MouseLook.Instance.cmra.GetComponent<Letterbox>();
		}
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void Update()
	{
		if (gameManager == null || hidePlayerModel == null)
		{
			return;
		}
		if (gameManager.isPlayerInCutscene || gameManager.isPlayerLocked || gameManager.isCamLocked)
		{
			hidePlayerModel.SetActive(value: false);
		}
		else
		{
			hidePlayerModel.SetActive(value: true);
		}
	}
}
