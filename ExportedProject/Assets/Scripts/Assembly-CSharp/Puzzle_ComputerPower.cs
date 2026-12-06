using UnityEngine;

public class Puzzle_ComputerPower : MonoBehaviour
{
	public bool correctOne;

	public Material normalMat;

	public Material emissionMat;

	public int groupNum;

	private Renderer mesh;

	private bool on;

	private Puzzle_Computer master;

	private void Start()
	{
		mesh = GetComponent<Renderer>();
		master = Puzzle_Computer.Instance;
	}

	public void ComputerOn()
	{
		on = !on;
		Material[] materials = mesh.materials;
		if (!on)
		{
			materials[1] = normalMat;
		}
		else
		{
			materials[1] = emissionMat;
		}
		mesh.materials = materials;
		if (correctOne)
		{
			if (on)
			{
				master.AddOne(groupNum);
			}
			else
			{
				master.RemoveOne(groupNum);
			}
		}
		else if (!on)
		{
			master.AddOne(groupNum);
		}
		else
		{
			master.RemoveOne(groupNum);
		}
	}
}
