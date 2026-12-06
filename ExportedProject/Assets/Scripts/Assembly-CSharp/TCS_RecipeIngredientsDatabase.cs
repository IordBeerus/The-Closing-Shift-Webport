using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Recipes", menuName = "TheClosingShift/Recipes")]
public class TCS_RecipeIngredientsDatabase : ScriptableObject
{
	public List<RecipeInformation> recipe;
}
