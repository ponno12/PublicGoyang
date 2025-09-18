using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameScene : BaseScene
{
    private void  Awake()
    {
        Init();
    }

    protected override void Init()
    {
        // gameManager에서 정보 긁어와서 해줘야함 
        Managers.UI.ShowSceneUI<UI_GameScene>();
        var player = Managers.Object.Spawn<PlayerController>(Vector3.zero);
        player.Setting();
        var joystick = Managers.Resource.Instantiate("UI_Joystick");
        joystick.name = "@UI_Joystick";

        // 맵이 한개만 생성되고 있지만 나중엔 게임 시작될때에 맞춰서 맵을 세팅해줘야함.
        var map = Managers.Resource.Instantiate("Map_01");
        Managers.Object.MapController = map.GetComponent<MapController>();
        map.name = "@Map";

        // 맵 세팅
        Managers.Object.MapController.Setting(Managers.Game._gameData.EquipCat.id);

        Camera.main.GetComponent<CameraController>().Target = player.gameObject;
        Managers.Sound.Play(Define.Sound.Bgm, "yu_bgm_stage_01");

    }


    private void OnDestroy()
    {
        // InGame중에 Aciton 물려놓은거 있으면 전부 해재해줘야함.
        if (Managers.Game != null)
        {

        }
    }


}
