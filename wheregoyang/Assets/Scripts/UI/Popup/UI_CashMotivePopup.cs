using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_CashMotivePopup : UI_Popup
{
    enum Texts
    {
        NameText,
        NoThanksText
    }
    enum Buttons
    {
        RewardButton,
        NoThanksButton

    }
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
        GetButton((int)Buttons.RewardButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            if(Managers.Game.AdRemove == true)
            {
                Managers.Game.Reward(101);
                ClosePopupUI();
            }
            else
            {
                Managers.Ad.ShowRewardedAd(() =>
                {
                    Managers.Game.Reward(101);
                    ClosePopupUI();
                });
            }
            

        });
        GetButton((int)Buttons.NoThanksButton).gameObject.BindEvent(() =>
        {
            ClosePopupUI();
        });
        Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_quickoffer_popup");

        
        return true;
    }

    public override void Setting()
    {
        base.Setting();
        if (Managers.Game.AdRemove)
        {
            GetButton((int)Buttons.RewardButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("videoxbutton"));
        }
        else
        {
            GetButton((int)Buttons.RewardButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("rewardbutton"));
        }
        GetText((int)Texts.NameText).text = Utils.Localization((int)Define.TextType.UI_QuickOffer);

    }
}
