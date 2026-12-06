using UnityEngine;
using UnityEngine.UI;

public class PatronCardMainMenuButton : MonoBehaviour
{
	private Button button;

	private PatronCardLoaderMainMenu manager;

	private Text text;

	private void Start()
	{
		button = GetComponent<Button>();
		button.onClick.AddListener(OnPress);
		manager = PatronCardLoaderMainMenu.Instance;
		text = GetComponentInChildren<Text>();
	}

	private void OnPress()
	{
		manager.PatronNameButtonPressed(button);
	}
}
