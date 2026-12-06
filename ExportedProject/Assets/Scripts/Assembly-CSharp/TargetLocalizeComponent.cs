using I2.Loc;
using UnityEngine;

public class TargetLocalizeComponent : MonoBehaviour
{
	public VOSubtitle voSubTarget;

	public Localize locGO;

	private void Start()
	{
		locGO = GetComponent<Localize>();
		voSubTarget.Lines[0].line = locGO.mTranslation;
		voSubTarget.Lines[1].line = "...............";
	}
}
