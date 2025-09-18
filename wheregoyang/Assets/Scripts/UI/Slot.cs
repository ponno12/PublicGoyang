using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.GraphicsBuffer;

public class Slot : MonoBehaviour, IDropHandler
{
    public int SlotIndex = 0;
    public ComponentItem slotComponetItem;
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        ComponentItem componetItem = dropped.GetComponent<ComponentItem>();

        if (transform.childCount == 0)
        {
            Slot a = componetItem.parentAfterDrag.gameObject.GetComponent<Slot>();
            Managers.Game.SwapComponent(a.SlotIndex,SlotIndex);
            SwapUIComponent(a, this);

            componetItem.parentAfterDrag = transform;
            slotComponetItem = componetItem;

            //Managers.Game._gameData.ComponentSlots[SlotIndex] = componetItem.
        }
        else
        {
            if(slotComponetItem != null)
            {
                if(slotComponetItem.piece_level == componetItem.piece_level)
                {

                    if (slotComponetItem.piece_level >= 8)
                        return;
                    Slot a = componetItem.parentAfterDrag.gameObject.GetComponent<Slot>();
                    Managers.Game.CombineComponent(a.SlotIndex, SlotIndex);
                    CombineUIComponent(a,this);
                    Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_merge_01");
                    StartCoroutine(ParticleDestory(Managers.Resource.Instantiate("Fx_piece_merge", transform)));


                }
                else
                {
                    // TODO : UI 스왑해주는 부분이 들어가야함.

                    //Slot a = componetItem.parentAfterDrag.gameObject.GetComponent<Slot>();
                    //Managers.Game.SwapComponent(a.SlotIndex, SlotIndex);
                    //SwapUIComponent(a, this);

                    //componetItem.parentAfterDrag = transform;
                    //slotComponetItem = componetItem;
                }
            }

            // merge 비교 들어가야함.

        }
    }

    public void SwapUIComponent(Slot a , Slot b)
    {
        ComponentItem tempComponentItem;
        tempComponentItem = a.slotComponetItem;
        a.slotComponetItem = b.slotComponetItem;
        b.slotComponetItem = tempComponentItem;

    }

    public void CombineUIComponent(Slot a, Slot b) {
        
        if(a.slotComponetItem.piece_level == b.slotComponetItem.piece_level)
        {
            Managers.Game.AddComponent(a.slotComponetItem.next_level);
            Managers.Resource.Destroy(a.slotComponetItem.gameObject);
            Managers.Resource.Destroy(b.slotComponetItem.gameObject);
            a.slotComponetItem = null;
            b.slotComponetItem = null;
        }
        Managers.Game.LobbyRefresh();

    }
    public IEnumerator ParticleDestory(GameObject gameObject)
    {
        yield return new WaitForSeconds(1);
        Managers.Resource.Destroy(gameObject);
    }
}
