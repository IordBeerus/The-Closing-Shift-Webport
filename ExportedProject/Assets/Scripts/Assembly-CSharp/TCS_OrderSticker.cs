using System.Collections.Generic;
using IngredientsList;
using UnityEngine;

public class TCS_OrderSticker : MonoBehaviour
{
	public OrderType orderType;

	public List<IngredientsType> ingredientList;

	public PastryType pastryType;

	private IngredientsType ingredientType;

	[Header("Debug")]
	public TCS_OrderStickerMachine parentMachine;

	public TCS_OrderCustomer orderingCustomer;

	public bool CheckPastryContent(TCS_Pastry pastryContent)
	{
		if (pastryContent == null)
		{
			Debug.LogError("pastry missing!");
		}
		if (pastryContent.content == pastryType)
		{
			Debug.Log("content was CORRECT");
			return true;
		}
		Debug.Log("content was WRONG");
		return false;
	}

	public bool CheckCupIngredients(TCS_Cup cupContent)
	{
		if (cupContent == null)
		{
			Debug.LogError("cupContent missing!");
		}
		if (ingredientList == null)
		{
			Debug.LogError("ingredientList missing!");
		}
		if (cupContent.ingreList.Count != ingredientList.Count)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < cupContent.ingreList.Count; i++)
		{
			for (int j = 0; j < ingredientList.Count; j++)
			{
				if (ingredientList[i] == cupContent.ingreList[j])
				{
					num++;
					break;
				}
			}
		}
		if (num == ingredientList.Count)
		{
			Debug.Log("Ingredients were CORRECT");
			return true;
		}
		Debug.Log("Ingredients were WRONG");
		Debug.Log(num + " were correct");
		return false;
	}

	public bool CheckIngredients(TCS_OrderSticker stickerContent)
	{
		if (stickerContent == null)
		{
			Debug.LogError("cupContent missing!");
		}
		if (ingredientList == null)
		{
			Debug.LogError("ingredientList missing!");
		}
		if (stickerContent.ingredientList.Count != ingredientList.Count)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < stickerContent.ingredientList.Count; i++)
		{
			for (int j = 0; j < ingredientList.Count; j++)
			{
				if (ingredientList[i] == stickerContent.ingredientList[j])
				{
					num++;
					break;
				}
			}
		}
		if (num == ingredientList.Count)
		{
			Debug.Log("Ingredients were CORRECT");
			return true;
		}
		Debug.Log("Ingredients were WRONG");
		Debug.Log(num + " were correct");
		return false;
	}
}
