using System.Collections.Generic;

public class SnowRendererSystem
{
	private static SnowRendererSystem m_Instance;

	internal HashSet<SnowOccluderBase> m_ShapeOccluders = new HashSet<SnowOccluderBase>();

	internal HashSet<ForwardPassSnow> m_ForwardSnow = new HashSet<ForwardPassSnow>();

	public static SnowRendererSystem instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = new SnowRendererSystem();
			}
			return m_Instance;
		}
	}

	public void Add(SnowOccluderBase o)
	{
		Remove(o);
		m_ShapeOccluders.Add(o);
	}

	public void Remove(SnowOccluderBase o)
	{
		if (m_ShapeOccluders.Contains(o))
		{
			m_ShapeOccluders.Remove(o);
		}
	}

	public void Add(ForwardPassSnow o)
	{
		Remove(o);
		m_ForwardSnow.Add(o);
	}

	public void Remove(ForwardPassSnow o)
	{
		if (m_ForwardSnow.Contains(o))
		{
			m_ForwardSnow.Remove(o);
		}
	}
}
