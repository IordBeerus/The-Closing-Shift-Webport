using UnityEngine;

public class CameraBloodEffect : MonoBehaviour
{
	private Material material;

	public Texture2D bloodTexture;

	public Texture2D bloodNormalMap;

	[Range(0f, 1f)]
	public float bloodAmount;

	[Range(0f, 1f)]
	public float distortion = 1f;

	[SerializeField]
	public Shader bloodShader;

	private void OnRenderImage(RenderTexture source, RenderTexture dest)
	{
		if (bloodShader == null)
		{
			return;
		}
		if (material == null)
		{
			material = new Material(bloodShader);
		}
		if (!(material == null))
		{
			if (bloodTexture != null)
			{
				material.SetTexture("_BloodTex", bloodTexture);
			}
			if (bloodNormalMap != null)
			{
				material.SetTexture("_BloodBump", bloodNormalMap);
			}
			material.SetFloat("_Distortion", distortion);
			material.SetFloat("_BloodAmount", bloodAmount);
			Graphics.Blit(source, dest, material);
		}
	}
}
