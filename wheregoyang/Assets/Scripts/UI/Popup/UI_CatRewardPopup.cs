using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_CatRewardPopup : UI_Popup
{
    #region UI기능
    // - 스테이지 클리어시 해당 판넬에 획득한 고양이를 보여줘야함.
    // - 확인 버튼 클릭시 게임매니저에 고양이 지급
    // - 종료되면 게임 끝난표시 보여주기까지 같이 나와야할듯
    #endregion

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
        ClaimButton,

    }
    enum Images
    {
        CatImage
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
        BindText(typeof(Texts));
        BindButton(typeof(Buttons));
        BindImage(typeof(Images));

        

        GetButton((int)Buttons.ClaimButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            Managers.Game.AddNewCat();
            ClosePopupUI();
            Managers.Game.Player.GameOver();

        });
        //Setting(Managers.Game.EquipCat.id);
        return true;
    }

    public override void Setting()
    {
        base.Setting();
        int catID = Managers.Game.EquipCat.id +1;
        var catSO = Managers.Data.CatTable.GetCatSO(catID);
        var catimage = Managers.Resource.Load<Sprite>(catSO.cat_image);
        GetImage((int)Images.CatImage).sprite = catimage;

        #region 현지화
        GetButton((int)Buttons.ClaimButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("getbutton"));
        GetText((int)Texts.NameText).text = Utils.Localization((int)Define.TextType.UI_NewCat);
        GetText((int)Texts.AtkText).text = Utils.Localization((int)Define.TextType.UI_Atk);
        GetText((int)Texts.RateText).text = Utils.Localization((int)Define.TextType.UI_Rate);
        GetText((int)Texts.RangeText).text = Utils.Localization((int)Define.TextType.UI_Range);
        #endregion

        GetText((int)Texts.AtkValueText).text = catSO.stats_power_value.ToString();
        GetText((int)Texts.RateValueText).text = Mathf.Round(catSO.stats_rate_value).ToString();
        GetText((int)Texts.RangeValueText).text = Mathf.Round(catSO.stats_range_value).ToString();


    }
}
