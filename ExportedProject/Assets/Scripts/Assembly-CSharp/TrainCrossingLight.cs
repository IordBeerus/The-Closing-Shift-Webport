using System.Collections;
using UnityEngine;

public class TrainCrossingLight : MonoBehaviour
{
	public float altTimer = 0.7f;

	public Texture texture1;

	public Texture texture2;

	public bool on;

	private Renderer rend;

	private Material mat;

	private Coroutine AltCo;

	private bool alternate;

	private void Start()
	{
		rend = GetComponent<Renderer>();
		mat = rend.material;
	}

	public void Activate()
	{
		on = true;
		mat.EnableKeyword("_EMISSION");
		mat.SetColor("_EmissionColor", Color.red);
	}

	private void Update()
	{
		if (on && AltCo == null)
		{
			AltCo = StartCoroutine(Alt());
		}
	}

	private IEnumerator Alt()
	{
		yield return new WaitForSeconds(altTimer);
		alternate = !alternate;
		if (alternate)
		{
			rend.material.SetTexture("_EmissionMap", texture1);
		}
		else
		{
			rend.material.SetTexture("_EmissionMap", texture2);
		}
		AltCo = null;
	}
}
