using System.Collections.Generic;
using UnityEngine;

public class BulletHole : MonoBehaviour
{
	public List<Material> BulletHoles = new List<Material>();

	private void Start()
	{
		GetComponent<MeshRenderer>().material = BulletHoles[Random.Range(0, BulletHoles.Count)];
	}
}
