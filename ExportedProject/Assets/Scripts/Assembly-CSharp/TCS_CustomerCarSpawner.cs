using System;
using System.Collections;
using System.Collections.Generic;
using CarWaypointTypeList;
using UnityEngine;
using UnityEngine.AI;

public class TCS_CustomerCarSpawner : MonoBehaviour
{
	[Header("Points")]
	public List<Transform> carSpawnPts;

	public List<Transform> carParkPts;

	[Space]
	public List<GameObject> CarPrefabs;

	[Header("Customer Debug")]
	public List<TCS_Customer_Queue> customerQueue;

	public int currentCustomerNum;

	public static TCS_CustomerCarSpawner Instance;

	public int CurrentParkingSpot;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		UnityEngine.Random.InitState(DateTime.Now.Millisecond);
	}

	public void NewQueue(List<TCS_Customer_Queue> newQueue)
	{
		customerQueue = newQueue;
		currentCustomerNum = 0;
		SpawnCar(customerQueue[0].customer);
	}

	private void SpawnCustomer(TCS_CustomerCar car)
	{
		if (!(customerQueue[currentCustomerNum].customer == null))
		{
			CB_Customer customer = customerQueue[currentCustomerNum].customer;
			ToggleCustomers(tog: true, customer);
			Transform child = car.carWaypoints[car.currentWP].wp.GetChild(0);
			customer.transform.position = child.position;
			customer.waypoints.Add(new CB_Customer_Waypoints());
			customer.waypoints[customer.waypoints.Count - 1].waypoint = child;
			customer.dele_FinishEverythingPassCustomer = (CB_Customer.FinishEverythingPassCustomer)Delegate.Combine(customer.dele_FinishEverythingPassCustomer, new CB_Customer.FinishEverythingPassCustomer(ExitParkingLot));
		}
	}

	private void ToggleCustomers(bool tog, CB_Customer customer)
	{
		customer.gameObject.SetActive(tog);
		TCS_Customer_Queue tCS_Customer_Queue = null;
		for (int i = 0; i < customerQueue.Count; i++)
		{
			if (customer == customerQueue[i].customer)
			{
				tCS_Customer_Queue = customerQueue[i];
			}
		}
		if (tCS_Customer_Queue.multiCustomers.Count > 0)
		{
			for (int j = 0; j < tCS_Customer_Queue.multiCustomers.Count; j++)
			{
				tCS_Customer_Queue.multiCustomers[j].SetActive(tog);
				tCS_Customer_Queue.multiCustomers[j].transform.position = customer.transform.position;
			}
		}
	}

	public void OnCarWaypointReach(TCS_CustomerCar car)
	{
		car.carWaypoints[car.currentWP].OnReach?.Invoke();
		if (car.carWaypoints.Count - 1 == car.currentWP)
		{
			SpawnNextQueue(car);
		}
		else if (car.carWaypoints[car.currentWP].carWaypointType == CarWaypointType.Parking)
		{
			car.ParkCar();
			SpawnCustomer(car);
		}
		else if (car.carWaypoints[car.currentWP].carWaypointType == CarWaypointType.DriveThruStop)
		{
			car.CarStop();
		}
		else
		{
			CarMoveToNextWP(car);
		}
	}

	private void CarMoveToNextWP(TCS_CustomerCar car)
	{
		car.carAgent.enabled = true;
		car.carMoving = true;
		car.currentWP++;
		car.carAgent.SetDestination(car.carWaypoints[car.currentWP].wp.position);
	}

	public void CarMoveToNextWP(CB_Customer customer)
	{
		for (int i = 0; i < customerQueue.Count; i++)
		{
			if (customerQueue[i].customer == customer)
			{
				CarMoveToNextWP(customerQueue[i].setCar.GetComponent<TCS_CustomerCar>());
			}
		}
	}

	public void ExitParkingLot(CB_Customer customer)
	{
		StartCoroutine(DelayBeforeMoving(customer));
		CurrentParkingSpot--;
	}

	private IEnumerator DelayBeforeMoving(CB_Customer customer)
	{
		yield return new WaitForSeconds(1f);
		ToggleCustomers(tog: false, customer);
		yield return new WaitForSeconds(1f);
		for (int i = 0; i < customerQueue.Count; i++)
		{
			if (customerQueue[i].customer == customer)
			{
				TCS_CustomerCar component = customerQueue[i].setCar.GetComponent<TCS_CustomerCar>();
				component.carAgent.enabled = true;
				component.currentWP++;
				component.carAgent.SetDestination(component.carWaypoints[component.currentWP].wp.position);
				component.carMoving = true;
			}
		}
	}

	[HideInInspector]
	public void SpawnCar(CB_Customer passenger)
	{
		if (customerQueue[currentCustomerNum].setCar == null)
		{
			customerQueue[currentCustomerNum].setCar = UnityEngine.Object.Instantiate(CarPrefabs[UnityEngine.Random.Range(0, CarPrefabs.Count)]);
		}
		else
		{
			customerQueue[currentCustomerNum].setCar = UnityEngine.Object.Instantiate(customerQueue[currentCustomerNum].setCar);
		}
		customerQueue[currentCustomerNum].setCar.transform.position = carSpawnPts[UnityEngine.Random.Range(0, carSpawnPts.Count)].position;
		TCS_CustomerCar tCS_CustomerCar = customerQueue[currentCustomerNum].setCar.AddComponent<TCS_CustomerCar>();
		tCS_CustomerCar.carAgent = customerQueue[currentCustomerNum].setCar.AddComponent<NavMeshAgent>();
		tCS_CustomerCar.passenger = passenger;
		tCS_CustomerCar.carWaypoints = customerQueue[currentCustomerNum].carWPs;
		tCS_CustomerCar.carAgent.SetDestination(tCS_CustomerCar.carWaypoints[tCS_CustomerCar.currentWP].wp.position);
		tCS_CustomerCar.haltOnComplete = customerQueue[currentCustomerNum].halt;
		for (int i = 0; i < tCS_CustomerCar.carWaypoints.Count; i++)
		{
			if (tCS_CustomerCar.carWaypoints[i].carWaypointType == CarWaypointType.Parking)
			{
				tCS_CustomerCar.carWaypoints[i].wp = carParkPts[CurrentParkingSpot];
				CurrentParkingSpot++;
			}
		}
		if (customerQueue[currentCustomerNum].driveThru)
		{
			passenger.gameObject.SetActive(value: true);
			Transform parent = tCS_CustomerCar.transform.Find("DrivePos");
			passenger.transform.SetParent(parent);
			passenger.transform.localPosition = Vector3.zero;
			passenger.transform.localRotation = Quaternion.identity;
			passenger.GetComponent<Animator>().Play("Driving");
		}
	}

	private void SpawnNextQueue(TCS_CustomerCar car)
	{
		UnityEngine.Object.Destroy(car.gameObject);
		customerQueue[currentCustomerNum].onComplete.Invoke();
		if (currentCustomerNum != customerQueue.Count - 1 && (!(car.passenger != null) || !car.haltOnComplete))
		{
			currentCustomerNum++;
			SpawnCar(customerQueue[currentCustomerNum].customer);
		}
	}

	public void QueueRelaunch()
	{
		currentCustomerNum++;
		SpawnCar(customerQueue[currentCustomerNum].customer);
	}
}
