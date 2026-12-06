using System.Collections.Generic;
using System.Linq;
using ThunderWire.Utility;
using UnityEngine;

public class FloatingIconManager : Singleton<FloatingIconManager>
{
	public class IconObjectPair
	{
		public GameObject FollowObject;

		public FloatingIcon Icon;

		public IconObjectPair(GameObject obj, FloatingIcon icon)
		{
			FollowObject = obj;
			Icon = icon;
		}
	}

	private HFPS_GameManager gameManager;

	[Header("Floating Icon Objects")]
	public List<GameObject> FloatingIcons = new List<GameObject>();

	public List<IconObjectPair> FloatingIconCache = new List<IconObjectPair>();

	[Header("Raycasting")]
	public LayerMask Layer;

	[Header("UI")]
	public GameObject FloatingIconPrefab;

	public Transform FloatingIconUI;

	[Header("Properties")]
	public float followSmooth = 8f;

	public float distanceShow = 3f;

	public float distanceKeep = 4.5f;

	public float distanceRemove = 6f;

	private GameObject Player;

	private GameObject Cam;

	private void Awake()
	{
		gameManager = GetComponent<HFPS_GameManager>();
		Player = gameManager.Player;
		Camera mainCamera = Tools.MainCamera();
		if (mainCamera != null)
		{
			Cam = mainCamera.gameObject;
		}
	}

	private void Update()
	{
		if (FloatingIcons.Count > 0)
		{
			foreach (GameObject floatingIcon in FloatingIcons)
			{
				if (Vector3.Distance(floatingIcon.transform.position, Player.transform.position) <= distanceShow && !ContainsFloatingIcon(floatingIcon) && IsObjectVisibleByCamera(floatingIcon))
				{
					AddFloatingIcon(floatingIcon);
				}
			}
		}
		if (FloatingIconCache.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < FloatingIconCache.Count; i++)
		{
			IconObjectPair iconObjectPair = FloatingIconCache[i];
			if (iconObjectPair.FollowObject == null)
			{
				Object.Destroy(iconObjectPair.Icon.gameObject);
				FloatingIconCache.RemoveAt(i);
				break;
			}
			if ((bool)iconObjectPair.FollowObject.GetComponent<Renderer>() && !iconObjectPair.FollowObject.GetComponent<Renderer>().enabled)
			{
				Object.Destroy(iconObjectPair.Icon.gameObject);
				FloatingIconCache.RemoveAt(i);
				break;
			}
			if (Vector3.Distance(iconObjectPair.FollowObject.transform.position, Player.transform.position) <= distanceKeep && IsObjectVisibleByCamera(iconObjectPair.FollowObject))
			{
				iconObjectPair.Icon.OutOfDIstance(isOut: false);
			}
			else
			{
				iconObjectPair.Icon.OutOfDIstance(isOut: true);
			}
			if (Vector3.Distance(iconObjectPair.FollowObject.transform.position, Player.transform.position) >= distanceRemove)
			{
				Object.Destroy(iconObjectPair.Icon.gameObject);
				FloatingIconCache.RemoveAt(i);
			}
			if ((bool)iconObjectPair.FollowObject.GetComponent<InteractiveItem>())
			{
				if (iconObjectPair.FollowObject.GetComponent<InteractiveItem>().floatingIconEnabled && !gameManager.isCamLocked)
				{
					iconObjectPair.Icon.SetIconVisible(state: true);
				}
				else
				{
					iconObjectPair.Icon.SetIconVisible(state: false);
				}
			}
		}
	}

	private void AddFloatingIcon(GameObject FollowObject)
	{
		Vector3 position = Camera.main.WorldToScreenPoint(FollowObject.transform.position);
		GameObject gameObject = Object.Instantiate(FloatingIconPrefab, position, Quaternion.identity, FloatingIconUI);
		gameObject.GetComponent<FloatingIcon>().FollowObject = FollowObject;
		gameObject.transform.position = new Vector2(-20f, -20f);
		FloatingIconCache.Add(new IconObjectPair(FollowObject, gameObject.GetComponent<FloatingIcon>()));
	}

	private bool IsObjectVisibleByCamera(GameObject FollowObject)
	{
		if (Physics.Linecast(Cam.transform.position, FollowObject.transform.position, out var hitInfo, Layer) && hitInfo.collider.gameObject == FollowObject && FollowObject.GetComponent<Renderer>().isVisible)
		{
			return true;
		}
		return false;
	}

	public bool ContainsFloatingIcon(GameObject FollowObject)
	{
		return FloatingIconCache.Any((IconObjectPair icon) => icon.FollowObject == FollowObject);
	}

	public IconObjectPair GetIcon(GameObject FollowObject)
	{
		return FloatingIconCache.SingleOrDefault((IconObjectPair icon) => icon.FollowObject == FollowObject);
	}

	public void SetIconVisible(GameObject FollowObject, bool state)
	{
		FloatingIconCache.SingleOrDefault((IconObjectPair icon) => icon.FollowObject == FollowObject).Icon.SetIconVisible(state);
	}

	public void SetAllIconsVisible(bool state)
	{
		if (FloatingIconCache.Count <= 0)
		{
			return;
		}
		foreach (IconObjectPair item in FloatingIconCache)
		{
			item.Icon.SetIconVisible(state);
		}
	}
}
