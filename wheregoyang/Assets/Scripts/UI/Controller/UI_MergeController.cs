using Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_MergeController : MonoBehaviour
{

    // UI에 대한 슬롯정보만 여기서 들고있자
    public Slot[] slots;

    public void Refresh()
    {
        // UI기준
        //for (int i = 0; i < slots.Length; i++)
        //{
        //    slots[i].SlotIndex = i;
        //    if (Managers.Game._gameData.ComponentSlots[i].mergeComponent == null)
        //        continue;
        //    if (slots[i].slotComponetItem == null)
        //    {
        //        var slotItem = Managers.Resource.Instantiate("ComponentItem", slots[i].transform);


        //        slots[i].slotComponetItem = slotItem.GetComponent<ComponetItem>();
        //        slots[i].slotComponetItem.Setting(Managers.Game._gameData.ComponentSlots[i].mergeComponent.ID);
        //    }
        //}

        // Data기준
        // Slot에서도 인덱스 교체는 해줘야함.

        for (int i = 0; i < Managers.Game._gameData.ComponentSlots.Length; i++)
        {
            if (Managers.Game._gameData.ComponentSlots[i].mergeComponent != null && slots[i].slotComponetItem == null)
            {

                if (slots[i] == null)
                {
                    Debug.Log("슬롯자체가 없음 왜지? LobbyScene자체는 남아있을텐데");
                    break;

                }
                else
                {

                }
                var slotItem = Managers.Resource.Instantiate("ComponentItem", slots[i].transform);

                if (slots[i].transform != null)
                {
                    // 파괴가 되어버린거에대한 접근이 불가능 한상황
                }

                var dataSlot = Managers.Game._gameData.ComponentSlots[i];
                slots[dataSlot.SlotIndex].slotComponetItem = slotItem.GetComponent<ComponentItem>();
                slots[dataSlot.SlotIndex].slotComponetItem.Setting(Managers.Game._gameData.ComponentSlots[i].mergeComponent.ID);
            }
        }
    }
}
