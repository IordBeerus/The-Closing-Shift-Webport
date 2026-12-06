using IngredientsList;
using UnityEngine;

public class TCS_Condiments : MonoBehaviour
{
	public enum CondimentType
	{
		OnStation = 0,
		InHand = 1
	}

	public bool OnInteract = true;

	public IngredientsType ingreAdd;

	public CondimentType condimentType;

	public ItemRequired itemPlacement;

	public AM_Item itemToEdit;

	private string localizedIngreAdd;

	private bool localized;

	private Animator anim;

	private void Start()
	{
		anim = GetComponent<Animator>();
	}

	private void LocalizeIngredients()
	{
		if (!localized)
		{
			int num = (int)ingreAdd;
			localizedIngreAdd = TCS_CoffeeManager.Instance.IngresLoc[num];
			localized = true;
		}
	}

	private void Update()
	{
		LocalizeIngredients();
		if (OnInteract && InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
		{
			Activation();
		}
	}

	public void Activation()
	{
		if (condimentType == CondimentType.OnStation)
		{
			for (int i = 0; i < itemPlacement.itemRequired.Count; i++)
			{
				if (itemPlacement.itemRequired[i].repickItem != null)
				{
					AM_Item repickItem = itemPlacement.itemRequired[i].repickItem;
					repickItem.description = repickItem.description + " + " + localizedIngreAdd;
					TCS_Cup component = itemPlacement.itemRequired[i].repickItem.gameObject.GetComponent<TCS_Cup>();
					if (component != null)
					{
						component.ingreList.Add(ingreAdd);
					}
					anim.Play("Activate");
				}
			}
		}
		else if (condimentType == CondimentType.InHand)
		{
			TCS_Cup component2 = itemToEdit.gameObject.GetComponent<TCS_Cup>();
			if (component2 != null)
			{
				component2.ingreList.Add(ingreAdd);
			}
			AM_Item aM_Item = itemToEdit;
			aM_Item.description = aM_Item.description + " + " + localizedIngreAdd;
		}
	}
}
