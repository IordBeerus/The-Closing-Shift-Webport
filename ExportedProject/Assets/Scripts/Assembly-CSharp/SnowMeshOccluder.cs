using UnityEngine;

public class SnowMeshOccluder : SnowOccluderBase
{
	public override void Enable()
	{
		base.m_Renderer = GetComponent<MeshRenderer>();
		if (base.m_Renderer == null)
		{
			base.m_Renderer = GetComponent<SkinnedMeshRenderer>();
			if (base.m_Renderer == null)
			{
				Debug.LogWarningFormat("Renderer not added to the snow occlusion system, there is no MeshRenderer or SkinnedMeshRenderer on {0}.", base.gameObject.name);
			}
		}
	}

	public override void OnStart()
	{
		Enable();
	}
}
