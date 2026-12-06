using System.Collections;
using ChillasArtGames.ScriptActivation;
using UnityEngine;
using UnityEngine.Events;

public class ActivateCutscene : MonoBehaviour
{
	public ActivationType activationType;

	[Header("Fades")]
	public bool fadeOnStart = true;

	public bool fadeInOnStart;

	public bool fadeOnEnd = true;

	public bool unlockPlayer = true;

	public bool ActivateOnLoad;

	[Space]
	public GameObject cutScenePar;

	public Transform CSCamPos;

	public UnityEvent OnActivate;

	public UnityEvent OnFinish;

	private AM_Inventory inventory;

	private CutsceneManager manager;

	private HFPS_GameManager gameManager;

	private FadePanel fadePanel;

	private bool activated;

	private bool activatedCS;

	private bool completed;

	private bool loaded;

	private void Save()
	{
		ES3.Save(GetUniqueId() + "CutsceneActivation", value: true, SaveSystemManager.Instance.TempFile);
	}

	private string GetUniqueId()
	{
		return base.transform.position.x.ToString() + base.transform.position.y + base.transform.position.z + base.transform.name;
	}

	private void Load()
	{
		if (ActivateOnLoad && ES3.KeyExists(GetUniqueId() + "CutsceneActivation", SaveSystemManager.Instance.TempFile))
		{
			completed = true;
		}
		loaded = true;
	}

	private void Start()
	{
		if (cutScenePar.activeSelf)
		{
			cutScenePar.SetActive(value: false);
		}
		gameManager = Singleton<HFPS_GameManager>.Instance;
		fadePanel = FadePanel.Instance;
		manager = CutsceneManager.Instance;
		inventory = AM_Inventory.Instance;
		Load();
	}

	private void OnDisable()
	{
		if (activationType == ActivationType.Disable)
		{
			Activate();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (activationType == ActivationType.Trigger && other.CompareTag("Player"))
		{
			Activate();
		}
	}

	private void Update()
	{
		ActivationMethods();
		if (activated)
		{
			manager.playerCamCSPivot.position = CSCamPos.position;
			manager.playerCamCSPivot.rotation = CSCamPos.rotation;
		}
	}

	private void ActivationMethods()
	{
		if (activatedCS || completed)
		{
			return;
		}
		if (activationType == ActivationType.Start)
		{
			Activate();
		}
		if (InteractManager.InteractingObject == base.gameObject)
		{
			if (activationType == ActivationType.MouseOver)
			{
				Activate();
			}
			if (activationType == ActivationType.Interact && Input.GetKeyDown(InteractManager.interactKey))
			{
				Activate();
			}
		}
	}

	public void FinishCutscene()
	{
		completed = true;
		StartCoroutine(WaitForFadeBeforeCamSwitch(csCamEnable: false));
	}

	public void Activate()
	{
		if (base.gameObject.activeSelf)
		{
			activatedCS = true;
			if (loaded && !completed)
			{
				Save();
				Singleton<HFPS_GameManager>.Instance.isPlayerInCutscene = true;
				gameManager.LockPlayerControls(Controller: false);
				StartCoroutine(WaitForFadeBeforeCamSwitch(csCamEnable: true));
			}
		}
	}

	private IEnumerator WaitForFadeBeforeCamSwitch(bool csCamEnable)
	{
		if (csCamEnable && fadeOnStart)
		{
			fadePanel.panelAnim.Play("FadeOut2Sec");
			yield return new WaitForSeconds(2f);
			OnActivate.Invoke();
		}
		else if (!csCamEnable && fadeOnEnd)
		{
			fadePanel.panelAnim.Play("FadeOut2Sec");
			yield return new WaitForSeconds(2f);
		}
		else
		{
			yield return new WaitForSeconds(0f);
			OnActivate.Invoke();
		}
		if (fadeInOnStart)
		{
			fadePanel.panelAnim.Play("FadeIn");
		}
		if (csCamEnable)
		{
			activated = true;
			manager.letterbox.enabled = true;
			cutScenePar.SetActive(value: true);
			inventory.UnequipItem();
			yield break;
		}
		activated = false;
		manager.playerCamCSPivot.localPosition = Vector3.zero;
		manager.playerCamCSPivot.localRotation = Quaternion.identity;
		manager.letterbox.enabled = false;
		OnFinish.Invoke();
		Singleton<HFPS_GameManager>.Instance.isPlayerInCutscene = false;
		if (unlockPlayer)
		{
			gameManager.LockPlayerControls(Controller: true, Interact: true, CursorVisible: false);
		}
	}
}
