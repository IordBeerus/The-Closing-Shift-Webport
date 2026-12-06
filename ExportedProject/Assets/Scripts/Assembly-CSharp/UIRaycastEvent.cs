using UnityEngine;
using UnityEngine.EventSystems;

public class UIRaycastEvent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public bool pointerEnter;

	public void OnPointerEnter(PointerEventData eventData)
	{
		pointerEnter = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		pointerEnter = false;
	}
}
