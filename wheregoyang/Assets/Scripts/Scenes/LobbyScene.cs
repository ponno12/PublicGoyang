using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LobbyScene : BaseScene
{
    protected override void Init()
    {
        base.Init();
        SceneType = Define.Scene.LobbyScene;

        Managers.UI.ShowSceneUI<UI_LobbyScene>();

        Managers.Sound.Play(Define.Sound.Bgm, "yu_bgm_stage_01");


    }
}
