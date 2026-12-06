using UnityEngine;

public class TCS_SequenceSaves_indicator : MonoBehaviour
{
	private TCS_SequenceSaves master;

	private void Start()
	{
		master = TCS_SequenceSaves.Instance;
		master.SaveSequence(base.transform.name);
	}
}
