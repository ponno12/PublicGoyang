using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_UpgradePopup : UI_Popup
{
    #region enum
    enum Texts
    {
        NameText,
        AtkText,
        AtkValueText,
        RateText,
        RateValueText,
        RangeText,
        RangeValueText,
    }
    enum Buttons
    {
        EquipButton,

    }
    enum Images
    {
        HoverBackImage,
        CatBodyImage,
        HoverFrontImage,
        ChockeImage,
        FlyImage
    }
    #endregion


    private void Awake()
    {
        Init();
    }
    public override bool Init()
    {
        if (base.Init() == false)
            return false;
        BindButton(typeof(Buttons));
        BindImage(typeof(Images));
        BindText(typeof(Texts));


        GetButton((int)Buttons.EquipButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            ClosePopupUI();
        });
        //Setting(Managers.Game.EquipCat.id);
        return true;
    }

    public override void Setting()
    {
        base.Setting();
        // 이미지 세팅
        PartSetting();
        #region 현지화
        GetButton((int)Buttons.EquipButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("equipbutton"));
        GetText((int)Texts.NameText).text = Utils.Localization((int)Define.TextType.UI_Upgrade);
        #endregion

        GetText((int)Texts.NameText).text = Utils.Localization((int)Define.TextType.UI_Upgrade);
        GetText((int)Texts.AtkText).text = Utils.Localization((int)Define.TextType.UI_Atk) + " : ";
        GetText((int)Texts.RateText).text = Utils.Localization((int)Define.TextType.UI_Rate) + " : ";
        GetText((int)Texts.RangeText).text = Utils.Localization((int)Define.TextType.UI_Range) + " : ";

        GetText((int)Texts.AtkValueText).text = Managers.Game.GetDamage().ToString();
        GetText((int)Texts.RateValueText).text = Mathf.Round(Managers.Game.GetRate()).ToString();
        GetText((int)Texts.RangeValueText).text = Mathf.Round(Managers.Game.GetDistance()).ToString();

    }

    public void PartSetting()
    {

        var gameData = Managers.Game._gameData;
        CatSO catso = Managers.Data.CatTable.GetCatSO(gameData.EquipCat.id);
        GetImage((int)Images.CatBodyImage).sprite = Managers.Resource.Load<Sprite>(catso.cat_image);

        if (gameData.EquipCat.boxComponent != null)
        {
            GetImage((int)Images.HoverFrontImage).gameObject.SetActive(true);
            GetImage((int)Images.HoverBackImage).gameObject.SetActive(true);
            PartsSO hover = Managers.Data.parts_Table.GetPartsSO(100 + gameData.EquipCat.boxComponent.ID);

            var tempSprite = Managers.Resource.Load<Sprite>(hover.parts_prefab + "_00");
            if (tempSprite != null)
            {
                GetImage((int)Images.HoverFrontImage).gameObject.SetActive(true);
                GetImage((int)Images.HoverFrontImage).sprite = tempSprite;
            }
            else
            {
                GetImage((int)Images.HoverFrontImage).gameObject.SetActive(false);
            }

            tempSprite = Managers.Resource.Load<Sprite>(hover.parts_prefab + "_01");
            if (tempSprite != null)
            {
                GetImage((int)Images.HoverBackImage).gameObject.SetActive(true);
                GetImage((int)Images.HoverBackImage).sprite = tempSprite;
            }
            else
            {
                GetImage((int)Images.HoverBackImage).gameObject.SetActive(false);
            }
        }
        else
        {
            GetImage((int)Images.HoverFrontImage)?.gameObject.SetActive(false);
            GetImage((int)Images.HoverBackImage).gameObject.SetActive(false);
        }


        if (gameData.EquipCat.chokeComponent != null)
        {
            GetImage((int)Images.ChockeImage).gameObject.SetActive(true);
            PartsSO chocke = Managers.Data.parts_Table.GetPartsSO(200 + gameData.EquipCat.chokeComponent.ID);
            GetImage((int)Images.ChockeImage).sprite = Managers.Resource.Load<Sprite>(chocke.parts_prefab);
        }
        else
        {
            GetImage((int)Images.ChockeImage).gameObject.SetActive(false);

        }

        if (gameData.EquipCat.flyComponent != null)
        {
            GetImage((int)Images.FlyImage).gameObject.SetActive(true);
            PartsSO fly = Managers.Data.parts_Table.GetPartsSO(300 + gameData.EquipCat.flyComponent.ID);
            GetImage((int)Images.FlyImage).sprite = Managers.Resource.Load<Sprite>(fly.parts_prefab);
        }
        else
        {
            GetImage((int)Images.FlyImage).gameObject.SetActive(false);
        }

    }
}
