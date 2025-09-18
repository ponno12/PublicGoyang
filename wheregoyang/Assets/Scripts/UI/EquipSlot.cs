using Data;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipSlot : MonoBehaviour, IDropHandler
{
    public Image image;
    [SerializeField]
    private int slotPartNum;
    public int id = 0;
    public int piece_level = 0;
    public string piece_prefab = "";
    // 해당하는 파츠 장착 를 여기서 넣어넣고 Drop되는 아이템에서 번호읽어서 매니저단에 구현
    public void OnDrop(PointerEventData eventData)
    {

        GameObject dropped = eventData.pointerDrag;
        ComponentItem componentItem = dropped.GetComponent<ComponentItem>();

        // 해당되는 파츠에 장착
        // 
        if (componentItem.piece_level <= piece_level)
            return;

        Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_slot_equip");
        // 해당하는 파츠 삭제되어함
        Slot a = componentItem.parentAfterDrag.gameObject.GetComponent<Slot>();

        Managers.Game.DeleteComponent(a.SlotIndex);
        Managers.Resource.Destroy(a.slotComponetItem.gameObject);
        MergeComponent mergeComponent = new MergeComponent();

        piece_level = componentItem.piece_level;
        id = componentItem.id;

        switch (slotPartNum)
        {
            case 1:
                mergeComponent.ID = componentItem.id;
                mergeComponent.ComponentLevel = componentItem.piece_level;
                mergeComponent.NextMerge = componentItem.next_level;
                mergeComponent.Prefab = componentItem.piece_prefab;
                Managers.Game._gameData.EquipCat.boxComponent = mergeComponent;
                break;
            case 2:
                mergeComponent.ID = componentItem.id;
                mergeComponent.ComponentLevel = componentItem.piece_level;
                mergeComponent.NextMerge = componentItem.next_level;
                mergeComponent.Prefab = componentItem.piece_prefab;
                Managers.Game._gameData.EquipCat.chokeComponent = mergeComponent;
                break;
            case 3:
                mergeComponent.ID = componentItem.id;
                mergeComponent.ComponentLevel = componentItem.piece_level;
                mergeComponent.NextMerge = componentItem.next_level;
                mergeComponent.Prefab = componentItem.piece_prefab;
                Managers.Game._gameData.EquipCat.flyComponent = mergeComponent;
                break;
            default:
                break;
        }

        if (Managers.Game.IsTutorial)
        {
            (Managers.UI.SceneUI as UI_LobbyScene).sequeceNext.Invoke(3);
        }

        Managers.Game.LobbyRefresh();
        Managers.UI.ShowPopup<UI_UpgradePopup>().Setting();
    }

    public void Setting()
    {

        if(image == null)
        {
            return;
        }
        PieceSO pieceSo;

        switch (slotPartNum)
        {
            case 1:
                if (Managers.Game._gameData.EquipCat.boxComponent == null)
                {
                    image.color = Color.clear;
                    return;
                }
                image.color = Color.white;


                pieceSo = Managers.Data.piece_Table.GetPieceSO(Managers.Game._gameData.EquipCat.boxComponent.ID);
                image.sprite = Managers.Resource.Load<Sprite>(pieceSo.piece_prefab);
                piece_level = pieceSo.piece_level;
                break;
            case 2:
                if (Managers.Game._gameData.EquipCat.chokeComponent == null)
                {
                    image.color = Color.clear;
                    return;
                }
                image.color = Color.white;

                pieceSo = Managers.Data.piece_Table.GetPieceSO(Managers.Game._gameData.EquipCat.chokeComponent.ID);
                image.sprite = Managers.Resource.Load<Sprite>(pieceSo.piece_prefab);
                piece_level = pieceSo.piece_level;

                break; 
            case 3:
                if (Managers.Game._gameData.EquipCat.flyComponent == null)
                {
                    image.color = Color.clear;
                    return;
                }
                image.color = Color.white;
                pieceSo = Managers.Data.piece_Table.GetPieceSO(Managers.Game._gameData.EquipCat.flyComponent.ID);
                image.sprite = Managers.Resource.Load<Sprite>(pieceSo.piece_prefab);
                piece_level = pieceSo.piece_level;

                break;
            default :
                return;
        }

    }
}
