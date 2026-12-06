using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class InteractMessage : MonoBehaviour
{
	public int messageNum;

	public List<InteractMessage_Set> Messages;

	private Text UIText;

	private int textNum;

	private bool disableHover;

	private bool on;

	private bool readAll;

	private int lineNum;

	private int messageIndex;

	private string[] locList;

	private InteractManager intManager;

	private AM_Inventory inventory;

	private void Start()
	{
		InitLocalization();
		intManager = InteractManager.Instance;
		inventory = AM_Inventory.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
	}

	private void InitLocalization()
	{
		Localize component = base.transform.GetComponent<Localize>();
		if (!(component == null) && (Messages.Count != 1 || !(Messages[0].hover == "...") || Messages[0].messages.Count != 0))
		{
			string mTranslation = component.mTranslation;
			locList = mTranslation.Split('\n');
			LocalizationUpdate();
		}
	}

	private void LocalizationUpdate()
	{
		messageIndex = 0;
		lineNum = 0;
		for (int i = 0; i < locList.Length; i++)
		{
			if (lineNum - 1 == Messages[messageIndex].messages.Count)
			{
				lineNum = 0;
				messageIndex++;
			}
			if (lineNum == 0)
			{
				if (Messages[messageIndex].hover != "")
				{
					Messages[messageIndex].hover = locList[i];
				}
				else
				{
					Messages[messageIndex].messages[lineNum] = locList[i];
				}
				lineNum++;
			}
			else
			{
				Messages[messageIndex].messages[lineNum - 1] = locList[i];
				lineNum++;
			}
		}
	}

	private void ShowMessage()
	{
		if (Messages[messageNum].showWithItemOnHand != "")
		{
			if ((bool)inventory.itemInHand && Messages[messageNum].showWithItemOnHand == inventory.itemInHand.name && Messages[messageNum].hover != "" && !disableHover && inventory.interactMessage.text == "")
			{
				inventory.interactMessage.text = Messages[messageNum].hover;
			}
		}
		else if (Messages[messageNum].showWithItemOnHand == "" && Messages[messageNum].hover != "" && !disableHover && inventory.interactMessage.text == "")
		{
			inventory.interactMessage.text = Messages[messageNum].hover;
		}
	}

	private void Update()
	{
		if (InteractManager.InteractingObject == base.gameObject)
		{
			on = true;
			ShowMessage();
			if (Input.GetKeyDown(InteractManager.interactKey))
			{
				if (textNum < Messages[messageNum].messages.Count)
				{
					disableHover = true;
					inventory.interactMessage.text = Messages[messageNum].messages[textNum];
					textNum++;
				}
				else
				{
					if (Messages[messageNum].endEvent != null)
					{
						Messages[messageNum].endEvent?.Invoke();
					}
					textNum = 0;
					if (textNum < Messages[messageNum].messages.Count)
					{
						disableHover = true;
					}
					if (Messages[messageNum].messages.Count > 0)
					{
						inventory.interactMessage.text = Messages[messageNum].messages[textNum];
					}
				}
			}
		}
		else if (on)
		{
			on = false;
			textNum = 0;
			disableHover = false;
			inventory.interactMessage.text = "";
		}
		if (textNum == Messages[messageNum].messages.Count - 1)
		{
			readAll = true;
		}
	}

	private void OnDisable()
	{
		on = false;
		textNum = 0;
		disableHover = false;
		if (inventory != null)
		{
			inventory.interactMessage.text = "";
		}
	}

	public void ChangeMessageNum(int num)
	{
		messageNum = num;
	}
}
