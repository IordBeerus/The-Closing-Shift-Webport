using UnityEngine;
using UnityEngine.Events;

public class Dodomeki_Pool : MonoBehaviour
{
	private FlashlightAttackManager flashlight;

	private Dodomeki_Behavior master;

	private EnemyLookAtPlayer[] lookAtScript;

	public float hp = 100f;

	private bool defeated;

	public float extinguishSpd = 0.02f;

	public UnityEvent OnDefeat;

	public Material freezeBodyMat;

	public Material freezeEyesMat;

	public Color freezeClr;

	public Color freezeEmissionClr;

	public Transform lookOnFreeze;

	private float time;

	private void Start()
	{
		flashlight = FlashlightAttackManager.Instance;
		master = GetComponent<Dodomeki_Behavior>();
		freezeBodyMat.color = Color.white;
		freezeEyesMat.color = Color.white;
		freezeBodyMat.SetColor("_EmissionColor", Color.black);
		freezeEyesMat.SetColor("_EmissionColor", Color.black);
		lookAtScript = GetComponentsInChildren<EnemyLookAtPlayer>();
		master.anim.SetFloat("RunningSteps", 0.5f);
	}

	private void Update()
	{
		if (defeated)
		{
			Quaternion rotation = Quaternion.LookRotation(lookOnFreeze.position - base.transform.position);
			base.transform.rotation = rotation;
		}
		else
		{
			if (!(flashlight.affectedObject == base.gameObject) || !(flashlight.curWeapon.name == "FireExtinguisher"))
			{
				return;
			}
			hp -= Time.deltaTime * extinguishSpd;
			freezeBodyMat.color = Color.Lerp(Color.white, freezeClr, Time.deltaTime * extinguishSpd * 15f);
			freezeEyesMat.color = Color.Lerp(Color.white, freezeClr, Time.deltaTime * extinguishSpd * 15f);
			time += 0.0005f;
			freezeBodyMat.SetColor("_EmissionColor", Color.Lerp(Color.black, freezeEmissionClr, (100f - hp) * 0.01f));
			freezeEyesMat.SetColor("_EmissionColor", Color.Lerp(Color.black, freezeEmissionClr, (100f - hp) * 0.01f));
			if (hp <= 0f)
			{
				OnDefeat.Invoke();
				master.dead = true;
				for (int i = 0; i < lookAtScript.Length; i++)
				{
					lookAtScript[i].dontFacePlayer = true;
				}
				defeated = true;
			}
		}
	}
}
