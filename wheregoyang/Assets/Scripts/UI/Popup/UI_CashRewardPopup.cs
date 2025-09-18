using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_CashRewardPopup : UI_Popup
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
        AcquireCashText,
        RoulletCashText
    }
    enum Buttons
    {
        RewardButton,
        NoThanksButton
    }
    enum Images
    {
        MarkerImage,
        RewardButton,
    }
    #endregion

    private int _uiCash = 0;

    public ParticleSystem uiParticle;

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
            GetImage((int)Images.MarkerImage).transform.DOKill();
            
            if(Managers.Game.AdRemove == true)
            {
                CheckCash();

                GetText((int)Texts.RoulletCashText).transform.DOScale(1.3f, 0.5f).SetAutoKill(true).SetLoops(6, LoopType.Yoyo).OnComplete(() =>
                {
                    RewardCashValue();
                    Managers.Game.Player.GameEnd();
                    ClosePopupUI();
                });
            }
            else
            {

                //GetImage((int)(Images.RewardButton)).raycastTarget = false;
                //CheckCash();

                //GetText((int)Texts.RoulletCashText).transform.DOScale(1.3f, 0.5f).SetAutoKill(true).SetLoops(6, LoopType.Yoyo).OnComplete(() =>
                //{
                //    RewardCashValue();
                //    Managers.Game.Player.GameEnd();
                //    ClosePopupUI();
                //});


                Managers.Ad.ShowRewardedAd(() =>
                {
                    GetImage((int)(Images.RewardButton)).raycastTarget = false;
                    CheckCash();
                    GetText((int)Texts.RoulletCashText).transform.DOScale(1.3f, 0.5f).SetAutoKill(true).SetLoops(6, LoopType.Yoyo).OnComplete(() =>
                    {
                        RewardCashValue();
                        Managers.Game.Player.GameEnd();
                        ClosePopupUI();
                    });
                });
            }
        });

        if (Managers.Game.AdRemove)
        {

            GetButton((int)(Buttons.NoThanksButton)).gameObject.SetActive(false);
        }
        else {
            GetButton((int)(Buttons.NoThanksButton)).gameObject.BindEvent(() =>
            {
                GetImage((int)Images.MarkerImage).transform.DOKill();
                Managers.UI.GetSceneUI<UI_GameScene>().UICash = _uiCash;
                uiParticle.Emit(5);

                GetText((int)Texts.AcquireCashText).transform.DOScale(1.3f, 0.5f).SetAutoKill(true).SetLoops(6, LoopType.Yoyo).OnComplete(() =>
                {
                    Managers.Game.Cash += _uiCash;
                    Managers.Game.Player.GameEnd();
                    ClosePopupUI();

                });
            });
        }

        Managers.UI.GetSceneUI<UI_GameScene>().uiParticleAttractor.particleSystem = uiParticle;


        return true;
    }



    private void CheckCash()
    {
        var markObjectTf = GetImage((int)Images.MarkerImage).gameObject.transform;
        if (Mathf.Abs(markObjectTf.localPosition.x) > 170)
        {
            Managers.UI.GetSceneUI<UI_GameScene>().UICash = _uiCash * 3;
        }
        else if (Mathf.Abs(markObjectTf.localPosition.x) > 50)
        {
            Managers.UI.GetSceneUI<UI_GameScene>().UICash = _uiCash * 4;
        }
        else
        {
            Managers.UI.GetSceneUI<UI_GameScene>().UICash = _uiCash * 5;
        }
        uiParticle.Emit(5);
    }
    private void RewardCashValue()
    {
        var markObjectTf = GetImage((int)Images.MarkerImage).gameObject.transform;
        if (Mathf.Abs(markObjectTf.localPosition.x) > 170)
        {
            Managers.Game.Cash += _uiCash * 3;
        }
        else if (Mathf.Abs(markObjectTf.localPosition.x) > 50)
        {
            Managers.Game.Cash += _uiCash * 4;
        }
        else
        {
            Managers.Game.Cash += _uiCash *5;
        }
    }

    public override void Setting()
    {
        base.Setting();
        _uiCash = Managers.Game.Player.AcquireCoin;
        // 현지화
        //GetButton((int)Buttons.RewardButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("rewardbutton"));
        //GetButton((int)Buttons.NoThanksButton).image.sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("nothanksicon"));
        GetText((int)Texts.NameText).text = Utils.Localization((int)Define.TextType.UI_LevelComplete);
        GetText((int)Texts.NoThanksText).text = Utils.Localization((int)Define.TextType.UI_NoThanks);
        GetText((int)Texts.AcquireCashText).text = $"{_uiCash}";
        StartRulletAnimation();

    }

    void StartRulletAnimation()
    {
        GetImage((int)Images.MarkerImage).transform.DOLocalMoveX(300, 0.8f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
        StartCoroutine(RewardCashTextRefresh());
    }

    IEnumerator RewardCashTextRefresh()
    {
        var markObjectTf = GetImage((int)Images.MarkerImage).gameObject.transform;

        while (gameObject.activeSelf == true)
        {
            if (Mathf.Abs(markObjectTf.localPosition.x) > 170)
            {
                GetText((int)Texts.RoulletCashText).text = $"{_uiCash * 3}";
            }
            else if (Mathf.Abs(markObjectTf.localPosition.x) > 50)
            {
                GetText((int)Texts.RoulletCashText).text = $"{_uiCash * 4}";
            }
            else
            {
                GetText((int)Texts.RoulletCashText).text = $"{_uiCash * 5}";
            }

            yield return new WaitForEndOfFrame();

        }
    }

    // 돈이 들어가는 연출 완료후 게임엔드 호출 해줘야함.
    public void MoneyEffect()
    {

        Managers.Game.Player.GameEnd();

    }
}
