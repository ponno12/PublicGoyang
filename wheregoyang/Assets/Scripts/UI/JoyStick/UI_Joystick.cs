using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Joystick : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField]
    Image _background;

	[SerializeField]
	Image _handler;

	float _joystickRadius;
	Vector2 _touchPosition;
	Vector2 _moveDir;

    void Start()
    {
		_joystickRadius = _background.gameObject.GetComponent<RectTransform>().sizeDelta.y / 2;
	}

    // Update is called once per frame
    void Update()
    {
        
    }

	public void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
	{
		//Debug.Log("OnPointerClick");
	}

	public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
	{
		//Debug.Log("OnPointerDown");
		//_background.transform.position = eventData.position;
		//_handler.transform.position = eventData.position;
		_touchPosition = eventData.position;
	}

	public void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
	{
		//Debug.Log("OnPointerUp");
		//_handler.transform.position = _touchPosition;
		//_moveDir = Vector2.zero;

		//Managers.Game.MoveDir = _moveDir;
	}

	public void OnDrag(UnityEngine.EventSystems.PointerEventData eventData)
	{
		//Debug.Log("OnDrag");
		// 이전의 터치 데이터도 삽입시켜줘야하나?
		Vector2 touchDir = (eventData.position - _touchPosition);
		
		 float moveDist = Mathf.Min(touchDir.magnitude, _joystickRadius * 1.5f);
		_moveDir = touchDir.normalized;
		Vector2 newPosition = _touchPosition + _moveDir * moveDist;
		//_handler.transform.position = newPosition;

		// x값만 사용하면됨
		//Managers.Game.MoveDir = _moveDir;
		Managers.Game.MoveDistance = (_moveDir * moveDist/ 170).x;
		_touchPosition = eventData.position;
	}
}
