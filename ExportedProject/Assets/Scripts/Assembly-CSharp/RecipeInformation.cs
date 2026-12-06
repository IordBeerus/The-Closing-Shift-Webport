using System;
using System.Collections.Generic;
using IngredientsList;

[Serializable]
public class RecipeInformation
{
	public RecipeName recipeName;

	public List<IngredientsType> ingredients;
}
