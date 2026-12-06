using Sirenix.OdinInspector;
using UnityEngine.Events;

public class Puzzle_Computer : SerializedMonoBehaviour
{
	public static Puzzle_Computer Instance;

	public int correctNum1;

	public int correctNum2;

	public int correctNum3;

	public int correctNum4;

	private bool correct1;

	private bool correct2;

	private bool correct3;

	private bool correct4;

	private int correctCnt1;

	private int correctCnt2;

	private int correctCnt3;

	private int correctCnt4;

	private int onNum;

	public UnityEvent OnComplete;

	private void Awake()
	{
		Instance = this;
	}

	public void RemoveOne(int grpNum)
	{
		if (grpNum == 1)
		{
			correctCnt1--;
		}
		if (grpNum == 2)
		{
			correctCnt2--;
		}
		if (grpNum == 3)
		{
			correctCnt3--;
		}
		if (grpNum == 4)
		{
			correctCnt4--;
		}
		onNum--;
		CheckIfCorrect();
	}

	public void AddOne(int grpNum)
	{
		if (grpNum == 1)
		{
			correctCnt1++;
		}
		if (grpNum == 2)
		{
			correctCnt2++;
		}
		if (grpNum == 3)
		{
			correctCnt3++;
		}
		if (grpNum == 4)
		{
			correctCnt4++;
		}
		onNum++;
		CheckIfCorrect();
	}

	public void CheckIfCorrect()
	{
		if (correctCnt1 == correctNum1)
		{
			correct1 = true;
		}
		else
		{
			correct1 = false;
		}
		if (correctCnt2 == correctNum2)
		{
			correct2 = true;
		}
		else
		{
			correct2 = false;
		}
		if (correctCnt3 == correctNum3)
		{
			correct3 = true;
		}
		else
		{
			correct3 = false;
		}
		if (correctCnt4 == correctNum4)
		{
			correct4 = true;
		}
		else
		{
			correct4 = false;
		}
		if (correct1 && correct2 && correct3 && correct4 && onNum == correctCnt1 + correctCnt2 + correctCnt3 + correctCnt4)
		{
			OnComplete.Invoke();
		}
	}
}
