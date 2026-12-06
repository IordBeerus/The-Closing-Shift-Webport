using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Jorogumo_CocoonManager : MonoBehaviour
{
	public GameObject lightbulbGO;

	public int reqNum1 = 3;

	public int reqNum2 = 12;

	public int reqNum3 = 8;

	public UnityEvent OnDestroy;

	private int destroyedNum;

	[Header("On reqNum1")]
	public UnityEvent OnOne;

	[Header("On reqNum2")]
	public UnityEvent OnTwo;

	[Header("On reqNum3")]
	public UnityEvent OnComplete;

	public FollowAndEvent Eri;

	public FollowAndEvent Yume;

	private bool num1Complete;

	private bool num2Complete;

	private bool num3Complete;

	public static Jorogumo_CocoonManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	public void CocoonDestroyed(Transform fallenPos)
	{
		destroyedNum++;
		OnDestroy.Invoke();
		if (!num1Complete && destroyedNum >= reqNum1)
		{
			num1Complete = true;
			StartCoroutine(WaitToSpawn(fallenPos));
		}
		if (!num2Complete && destroyedNum >= reqNum2)
		{
			num2Complete = true;
			StartCoroutine(WaitToSpawn(fallenPos));
		}
		if (!num3Complete && destroyedNum >= reqNum3)
		{
			StartCoroutine(WaitBeforeComplete(fallenPos));
		}
	}

	private IEnumerator WaitBeforeComplete(Transform fallenPos)
	{
		num3Complete = true;
		yield return new WaitForSeconds(2f);
		OnComplete.Invoke();
		Eri.Warp(fallenPos);
		Yume.Warp(fallenPos);
	}

	private IEnumerator WaitToSpawn(Transform fallenPos)
	{
		yield return new WaitForSeconds(2f);
		GameObject obj = Object.Instantiate(lightbulbGO);
		obj.name = lightbulbGO.name;
		obj.transform.position = fallenPos.position;
	}
}
