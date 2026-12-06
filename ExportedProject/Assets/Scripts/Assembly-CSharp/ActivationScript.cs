using System.Collections;
using System.Collections.Generic;
using ChillasArtGames.ScriptActivation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ActivationScript : MonoBehaviour
{
	public bool completed;

	public bool activated;

	public bool toggleOn;

	public int currentIncreNum;

	[Header("Save file")]
	public bool activateOnLoad;

	public bool ignoreSaveData = true;

	[Space]
	[TextArea]
	public string Description;

	public ActivationType activationType;

	public Color gizmosColor = new Color(1f, 0f, 1f, 0.45f);

	[SerializeField]
	private bool repeatable;

	[SerializeField]
	private bool toggle;

	public UnityEvent OnOff;

	public UnityEvent OnActivation;

	[SerializeField]
	private AudioClip oneShotSound;

	[Space]
	public bool conditional;

	public float activationTimer;

	public bool loadCurrentIncreNum;

	public int numToActivate = 1;

	public bool incrementalEvent;

	public List<UnityEvent> increActivation;

	[Space]
	public bool extra;

	public bool rotObj;

	public Transform obj;

	public Transform moveObjTo;

	public bool inputActivation;

	public KeyCode extraInput;

	public bool debugMsgOnActivate;

	private void OnDrawGizmos()
	{
		if (activationType == ActivationType.Trigger)
		{
			Gizmos.color = gizmosColor;
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
		}
	}

	private void Start()
	{
		Load();
		if ((activationType == ActivationType.Interact || activationType == ActivationType.MouseOver || activationType == ActivationType.MouseOverThenExit) && base.gameObject.layer != LayerMask.NameToLayer("Ignore Raycast"))
		{
			base.gameObject.layer = LayerMask.NameToLayer(InteractManager.Instance.InteractLayer);
		}
	}

	private void Load()
	{
		if (ignoreSaveData)
		{
			return;
		}
		if (ES3.KeyExists(GetUniqueId() + "ActivationCompleted", SaveSystemManager.Instance.TempFile))
		{
			LoadData(SaveSystemManager.Instance.TempFile);
		}
		else if (ES3.KeyExists(GetUniqueId() + "ActivationCompleted", SaveSystemManager.Instance.CurrentFile))
		{
			LoadData(SaveSystemManager.Instance.CurrentFile);
		}
		if (loadCurrentIncreNum)
		{
			if (ES3.KeyExists(GetUniqueId() + "CurrentIncrementNumber", SaveSystemManager.Instance.TempFile))
			{
				currentIncreNum = ES3.Load<int>(GetUniqueId() + "CurrentIncrementNumber", SaveSystemManager.Instance.TempFile);
			}
			else if (ES3.KeyExists(GetUniqueId() + "CurrentIncrementNumber", SaveSystemManager.Instance.CurrentFile))
			{
				currentIncreNum = ES3.Load<int>(GetUniqueId() + "CurrentIncrementNumber", SaveSystemManager.Instance.CurrentFile);
			}
		}
	}

	private void LoadData(string filePath)
	{
		if (!toggle)
		{
			if (ES3.Load(GetUniqueId() + "ActivationCompleted", filePath, defaultValue: false))
			{
				if (activateOnLoad)
				{
					ActivationFromSave();
				}
				else
				{
					completed = true;
				}
			}
		}
		else if (ES3.Load(GetUniqueId() + "ActivationState", filePath, defaultValue: false) && activateOnLoad)
		{
			ActivationFromSave();
		}
	}

	private void Save()
	{
		ES3.Save(GetUniqueId() + "ActivationCompleted", completed, SaveSystemManager.Instance.TempFile);
		ES3.Save(GetUniqueId() + "ActivationState", activated, SaveSystemManager.Instance.TempFile);
	}

	private string GetUniqueId()
	{
		return base.transform.position.x.ToString() + base.transform.position.y + base.transform.position.z + base.transform.name + SceneManager.GetActiveScene().name;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		if (activationType == ActivationType.Disable)
		{
			PreActivation();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (activationType == ActivationType.Trigger && other.CompareTag("Player"))
		{
			PreActivation();
		}
	}

	private void Update()
	{
		if (activationType == ActivationType.Start && base.isActiveAndEnabled && base.gameObject.activeSelf)
		{
			PreActivation();
		}
		if (InteractManager.InteractingObject == base.gameObject)
		{
			if (activationType == ActivationType.MouseOver)
			{
				PreActivation();
			}
			if (activationType == ActivationType.Interact && Input.GetKeyDown(InteractManager.interactKey))
			{
				PreActivation();
			}
		}
		if (inputActivation && Input.GetKeyDown(extraInput))
		{
			PreActivation();
		}
	}

	private void OnExit()
	{
		if (activationType == ActivationType.MouseOverThenExit)
		{
			FireEvent();
		}
	}

	public void PreActivation()
	{
		if (base.gameObject.activeSelf && !completed)
		{
			if (activationTimer == 0f)
			{
				Activation(increment: true);
			}
			else
			{
				StartCoroutine(Timer());
			}
		}
	}

	private void ActivationFromSave()
	{
		if (!completed)
		{
			if (activationTimer == 0f)
			{
				Activation(increment: false);
			}
			else
			{
				StartCoroutine(Timer());
			}
		}
	}

	private void Activation(bool increment)
	{
		if (increment && numToActivate > 1)
		{
			if (currentIncreNum + 1 != numToActivate)
			{
				if (incrementalEvent)
				{
					increActivation[currentIncreNum].Invoke();
				}
				currentIncreNum++;
				ES3.Save(GetUniqueId() + "CurrentIncrementNumber", currentIncreNum, SaveSystemManager.Instance.TempFile);
				return;
			}
			if (currentIncreNum + 1 == numToActivate)
			{
				if (incrementalEvent)
				{
					increActivation[currentIncreNum].Invoke();
				}
				repeatable = false;
			}
		}
		PlaySound();
		if (!repeatable && !toggle)
		{
			completed = true;
		}
		if (!repeatable)
		{
			activated = !activated;
		}
		else
		{
			activated = true;
		}
		FireEvent();
		if (debugMsgOnActivate)
		{
			Debug.Log(base.transform.name + ": Activated");
		}
		Save();
	}

	private void FireEvent()
	{
		if (toggle)
		{
			if (toggleOn)
			{
				OnOff?.Invoke();
				toggleOn = false;
			}
			else
			{
				OnActivation?.Invoke();
				toggleOn = true;
				ApplyExtra();
			}
		}
		else
		{
			OnActivation?.Invoke();
			ApplyExtra();
		}
	}

	private void ApplyExtra()
	{
		if (!(moveObjTo != null) || !(obj != null))
		{
			return;
		}
		NavMeshAgent component = obj.GetComponent<NavMeshAgent>();
		if (component == null)
		{
			obj.position = moveObjTo.position;
			if (rotObj)
			{
				obj.rotation = moveObjTo.rotation;
			}
			return;
		}
		component.velocity = Vector3.zero;
		component.transform.position = moveObjTo.position;
		if (rotObj)
		{
			obj.rotation = moveObjTo.rotation;
		}
	}

	private IEnumerator Timer()
	{
		if (!repeatable)
		{
			completed = true;
		}
		yield return new WaitForSeconds(activationTimer);
		Activation(increment: true);
	}

	private void PlaySound()
	{
		if (oneShotSound != null)
		{
			AudioSource.PlayClipAtPoint(oneShotSound, base.transform.position);
		}
	}
}
