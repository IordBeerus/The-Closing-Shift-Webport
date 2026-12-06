using IngredientsList;
using UnityEngine;

public class TCS_Pastry : MonoBehaviour
{
	public PastryType content;

	public bool isBag;

	[HideInInspector]
	public AM_Item item;

	private bool localized;

	private TCS_PastryManager manager;

	private void Start()
	{
		item = GetComponent<AM_Item>();
		manager = TCS_PastryManager.Instance;
		if (!localized || !isBag)
		{
			localized = true;
			item.description = manager.GetLocalizedIngredient(content);
		}
	}
}
