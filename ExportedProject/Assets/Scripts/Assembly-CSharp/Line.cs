using System;
using UnityEngine;

[Serializable]
public class Line
{
	public float breakDur;

	[TextArea(1, 3)]
	public string line;

	public Coroutine timeCo;
}
