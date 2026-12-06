using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class AnimatedTiledTexture : MonoBehaviour
{
	public int columns = 2;

	public int rows = 2;

	public float framesPerSecond = 10f;

	[Header("Look Rotation")]
	public bool lookAtPlayer = true;

	public bool faceRotation;

	private int index;

	private void OnEnable()
	{
		StartCoroutine(updateTiling());
		Vector2 value = new Vector2(1f / (float)columns, 1f / (float)rows);
		GetComponent<MeshRenderer>().sharedMaterial.SetTextureScale("_MainTex", value);
	}

	private IEnumerator updateTiling()
	{
		while (true)
		{
			index++;
			if (index >= rows * columns)
			{
				index = 0;
			}
			Vector2 value = new Vector2((float)index / (float)columns - (float)(index / columns), (float)(index / columns) / (float)rows);
			GetComponent<MeshRenderer>().sharedMaterial.SetTextureOffset("_MainTex", value);
			yield return new WaitForSeconds(1f / framesPerSecond);
		}
	}

	private void Update()
	{
		if (faceRotation && (bool)Camera.main)
		{
			base.transform.rotation = Quaternion.LookRotation(-Camera.main.transform.up, -Camera.main.transform.forward);
		}
	}
}
