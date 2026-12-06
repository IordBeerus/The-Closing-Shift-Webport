using System;
using I2.Loc;
using IngredientsList;
using UnityEngine;

public class TCS_PastryManager : MonoBehaviour
{
	private Localize loc;

	[Header("Debug")]
	public string[] Ingres;

	public string[] IngresLoc;

	public static TCS_PastryManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		Ingres = Enum.GetNames(typeof(PastryType));
		loc = GetComponent<Localize>();
		IngresLoc = loc.mTranslation.Split('\n');
	}

	public string GetLocalizedIngredient(PastryType pastryType)
	{
		return IngresLoc[(int)pastryType];
	}
}
