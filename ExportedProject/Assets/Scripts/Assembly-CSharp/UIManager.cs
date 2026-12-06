using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	public static UIManager Instance;

	public Image xHair;

	public Image interactXHair;

	public CanvasGroup SceneLoading;

	public Text VOSubtitle;

	public GameObject VOSubBG;

	private HFPS_GameManager gameManager;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		gameManager = Singleton<HFPS_GameManager>.Instance;
	}

	private void Update()
	{
		if (gameManager != null)
		{
			if (gameManager.isCamLocked)
			{
				xHair.enabled = false;
			}
			else
			{
				xHair.enabled = true;
			}
		}
		if (VOSubtitle != null)
		{
			if (VOSubtitle.text == "")
			{
				VOSubBG.SetActive(value: false);
			}
			else
			{
				VOSubBG.SetActive(value: true);
			}
		}
		if (InteractManager.InteractingObject != null)
		{
			if (InteractManager.InteractingObject.layer == 16)
			{
				if (interactXHair != null)
				{
					interactXHair.gameObject.SetActive(value: true);
				}
			}
			else if (interactXHair != null)
			{
				interactXHair.gameObject.SetActive(value: false);
			}
		}
		else if (interactXHair != null)
		{
			interactXHair.gameObject.SetActive(value: false);
		}
	}
}
