using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ComponentItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public Image image;
    public Transform parentAfterDrag;
    public int id;
    public int piece_level;
    public int next_level;
    public string piece_prefab;

    //여기서 파츠에 대한 정보는 들고있는 상태로 진행
    private void Awake()
    {
        //Setting();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root.Find("UI_LobbyScene"));
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(parentAfterDrag);
        image.raycastTarget = true;
    }

    public void Setting(int number = 1)
    {
        var PieceSO = Managers.Data.piece_Table.GetPieceSO(number);
        id = PieceSO.id;
        piece_level = PieceSO.piece_level;
        next_level = PieceSO.piece_next_merge;
        piece_prefab = PieceSO.piece_prefab;
        image.sprite = Managers.Resource.Load<Sprite>(piece_prefab);
    }
}
