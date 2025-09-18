using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using Coffee.UIExtensions;

public class UI_GameScene : UI_Scene
{
    enum Texts
    {
        CashText,
        LevelText,
    }
    enum Toggles
    {
        SoundToggle,
        VibrateToggle,
    }
    enum Buttons
    {
        SettingButton,
    }
    enum Objects
    {
        BG_Setting
    }

    public UIParticleAttractor uiParticleAttractor;
    public int particleTime = 0;
    public int UICash = 0;
    public override bool Init()
    {
        if (base.Init() == false)
        {
            return false;
        }
        BindText(typeof(Texts));
        BindToggle(typeof(Toggles));
        BindObject(typeof(Objects));
        BindButton(typeof(Buttons));
        Managers.Game.OnGameUIRefresh += OnPlayerDataUpdated;
        GetToggle((int)Toggles.SoundToggle).gameObject.BindEvent(SoundSetting);
        GetToggle((int)Toggles.VibrateToggle).gameObject.BindEvent(VibrateSetting);
        GetButton((int)Buttons.SettingButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            GetObject((int)Objects.BG_Setting).SetActive(!GetObject((int)Objects.BG_Setting).activeSelf);
        });


        GetObject((int)Objects.BG_Setting).SetActive(false);
        particleTime = 0;
        Refresh();
        return true;
    }
    public void SetInfo()
    {
        Refresh();
    }
    public void Refresh()
    {
        GetText((int)Texts.LevelText).text = "LEVEL : " + Managers.Game.UserLevel.ToString();
        GetText((int)Texts.CashText).text = "CASH : "  + (Managers.Game.Cash + Managers.Game.Player.AcquireCoin).ToString();
        //GetText((int)Texts.CashText).DOCounter(Managers.Game.Cash - 100, Managers.Game.Cash,0.5f);
        
       // GetText((int)Texts.CashText).text = "CASH : " + GetText((int)Texts.CashText).text;
    }

    public void OnPlayerDataUpdated()
    {
        Refresh();
    }

    public void OnDestroy()
    {
        if (Managers.Game != null)
            Managers.Game.OnGameUIRefresh -= OnPlayerDataUpdated;
    }
    private void SoundSetting()
    {
        Managers.Game.OpSound = GetToggle((int)Toggles.SoundToggle).isOn;
        if (Managers.Game.OpSound == true)
        {
            Managers.Sound.Play(Define.Sound.Bgm, "yu_bgm_stage_01");
        }
        else
        {
            Managers.Sound.Stop(Define.Sound.Bgm);
        }
    }
    private void VibrateSetting()
    {
        Managers.Game.OpVibrate = GetToggle((int)Toggles.VibrateToggle).isOn;

    }

    public void Attached()
    {

        particleTime++;
        GetText((int)Texts.CashText).text = "CASH : " + (Managers.Game.Cash + (int)(particleTime * UICash /5)).ToString();

    }
}
