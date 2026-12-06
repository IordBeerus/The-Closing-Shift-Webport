using System.Collections.Generic;
using IngredientsList;
using UnityEngine;

public class TCS_Cup : MonoBehaviour
{
	public List<IngredientsType> ingreList;

	public TCS_Cup getIngreFrom;

	public void CompleteCup()
	{
		GetComponent<AM_Item>().description = getIngreFrom.GetComponent<AM_Item>().description;
		ingreList = getIngreFrom.ingreList;
		base.transform.parent = null;
		Object.Destroy(getIngreFrom.gameObject);
	}
}
