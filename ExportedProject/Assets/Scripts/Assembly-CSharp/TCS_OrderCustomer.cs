using System.Collections;
using System.Collections.Generic;
using IngredientsList;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CB_Customer))]
public class TCS_OrderCustomer : MonoBehaviour
{
	public enum CustomerType
	{
		Counter = 0,
		DriveThru = 1
	}

	public CustomerType customerType;

	public List<OrderQueue> OrderQueues;

	[Header("Debug")]
	public int orderCompleteNum;

	[Header("On Complete")]
	public bool startMoving = true;

	public UnityEvent OnComplete;

	private Animator anim;

	private PlayerController player;

	private TCS_PastryManager PastryManager;

	private TCS_CoffeeManager CoffeeManager;

	private TCS_ServingSystemsManager ServeManager;

	private bool localized;

	[HideInInspector]
	public CB_Customer customerMovement;

	private void Start()
	{
		anim = GetComponent<Animator>();
		player = Singleton<PlayerController>.Instance;
		PastryManager = TCS_PastryManager.Instance;
		CoffeeManager = TCS_CoffeeManager.Instance;
		customerMovement = GetComponent<CB_Customer>();
		ServeManager = TCS_ServingSystemsManager.Instance;
		GetIngredientsForRecipes();
	}

	private void GetIngredientsForRecipes()
	{
		for (int i = 0; i < OrderQueues.Count; i++)
		{
			if (OrderQueues[i].orderType != OrderType.Drink)
			{
				continue;
			}
			OrderQueues[i].Ingredient = CoffeeManager.GetIngredients(OrderQueues[i].recipeName);
			if (OrderQueues[i].extraIngredients.Count > 0)
			{
				for (int j = 0; j < OrderQueues[i].extraIngredients.Count; j++)
				{
					OrderQueues[i].Ingredient.Add(OrderQueues[i].extraIngredients[j]);
				}
			}
		}
	}

	private void Update()
	{
		LocalizeThis();
	}

	private void LocalizeThis()
	{
		if (localized)
		{
			return;
		}
		for (int i = 0; i < OrderQueues.Count; i++)
		{
			if (OrderQueues[i].orderType == OrderType.Drink)
			{
				OrderQueues[i].recipeDisplayName = CoffeeManager.GetLocalizedRecipe(OrderQueues[i].recipeName);
				if (OrderQueues[i].extraIngredients.Count > 0)
				{
					for (int j = 0; j < OrderQueues[i].extraIngredients.Count; j++)
					{
						OrderQueue orderQueue = OrderQueues[i];
						orderQueue.recipeDisplayName = orderQueue.recipeDisplayName + " + " + CoffeeManager.GetLocalizedIngredient(OrderQueues[i].extraIngredients[j]);
					}
				}
			}
			if (OrderQueues[i].orderType == OrderType.Pastry)
			{
				OrderQueues[i].pastryDisplayName = PastryManager.GetLocalizedIngredient(OrderQueues[i].Pastry);
			}
		}
		localized = true;
	}

	public void printOut()
	{
		if (customerType == CustomerType.Counter)
		{
			ServeManager.orderMachineCounter.QueuePrint(this);
		}
		else if (customerType == CustomerType.DriveThru)
		{
			ServeManager.orderMachineDriveThru.QueuePrint(this);
		}
	}

	public void CompleteOrder()
	{
		if (orderCompleteNum < OrderQueues.Count)
		{
			orderCompleteNum++;
			if (orderCompleteNum >= OrderQueues.Count)
			{
				StartCoroutine(WaitForAnimationToEnd());
			}
			else
			{
				PlayPickUpAnimation();
			}
		}
	}

	private void PlayPickUpAnimation()
	{
		anim.SetTrigger("PickUp");
		if (customerType == CustomerType.Counter)
		{
			Vector3 forward = player.transform.position - base.transform.position;
			forward.y = 0f;
			base.transform.rotation = Quaternion.LookRotation(forward);
		}
	}

	public bool CheckOrderAcceptPosition()
	{
		float num = 0f;
		if (customerType == CustomerType.Counter)
		{
			num = Vector3.Distance(ServeManager.orderMachineCounter.customerOrderAcceptPos.transform.position, base.transform.position);
		}
		else if (customerType == CustomerType.DriveThru)
		{
			num = Vector3.Distance(ServeManager.orderMachineDriveThru.customerOrderAcceptPos.transform.position, base.transform.position);
		}
		if (num < 1.5f)
		{
			return true;
		}
		Debug.Log("customer is too far to recieve order!");
		return false;
	}

	private IEnumerator WaitForAnimationToEnd()
	{
		PlayPickUpAnimation();
		yield return new WaitForSeconds(2f);
		if (startMoving)
		{
			customerMovement.StartMoving();
		}
		OnComplete.Invoke();
	}
}
