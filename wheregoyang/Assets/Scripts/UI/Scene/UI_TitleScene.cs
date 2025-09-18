using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UI_TitleScene : UI_Scene
{

    enum Buttons
    {
        StartButton,
    }
    enum GameObjects
    {
        Slider,
        TitleTexts,
    }
    enum Images
    {
        TitleText1,
        TitleText2,
        TitleText3,
    }
    bool _isPreload = false;
    public override bool Init()
    {
        if (base.Init() == false)
        {
            return false;
        }
        // 오브젝트 바인딩
        BindButton(typeof(Buttons));
        BindObject(typeof(GameObjects));
        BindImage(typeof(Images));
        GetObject((int)GameObjects.Slider).GetComponent<Slider>().value = 0;
        GetButton((int)Buttons.StartButton).gameObject.BindEvent(() =>
        {
            Managers.Sound.PlayButtonClick();
            if (_isPreload)
            {
                if (Managers.Game.UserLevel == 0)
                    Managers.Scene.ChangeScene(Define.Scene.GameScene);
                else
                    Managers.Scene.ChangeScene(Define.Scene.LobbyScene);


                if (Managers.Game.AdRemove == true)
                {
                    Managers.Ad.ToggleBannerVisibility(false);
                }
                else
                {
                    Managers.Ad.ToggleBannerVisibility(true);
                }
            }
        });
        GetButton((int)Buttons.StartButton).gameObject.SetActive(false);
        GetObject((int)GameObjects.TitleTexts).gameObject.SetActive(false);


        return true;
    }
    private void Awake()
    {
        Init();
    }
    // 게임이 시작되면 슬라이더에서 값이 차오르고 바로 넘어가지는 형식으로 구성해야함.
    void Start()
    {

        // 언어 설정 관련된 정보 얻어와야함
        Managers.Resource.LoadAllAsync<Object>("PreLoad", (key, count, totalCount) =>
        {
            Debug.Log($"{key} {count}/{totalCount}");
            GetObject((int)GameObjects.Slider).GetComponent<Slider>().value = (float)count / totalCount;

            //GetObject((int)GameObjects.Slider).GetComponent<Slider>().value = (float)count / totalCount;
            if (count == totalCount)
            {
                _isPreload = true;
                Managers.Resource.SettingAtlas();
                //GetButton((int)Buttons.StartButton).gameObject.SetActive(true);
                Managers.Data.Init();
                Managers.Game.Init();

                //Managers.Time.Init();
                //StartButtonAnimation();
                GetButton((int)Buttons.StartButton).gameObject.SetActive(true);
                StartCoroutine(TitleAnimationStart());
            }
        });

    }

    public IEnumerator TitleAnimationStart()
    {
        yield return new WaitForSeconds(1);
        GetObject((int)GameObjects.TitleTexts).gameObject.SetActive(true);
        GetImage((int)Images.TitleText1).sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("taxt1"));
        GetImage((int)Images.TitleText2).sprite = Managers.Resource.Load<Sprite>(Utils.ImageLocalization("taxt2"));
        yield return null;
    }
}
