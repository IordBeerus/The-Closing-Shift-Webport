using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("BoneCracker Games/Shared Assets/Enter-Exit/BCG Enter Exit Script For UI Canvas")]
public class BCG_EnterExitCharacterUICanvas : MonoBehaviour
{
	public enum DisplayType
	{
		OnFoot = 0,
		InVehicle = 1
	}

	public delegate void onBCGPlayerCanvasSpawned(BCG_EnterExitCharacterUICanvas canvas);

	public DisplayType displayType;

	public GameObject UisInVehicle;

	public GameObject UisOnFoot;

	public static event onBCGPlayerCanvasSpawned OnBCGPlayerCanvasSpawned;

	private void OnEnable()
	{
		if (OnBCGPlayerCanvasSpawned != null)
		{
			OnBCGPlayerCanvasSpawned(this);
		}
	}

	private void Start()
	{
		if (RCC_Settings.Instance.controllerType == RCC_Settings.ControllerType.Mobile)
		{
			base.gameObject.SetActive(value: true);
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
		if (Object.FindObjectOfType<EventSystem>() == null)
		{
			GameObject obj = new GameObject("EventSystem");
			obj.AddComponent<EventSystem>();
			obj.AddComponent<StandaloneInputModule>();
		}
	}

	private void Update()
	{
		switch (displayType)
		{
		case DisplayType.InVehicle:
			if (!UisInVehicle.activeInHierarchy)
			{
				UisInVehicle.SetActive(value: true);
			}
			if (UisOnFoot.activeInHierarchy)
			{
				UisOnFoot.SetActive(value: false);
			}
			break;
		case DisplayType.OnFoot:
			if (UisInVehicle.activeInHierarchy)
			{
				UisInVehicle.SetActive(value: false);
			}
			if (!UisOnFoot.activeInHierarchy)
			{
				UisOnFoot.SetActive(value: true);
			}
			break;
		}
	}
}
