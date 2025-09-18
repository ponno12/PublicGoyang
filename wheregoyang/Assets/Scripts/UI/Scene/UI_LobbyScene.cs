using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UI_LobbyScene : UI_Scene
{
    enum Text
    {
        LevelText,
        CashText,
        DamageText,
        RateText,
        RangeText,
        PriceText,

    }
    enum Buttons
    {
        StartButton,
        PieceButton,
        ShopButton,
        CodexButton,
        SettingButton,
        RestoreButton,
    }

    enum Objects
    {
        BG_Setting
    }
    enum Toggles
    {
        SoundToggle,
        VibrateToggle,
    }

    public UI_MergeController _mergeController;
    public UI_SocketController _socketController;
    public UI_Partcontroller _partController;
    public Action<int> sequeceNext;

    public override bool Init()
    {
        if (base.Init() == false)
        {
            return false;
        }
        // 오브젝트 바인딩
        BindObject(typeof(Objects));
        BindButton(typeof(Buttons));
        BindText(typeof(Text));
        BindToggle(typeof(Toggles));

        #region 현지화 필요 오브젝트들
        GetButton((int)Buttons.StartButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("battlebutton"));
        if (Managers.Game.Cash < (10 + 5 * Managers.Game.BuyCount))
        {
            GetButton((int)Buttons.PieceButton).image.sprite = Managers.Resource.Load<Sprite>("freepiecebutton");
        }
        else
        {
            GetButton((int)Buttons.PieceButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("mergebutton"));
        }

        #endregion

        GetButton((int)Buttons.StartButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            Managers.Game.GameStart();
            if(Managers.Game.IsTutorial)
                Managers.Game.IsTutorial = false;
            Managers.Game.SaveGame();
        });
        GetButton((int)Buttons.PieceButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_new_piece");
            bool isPuachase = false;
            if (Managers.Game.Cash < (10 + 5 * Managers.Game.BuyCount))
            {
                if (Managers.Game.AdRemove)
                    return;

                Managers.Ad.ShowRewardedAd(() =>
                {
                    Managers.Game.AddComponent();
                    isPuachase = true;
                    Managers.Game.LobbyRefresh();

                });

            }
            else
            {
                isPuachase = Managers.Game.PurchasePiece();
            }

            if (isPuachase)
            {
                if (Managers.Game.IsTutorial)
                    (Managers.UI.SceneUI as UI_LobbyScene).sequeceNext.Invoke(1);
            }
            Managers.Game.LobbyRefresh();
        });
        GetButton((int)(Buttons.ShopButton)).gameObject.BindEvent(() =>
        {
            Managers.UI.ShowPopup<UI_ShopPopup>().Setting();
            Managers.Sound.PlayButtonClick();

        });
        GetButton((int)(Buttons.CodexButton)).gameObject.BindEvent(() =>
        {
            Managers.UI.ShowPopup<UI_CodexPopup>().Setting();
            Managers.Sound.PlayButtonClick();
        });
        GetButton((int)Buttons.SettingButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            GetObject((int)Objects.BG_Setting).SetActive(!GetObject((int)Objects.BG_Setting).activeSelf);
        });

        GetToggle((int)Toggles.SoundToggle).gameObject.BindEvent(SoundSetting);
        GetToggle((int)Toggles.VibrateToggle).gameObject.BindEvent(VibrateSetting);

#if UNITY_ANDROID
        GetButton((int)Buttons.RestoreButton).gameObject.SetActive(false);
#elif UNITY_IOS
        GetButton((int)Buttons.RestoreButton).gameObject.BindEvent(()=> Managers.Iap.Restore(););
#endif
        GetObject((int)Objects.BG_Setting).SetActive(false);
        Managers.Game.OnLobbyRefresh += Refresh;
        Refresh();


        // 일정 확률로 팝업 나오게끔
        
        Managers.Game.LobbyPopupGatcha();

        // 로비 애니메이션
        StartCoroutine(CatbodyAnimation());
        return true;
    }

    private void SoundSetting()
    {
        Managers.Game.OpSound = GetToggle((int)Toggles.SoundToggle).isOn;
        if(Managers.Game.OpSound == true)
        {
            Managers.Sound.PlayButtonClick();
            Managers.Sound.Play(Define.Sound.Bgm, "yu_bgm_stage_01");
        }
        else
        {
            Managers.Sound.Stop(Define.Sound.Bgm);
        }
    }

    private void VibrateSetting()
    {
        Managers.Sound.PlayButtonClick();
        Managers.Game.OpVibrate = GetToggle((int)Toggles.VibrateToggle).isOn;

    }

    public void OnDestroy()
    {
        if (Managers.Game != null)
            Managers.Game.OnLobbyRefresh -= Refresh;
    }
    public void Refresh()
    {
        // 돈, 부품등 바뀔때마다 Refresh해줘야할 목록들
        _mergeController.Refresh();
        _socketController.SocketRefresh();
        _partController.PartSetting();
        GetText((int)Text.LevelText).text = "LEVEL : " + Managers.Game.UserLevel.ToString();
        GetText((int)Text.CashText).text = "CASH : " + Managers.Game.Cash.ToString();
        GetText((int)Text.DamageText).text = Utils.Localization((int)Define.TextType.UI_Atk) + Managers.Game.GetDamage().ToString();
        GetText((int)Text.RateText).text = Utils.Localization((int)Define.TextType.UI_Rate) + Mathf.Round(Managers.Game.GetRate()).ToString();
        GetText((int)Text.RangeText).text = Utils.Localization((int)Define.TextType.UI_Range) + Mathf.Round(Managers.Game.GetDistance()).ToString();
        GetText((int)Text.PriceText).text = (10 + 5 * Managers.Game.BuyCount).ToString();
        
        GetToggle((int)Toggles.SoundToggle).isOn = Managers.Game._gameData.option_Sound;
        GetToggle((int)Toggles.VibrateToggle).isOn = Managers.Game._gameData.option_Vibrate;

 
        if (Managers.Game.Cash < (10 + 5 * Managers.Game.BuyCount))
        {
            if (Managers.Game.AdRemove)
            {
                GetButton((int)Buttons.PieceButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("mergebuttonoff"));
            }
            else
            {
                GetButton((int)Buttons.PieceButton).image.sprite = Managers.Resource.Load<Sprite>("freepiecebutton");
            }
        }
        else
        {
            GetButton((int)Buttons.PieceButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("mergebutton"));
        }
    }

    public void EditorChangeLevel(string value)
    {
        Managers.Game.UserLevel = Int32.Parse(value);
    }
    public void EditorAddComponent(string value)
    {
        Managers.Game.AddComponent(Int32.Parse(value));
    }
    IEnumerator CatbodyAnimation()
    {
        while (true)
        {
            _partController._CatbodyAnimator.enabled = false;
            yield return new WaitForSeconds(5);

            _partController.playAnimation();
            yield return new WaitForSeconds(1);


        }
    }
}
