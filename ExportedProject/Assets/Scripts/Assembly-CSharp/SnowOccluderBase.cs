using UnityEngine;

[ExecuteInEditMode]
public abstract class SnowOccluderBase : MonoBehaviour
{
	public enum Shape
	{
		MESH = 0,
		BOX = 1,
		SPHERE = 2
	}

	[Range(0f, 1f)]
	[SerializeField]
	private float _SnowAmount;

	[SerializeField]
	private Renderer _Renderer;

	[SerializeField]
	private Shape _Shape;

	[SerializeField]
	private float _Feather = 0.25f;

	[SerializeField]
	private float _Radius = 1f;

	[SerializeField]
	private Vector3 _FeatherScale;

	public float m_SnowAmount
	{
		get
		{
			return _SnowAmount;
		}
		set
		{
			if (value != _SnowAmount)
			{
				SnowRenderer.instance.MarkDirty();
			}
			_SnowAmount = value;
		}
	}

	public Renderer m_Renderer
	{
		get
		{
			return _Renderer;
		}
		set
		{
			if (value != _Renderer)
			{
				SnowRenderer.instance.MarkDirty();
			}
			_Renderer = value;
		}
	}

	public Shape m_Shape
	{
		get
		{
			return _Shape;
		}
		set
		{
			if ((_Shape == Shape.BOX || _Shape == Shape.SPHERE) && value == Shape.MESH)
			{
				Debug.LogWarning("Setting Mesh occluder to Box or Sphere overwrites the shared mesh with a primitive");
			}
			if (value != _Shape)
			{
				SnowRenderer.instance.MarkDirty();
			}
			_Shape = value;
			if (_Shape == Shape.BOX || _Shape == Shape.SPHERE)
			{
				GetComponent<MeshFilter>().sharedMesh = ((m_Shape == Shape.BOX) ? ProceduralPrimitives.occluderCube : ProceduralPrimitives.occluderSphere);
			}
		}
	}

	public float m_Feather
	{
		get
		{
			return _Feather;
		}
		set
		{
			if (value != _Feather)
			{
				SnowRenderer.instance.MarkDirty();
			}
			_Feather = value;
		}
	}

	public float m_Radius
	{
		get
		{
			return _Radius;
		}
		set
		{
			if (value != _Radius)
			{
				SnowRenderer.instance.MarkDirty();
			}
			_Radius = value;
		}
	}

	public Vector3 m_FeatherScale
	{
		get
		{
			return _FeatherScale;
		}
		set
		{
			if (value != _FeatherScale)
			{
				SnowRenderer.instance.MarkDirty();
			}
			_FeatherScale = value;
		}
	}

	public abstract void Enable();

	public abstract void OnStart();

	public void Start()
	{
		OnStart();
		SnowRendererSystem.instance.Add(this);
		if ((bool)SnowRenderer.instance)
		{
			SnowRenderer.instance.MarkDirty();
		}
	}

	public void OnEnable()
	{
		Enable();
		SnowRendererSystem.instance.Add(this);
		if ((bool)SnowRenderer.instance)
		{
			SnowRenderer.instance.MarkDirty();
		}
	}

	public void OnDisable()
	{
		SnowRendererSystem.instance.Remove(this);
		if ((bool)SnowRenderer.instance)
		{
			SnowRenderer.instance.MarkDirty();
		}
	}
}
