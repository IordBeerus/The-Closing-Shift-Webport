using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class TCS_Customer_Queue
{
	public CB_Customer customer;

	public List<GameObject> multiCustomers;

	[Header("Leave empty to send random car")]
	public GameObject setCar;

	public bool halt;

	public bool driveThru;

	public List<TCS_CarWaypoints> carWPs;

	public UnityEvent onComplete;
}
