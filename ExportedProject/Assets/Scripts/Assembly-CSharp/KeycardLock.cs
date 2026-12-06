using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;

public class KeycardLock : MonoBehaviour, ISaveable
{
	private Inventory inventory;

	private MeshRenderer textRenderer;

	[Header("Setup")]
	[Tooltip("Keycard Inventory ID")]
	public int keycardID;

	[Tooltip("Remove Keycard after access granted.")]
	public bool removeCard;

	public TextMesh resultText;

	[Header("Colors")]
	public Color NormalColor = Color.white;

	public Color GrantedColor = Color.green;

	public Color DeniedColor = Color.red;

	[Header("Text")]
	public string NormalText;

	public string GrantedText;

	public string DeniedText;

	[Header("Sounds")]
	public AudioClip accessGranted;

	public AudioClip accessDenied;

	public float volume = 1f;

	[Header("Events")]
	public UnityEvent OnAccessGranted;

	public UnityEvent OnAccessDenied;

	private bool granted;

	private bool denied;

	private void Start()
	{
		inventory = GameObject.Find("GAMEMANAGER").GetComponent<Inventory>();
		textRenderer = resultText.gameObject.GetComponent<MeshRenderer>();
		textRenderer.material.SetColor("_Color", NormalColor);
		resultText.text = NormalText;
	}

	public void UseObject()
	{
		if (denied || granted)
		{
			return;
		}
		if (inventory.CheckItemInventory(keycardID))
		{
			if ((bool)accessGranted)
			{
				AudioSource.PlayClipAtPoint(accessGranted, base.transform.position, volume);
			}
			textRenderer.material.SetColor("_Color", GrantedColor);
			resultText.text = GrantedText;
			OnAccessGranted.Invoke();
			if (removeCard)
			{
				inventory.RemoveItem(keycardID);
			}
			granted = true;
			denied = false;
		}
		else
		{
			if ((bool)accessDenied)
			{
				AudioSource.PlayClipAtPoint(accessDenied, base.transform.position, volume);
			}
			textRenderer.material.SetColor("_Color", DeniedColor);
			resultText.text = DeniedText;
			OnAccessDenied.Invoke();
			StartCoroutine(AccessDenied());
			denied = true;
		}
	}

	private IEnumerator AccessDenied()
	{
		yield return new WaitForSeconds(2f);
		textRenderer.material.SetColor("_Color", NormalColor);
		resultText.text = NormalText;
		denied = false;
	}

	public Dictionary<string, object> OnSave()
	{
		return new Dictionary<string, object> { { "granted", granted } };
	}

	public void OnLoad(JToken token)
	{
		granted = (bool)token["granted"];
		if (granted)
		{
			textRenderer.material.SetColor("_Color", GrantedColor);
			resultText.text = GrantedText;
			OnAccessGranted.Invoke();
		}
	}
}
