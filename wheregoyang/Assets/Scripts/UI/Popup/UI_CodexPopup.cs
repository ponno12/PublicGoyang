using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_CodexPopup : UI_Popup
{
    enum Buttons
    {
        CloseButton
    }

    private void Awake()
    {
        Init();
    }
    [SerializeField]
    UI_CodexItemController[] _codexItemsControllers;
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        BindButton(typeof(Buttons));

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
        CatSO[] catList = Managers.Data.CatTable._CatSOItems;
        for (int i = 0; i < catList.Length; i++)
        {
            _codexItemsControllers[i].Setting(catList[i]);
        }
    }
}
