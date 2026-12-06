using System;
using System.Collections.Generic;
using I2.Loc;
using ThunderWire.Helpers;
using UnityEngine;
using UnityEngine.UI;

public class InputController : Singleton<InputController>
{
	private ConfigHandler configHandler;

	private UICustomOptions Options;

	[Header("Main")]
	public InputScriptable inputMapper;

	public Transform inputsContent;

	public GameObject inputObject;

	[HideInInspector]
	public List<InputMap> InputsList = new List<InputMap>();

	[HideInInspector]
	public List<GameObject> InputGOList = new List<GameObject>();

	private bool rebind;

	private Text buttonText;

	private string inputName;

	private string defaultKey;

	private int index;

	public List<Localize> TextLocalization;

	private void Awake()
	{
		if ((bool)GetComponent<ConfigHandler>() && (bool)GetComponent<UICustomOptions>())
		{
			configHandler = GetComponent<ConfigHandler>();
			Options = GetComponent<UICustomOptions>();
		}
	}

	private void Start()
	{
		if (!GetComponent<ConfigHandler>() && !GetComponent<UICustomOptions>())
		{
			Debug.LogError("Input Error: Missing ConfigHandler or UICustomOptions script in " + base.gameObject.name);
			return;
		}
		if (!inputMapper)
		{
			Debug.LogError("Input Error: Input Mapper field cannot be null!");
			return;
		}
		if (!inputsContent && !inputObject)
		{
			Debug.LogError("Input Error: There are fields which cannot be empty! (inputsContent or inputObject)");
			return;
		}
		if (!configHandler.ContainsSection("Input"))
		{
			Debug.LogError("Input Error: There are no \"Input\" section in Config File!");
		}
		if (!configHandler.Error && configHandler.ContainsSection("Input"))
		{
			GenerateInputs(useDefault: false);
		}
		else
		{
			GenerateInputs(useDefault: true);
		}
	}

