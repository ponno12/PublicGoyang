using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UI_RevivePopup : UI_Popup
{
    #region UI기능
    // - 게임종료시 재화를 지급, 광고시 많이지급
    // - 확인 버튼 클릭시 게임매니저에 고양이 지급
    // - 종료되면 게임 끝난표시 보여주기까지 같이 나와야할듯
    #endregion

    #region enum
    enum Texts
    {
        NameText,
        NoThanksText,
    }
    enum Buttons
    {
        RewardButton,
        NoThanksButton,

    }
    enum Images
    {
        RewardButton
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

        GetButton((int)Buttons.RewardButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            if(Managers.Game.AdRemove == true)
            {
                Managers.Game.Player.Revive();
                ClosePopupUI();
            }
            else
            {
                //Managers.Game.Player.Revive();
                //ClosePopupUI();
                // 광고 재생후 부활
                Managers.Ad.ShowRewardedAd(() =>
                {
                    Managers.Game.Player.Revive();
                    ClosePopupUI();
                });
            }
            
        });
        GetButton((int)Buttons.NoThanksButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            ClosePopupUI();
            Managers.UI.ShowPopup<UI_CashRewardPopup>().Setting();

        });
        return true;
    }

    public override void Setting()
    {
        base.Setting();
        GetImage((int)Images.RewardButton).sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("rewardbutton"));
        GetText((int)Texts.NameText).text = Utils.Localization((int)Define.TextType.UI_Revive);
        GetText((int)Texts.NoThanksText).text = Utils.Localization((int)Define.TextType.UI_NoThanks);
    }


}
