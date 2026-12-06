using UnityEngine;
using UnityEngine.Events;

public class FlashlightAttack : MonoBehaviour
{
	public GameObject hitParticle;

	public Collider attackTrigger;

	public Light spotlight;

	public AudioSource hitSound;

	public UnityEvent OnUse;

	public UnityEvent OnUnuse;

	public bool useBattery = true;

	[HideInInspector]
	public bool lightIn;

	private InputController input;

	private KeyCode UseKey;

	private FlashlightAttack_trigger trigger;

	private BatteryBar battery;

	[HideInInspector]
	public FlashlightAttackManager master;

	[HideInInspector]
	public Vector3 particlePos;

	private bool usable = true;

	private bool isUsing;

	private AM_Inventory inventory;

	[HideInInspector]
	public Collider col;

	private void Start()
	{
		col = GetComponent<Collider>();
		battery = BatteryBar.Instance;
		input = Singleton<InputController>.Instance;
		master = FlashlightAttackManager.Instance;
		inventory = AM_Inventory.Instance;
		trigger = attackTrigger.gameObject.GetComponentInChildren<FlashlightAttack_trigger>();
		if (trigger == null)
		{
			trigger = attackTrigger.gameObject.AddComponent<FlashlightAttack_trigger>();
			trigger.master = this;
		}
	}

	private void Update()
	{
		if (input.HasInputs())
		{
			UseKey = input.GetInput("Interact");
		}
		if (battery.bar.fillAmount <= 0f)
		{
			Unuse();
			usable = false;
		}
		else
		{
			usable = true;
		}
		if ((bool)inventory.itemInHand)
		{
			if (inventory.itemInHand.gameObject != base.gameObject)
			{
				Unuse();
			}
			else
			{
				master.curWeapon = this;
			}
		}
		if (lightIn)
		{
			if (!hitSound.isPlaying)
			{
				hitSound.Play();
			}
		}
		else if (hitSound.isPlaying)
		{
			hitSound.Stop();
		}
	}

	public void Use()
	{
		if (!isUsing && usable)
		{
			isUsing = true;
			trigger.gameObject.SetActive(value: true);
			if (useBattery)
			{
				battery.Deplete(0.05f);
			}
			OnUse.Invoke();
		}
	}

	public void Unuse()
	{
		if (isUsing)
		{
			Start();
			isUsing = false;
			trigger.gameObject.SetActive(value: false);
			master.affectedObject = null;
			master.curWeapon = null;
			if (useBattery)
			{
				battery.StopDeplete();
			}
			OnUnuse.Invoke();
		}
	}

	private void OnDisable()
	{
		Unuse();
	}
}
