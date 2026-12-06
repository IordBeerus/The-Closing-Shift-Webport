using UnityEngine;

public class Icons : MonoBehaviour
{
	public enum ClearType
	{
		None = 0,
		OnMouseDown = 1,
		OnMouseDownRepeat = 2,
		OnMouseOverRepeat = 3,
		OnMouseExitRepeat = 4
	}

	public Vector3 posOffset = new Vector3(0f, 0f, 0f);

	public Vector2 size = new Vector2(0.12f, 0.12f);

	public float appearDist = 3f;

	public bool dontFollowCam;

	public Vector3 rotOffset;

	public bool hideOnPickUp = true;

	private float playerDist;

	public ClearType clearType;

	public bool seeThroughWalls = true;

	[HideInInspector]
	public GameObject plane;

	private Transform cam;

	private Transform player;

	private PlayerController playerController;

	private Renderer planeRend;

	private InteractManager intManager;

	private Collider col;

	private float dist;

	private bool clear;

	private GameObject iconParent;

	private SP_Item item;

	private void Start()
	{
		player = Singleton<PlayerController>.Instance.transform;
		playerController = Singleton<PlayerController>.Instance;
		cam = Camera.main.transform;
		intManager = InteractManager.Instance;
		base.gameObject.layer = LayerMask.NameToLayer(intManager.InteractLayer);
		col = GetComponent<Collider>();
		item = GetComponent<SP_Item>();
	}

	private void Update()
	{
		if (item != null && !item.enabled)
		{
			DestroyIcon();
			return;
		}
		if (col == null)
		{
			col = GetComponent<Collider>();
		}
		if (iconParent != null)
		{
			iconParent.transform.position = col.bounds.center + posOffset;
		}
		if (col != null && player != null)
		{
			dist = Vector3.Distance(col.bounds.center, player.position);
		}
		Clear();
		if (!clear)
		{
			if (dist < appearDist && col.enabled)
			{
				if (dist < 1f && playerController.thirdPerson)
				{
					DestroyIcon();
				}
				else if (seeThroughWalls)
				{
					CreateIcon();
				}
				else if (!IsBlocked())
				{
					CreateIcon();
				}
				else
				{
					DestroyIcon();
				}
			}
			else
			{
				DestroyIcon();
			}
			if (plane != null && !dontFollowCam)
			{
				iconParent.transform.LookAt(cam.position);
			}
		}
		if (hideOnPickUp && base.gameObject.layer == 10)
		{
			DestroyIcon();
		}
		if (plane != null && iconParent != null)
		{
			playerDist = Vector3.Distance(col.bounds.center, player.transform.position);
			iconParent.transform.localScale = intManager.size * playerDist * Vector3.one;
		}
	}

	private void CreateIcon()
	{
		if (iconParent == null)
		{
			iconParent = new GameObject("IconParent");
			iconParent.transform.position = base.transform.position;
			iconParent.transform.position = col.bounds.center + posOffset;
			plane = IconCreator.CreatePlane(intManager.size, intManager.size, collider: false, intManager.iconMat);
			plane.transform.parent = iconParent.transform;
			plane.transform.localPosition = Vector3.zero;
			if (dontFollowCam)
			{
				plane.transform.localEulerAngles = rotOffset;
			}
			planeRend = plane.GetComponent<MeshRenderer>();
			plane.transform.localPosition = new Vector3(0f - intManager.size / 2f, 0f - intManager.size / 2f, 0f);
			if (!dontFollowCam)
			{
				plane.transform.localEulerAngles = Vector3.zero;
			}
			plane.layer = LayerMask.NameToLayer("Icon");
			if (plane.layer == -1)
			{
				Debug.LogError("Icons layer missing!");
			}
		}
	}

	private void Clear()
	{
		switch (clearType)
		{
		case ClearType.OnMouseDown:
			if (InteractManager.InteractingObject == base.gameObject && Input.GetKeyDown(InteractManager.interactKey))
			{
				DestroyIcon();
				clear = true;
			}
			break;
		case ClearType.OnMouseDownRepeat:
			if (InteractManager.InteractingObject == base.gameObject)
			{
				if (Input.GetKeyDown(InteractManager.interactKey) && !clear)
				{
					DestroyIcon();
					clear = true;
				}
			}
			else if (!Input.GetKeyDown(InteractManager.interactKey))
			{
				clear = false;
			}
			break;
		case ClearType.OnMouseOverRepeat:
			if (InteractManager.InteractingObject == base.gameObject)
			{
				DestroyIcon();
				clear = true;
			}
			else if (!Input.GetKeyDown(InteractManager.interactKey))
			{
				clear = false;
			}
			break;
		case ClearType.OnMouseExitRepeat:
			if (InteractManager.InteractingObject == base.gameObject)
			{
				clear = false;
				break;
			}
			DestroyIcon();
			clear = true;
			break;
		case ClearType.None:
			break;
		}
	}

	private bool IsBlocked()
	{
		Vector3 direction = player.transform.position - col.bounds.center;
		if (playerDist < appearDist)
		{
			if (Physics.Raycast(col.bounds.center, direction, playerDist, intManager.cullLayers))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private void DestroyIcon()
	{
		if (plane != null)
		{
			Object.Destroy(iconParent);
			planeRend = null;
		}
	}

	private void OnDisable()
	{
		if (plane != null)
		{
			plane.SetActive(value: false);
		}
	}

	private void OnEnable()
	{
		if (plane != null)
		{
			plane.SetActive(value: true);
		}
	}
}
