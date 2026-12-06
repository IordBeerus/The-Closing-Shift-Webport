using System.Collections.Generic;
using UnityEngine;

public class Hanako_BossMode_RestroomStalls_Manager : MonoBehaviour
{
	public static Hanako_BossMode_RestroomStalls_Manager Instance;

	public List<Hanako_BossMode_RestroomStalls> hanakoStalls;

	public Hanako_BossMode hanakoBoss;

	private void Awake()
	{
		Instance = this;
	}

	public void ActivateAllStalls()
	{
		for (int i = 0; i < hanakoStalls.Count; i++)
		{
			hanakoStalls[i].ActivateStall();
		}
	}

	public void DeactivateAllStalls()
	{
		for (int i = 0; i < hanakoStalls.Count; i++)
		{
			hanakoStalls[i].DeactivateStall();
		}
	}
}
