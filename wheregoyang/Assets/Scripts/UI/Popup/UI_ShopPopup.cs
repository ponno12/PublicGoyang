using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_ShopPopup : UI_Popup
{
    enum Texts
    {

    }
    enum Buttons
    {
        CloseButton,
    }
    enum Images
    {
    }
    private void Awake()
    {
        Init();
    }

    [SerializeField]
    UI_ShopSlotController[] _shopSlotControllers;
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        BindText(typeof(Texts));
        BindButton(typeof(Buttons));
        BindImage(typeof(Images));

        GetButton((int)Buttons.CloseButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            ClosePopupUI();
        });
    return true;
    }
    public override void Setting()
    {
        base.Setting();
        ShopSO[] shoplist = Managers.Data.shop_table._ShopSOItems;
        for (int i = 0; i < shoplist.Length; i++)
        {
            _shopSlotControllers[i].Setting(shoplist[i]);
        }

    }

    public void Refresh()
    {
        Setting();
    }
}
