using CoreLogCollector.DataModel.Models.Enums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerEx
{
    private Define.Scene _curSceneType = Define.Scene.Unknown;

    public Define.Scene CurrentSceneType
    {
        get
        {
            if (_curSceneType != Define.Scene.Unknown)
                return _curSceneType;
            return CurrentScene.SceneType;
        }
        set { _curSceneType = value; }
    }

    public BaseScene CurrentScene { get { return GameObject.FindObjectOfType<BaseScene>(); } }

    public void ChangeScene(Define.Scene type)
    {
        Debug.Log(CurrentScene);
        Managers.AllClear();

        _curSceneType = type;

        switch (type)
        {
            case Define.Scene.Unknown:
                break;
            case Define.Scene.DevScene:
                break;
            case Define.Scene.GameScene:
                StorageCoreManager.GetInstance().GetApi().ConnectInfos(ConnectType.CONTENT, "PlayGame", FlowType.IN);

                break;
            case Define.Scene.TitleScene:
                break;
            case Define.Scene.LobbyScene:
                StorageCoreManager.GetInstance().GetApi().ConnectInfos(ConnectType.CONTENT, "PlayGame", FlowType.OUT);

                break;
            default:
                break;
        }
        SceneManager.LoadScene(GetSceneName(type));
        Time.timeScale = 1;
    }

    string GetSceneName(Define.Scene type)
    {
        string name = System.Enum.GetName(typeof(Define.Scene), type);
        char[] letters = name.ToLower().ToCharArray();
        letters[0] = char.ToUpper(letters[0]);
        return new string(letters);
    }

    public void Clear()
    {
        CurrentScene.Clear();
    }
}
