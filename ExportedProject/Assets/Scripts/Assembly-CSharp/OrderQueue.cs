using System;
using System.Collections.Generic;
using IngredientsList;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class OrderQueue
{
	public OrderType orderType;

	[Space]
	public RecipeName recipeName;

	public string recipeDisplayName;

	[HideInInspector]
	public List<IngredientsType> Ingredient = new List<IngredientsType>();

	public List<IngredientsType> extraIngredients = new List<IngredientsType>();

	[Space]
	public PastryType Pastry;

	public string pastryDisplayName;

	public UnityEvent OnStickerPickUp;
}
