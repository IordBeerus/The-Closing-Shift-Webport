using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "GameName/Inventory/Item")]
public class MC_ItemDatabase : ScriptableObject
{
	public List<AM_Item> item;
}
