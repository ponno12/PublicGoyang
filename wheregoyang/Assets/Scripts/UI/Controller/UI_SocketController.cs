using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_SocketController : MonoBehaviour
{
    [SerializeField]
    private EquipSlot[] equipSlots;
    public void SocketRefresh()
    {
        // 장착 가능한 컴포넌트 갯수 : 3으로 고정
        for (int i = 0; i < equipSlots.Length; i++)
        {
            //1 바디, 2 초크, 3 플라이
            equipSlots[i].Setting();
        }
    }
}
