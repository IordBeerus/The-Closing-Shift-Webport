using UnityEngine;
using UnityEngine.EventSystems;

public class BCG_UIInteractionButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public void OnPointerClick(PointerEventData eventData)
	{
		if (BCG_EnterExitManager.Instance.activePlayer != null)
		{
			BCG_EnterExitManager.Instance.Interact();
		}
	}
}