	public void GenerateInputs(bool useDefault)
	{
		if (configHandler.ContainsSection("Input") && configHandler.GetKeysSectionCount("Input") > inputMapper.inputMap.Count)
		{
			configHandler.RemoveSection("Input");
		}
		index = 0;
		foreach (InputScriptable.InputMaper item in inputMapper.inputMap)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(inputObject);
			Text component = gameObject.transform.GetChild(0).GetComponent<Text>();
			Button component2 = gameObject.transform.GetChild(1).GetComponent<Button>();
			string InputName = item.InputName;
			KeyCode keyCode = item.DefaultKey;
			gameObject.transform.SetParent(inputsContent);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.name = InputName;
			component.text = InputName.ToUpper();
			if (TextLocalization.Count > index)
			{
				component.text = TextLocalization[index].mTranslation;
				index++;
			}
			if (useDefault)
			{
				component2.transform.GetChild(0).GetComponent<Text>().text = keyCode.ToString();
				configHandler.Serialize("Input", InputName, keyCode.ToString());
			}
			else
			{
				KeyCode keyCode2 = KeyCode.None;
				if (configHandler.ContainsSectionKey("Input", InputName))
				{
					keyCode2 = Parser.Convert<KeyCode>(configHandler.Deserialize("Input", InputName));
				}
				if (inputMapper.RewriteConfig)
				{
					if (keyCode2 != keyCode)
					{
						configHandler.Serialize("Input", InputName, keyCode.ToString());
					}
					else
					{
						keyCode = keyCode2;
					}
				}
				else
				{
					keyCode = keyCode2;
				}
				component2.transform.GetChild(0).GetComponent<Text>().text = keyCode.ToString();
			}
			component2.onClick.AddListener(() =>
			{
				Rebind(InputName);
			});
			InputsList.Add(new InputMap(InputName, keyCode, component2));
			InputGOList.Add(gameObject);
		}
	}

	public void Rebind(string InputName)
	{
		foreach (InputMap inputs in InputsList)
		{
			if (InputName == inputs.Input && !rebind)
			{
				buttonText = inputs.InputButton.transform.GetChild(0).GetComponent<Text>();
				defaultKey = buttonText.text;
				buttonText.text = "Press Key";
				inputName = inputs.Input;
				rebind = true;
			}
			inputs.InputButton.interactable = false;
		}
		Options.ApplyButton.interactable = false;
		Options.BackButton.interactable = false;
	}

	private void Update()
	{
		foreach (KeyCode value in Enum.GetValues(typeof(KeyCode)))
		{
			if (!Input.GetKeyDown(value) || !rebind)
			{
				continue;
			}
			if (value != KeyCode.Escape)
			{
				if (value.ToString() == defaultKey)
				{
					buttonText.text = defaultKey;
					buttonText = null;
					inputName = null;
					rebind = false;
					Options.ApplyButton.interactable = true;
					Options.BackButton.interactable = true;
					foreach (InputMap inputs in InputsList)
					{
						inputs.InputButton.interactable = true;
					}
				}
				else
				{
					RebindKey(value.ToString());
				}
			}
			else
			{
				BackRewrite();
			}
		}
	}

	private void RebindKey(string kcode)
	{
		if (!ContainsKey(kcode))
		{
			buttonText.text = kcode;
			SerializeInput(inputName, kcode);
			UpdateInputs();
			buttonText = null;
			inputName = null;
			rebind = false;
			Options.ApplyButton.interactable = true;
			Options.BackButton.interactable = true;
			{
				foreach (InputMap inputs in InputsList)
				{
					inputs.InputButton.interactable = true;
				}
				return;
			}
		}
		Options.DuplicateInputGo.SetActive(value: true);
		Options.DuplicateInputGo.transform.GetChild(0).GetComponent<Text>().text = "[" + kcode + "]";
		Options.RewriteKeycode = kcode;
		rebind = false;
	}

	public void Rewrite(string RewriteKeycode)
	{
		foreach (InputMap inputs in InputsList)
		{
			Text component = inputs.InputButton.transform.GetChild(0).gameObject.GetComponent<Text>();
			if (component.text == RewriteKeycode)
			{
				component.text = "None";
				SerializeInput(inputs.Input, "None");
			}
			inputs.InputButton.interactable = true;
		}
		Options.ApplyButton.interactable = true;
		Options.BackButton.interactable = true;
		buttonText.text = RewriteKeycode;
		SerializeInput(inputName, RewriteKeycode);
		UpdateInputs();
		inputName = null;
	}

	public void BackRewrite()
	{
		buttonText.text = defaultKey;
		buttonText = null;
		inputName = null;
		rebind = false;
		Options.ApplyButton.interactable = true;
		Options.BackButton.interactable = true;
		foreach (InputMap inputs in InputsList)
		{
			inputs.InputButton.interactable = true;
		}
	}

	public void RefreshInputs()
	{
		UpdateInputs();
	}

	private void SerializeInput(string input, string button)
	{
		configHandler.Serialize("Input", input, button);
	}

	private void UpdateInputs()
	{
		foreach (InputMap inputs in InputsList)
		{
			string text = configHandler.Deserialize("Input", inputs.Input);
			if (inputs.Key.ToString() != text)
			{
				inputs.Key = Parser.Convert<KeyCode>(text);
			}
		}
	}

	public KeyCode GetInput(string InputName)
	{
		if (ContainsInput(InputName))
		{
			foreach (InputMap inputs in InputsList)
			{
				if (inputs.Input == InputName)
				{
					return inputs.Key;
				}
			}
		}
		return KeyCode.None;
	}

	public bool ContainsInput(string inputName)
	{
		foreach (InputMap inputs in InputsList)
		{
			if (inputs.Input == inputName)
			{
				return true;
			}
		}
		return false;
	}

	public bool ContainsKey(string Key)
	{
		foreach (InputMap inputs in InputsList)
		{
			if (inputs.Key.ToString() == Key)
			{
				return true;
			}
		}
		return false;
	}

	public int Count()
	{
		return InputsList.Count;
	}

	public bool HasInputs()
	{
		return InputsList.Count > 0;
	}
}
