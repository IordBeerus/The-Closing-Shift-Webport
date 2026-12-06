using System;
using System.Collections.Generic;
using I2.Loc;
using IngredientsList;
using UnityEngine;

public class TCS_CoffeeManager : MonoBehaviour
{
	public Localize ingredientLoc;

	public Localize recipeLoc;

	public List<IngredientInfo> ingredientInfos;

	[Header("Debug")]
	public string[] Ingres;

	public string[] IngresLoc;

	public string[] Recipes;

	public string[] RecipeLoc;

	public static TCS_CoffeeManager Instance;

	public TCS_RecipeIngredientsDatabase recipeDatabase;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		Ingres = Enum.GetNames(typeof(IngredientsType));
		Recipes = Enum.GetNames(typeof(RecipeName));
		IngresLoc = ingredientLoc.mTranslation.Split('\n');
		RecipeLoc = recipeLoc.mTranslation.Split('\n');
	}

	public string GetLocalizedIngredient(IngredientsType ingredient)
	{
		return IngresLoc[(int)ingredient];
	}

	public string GetLocalizedRecipe(RecipeName recipe)
	{
		return RecipeLoc[(int)recipe];
	}

	public List<IngredientsType> GetIngredients(RecipeName name)
	{
		for (int i = 0; i < recipeDatabase.recipe.Count; i++)
		{
			if (recipeDatabase.recipe[i].recipeName == name)
			{
				List<IngredientsType> list = new List<IngredientsType>();
				for (int j = 0; j < recipeDatabase.recipe[i].ingredients.Count; j++)
				{
					list.Add(recipeDatabase.recipe[i].ingredients[j]);
				}
				return list;
			}
		}
		return null;
	}
}
