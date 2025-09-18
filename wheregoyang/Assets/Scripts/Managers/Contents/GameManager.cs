using Data;
using System;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using JetBrains.Annotations;
using UnityEngine.Purchasing;
using CoreLogCollector.DataModel.Models.Enums;


public class GameData
{
    public int UserLevel = 1;
    public int Cash = 0;

    // 마지막 획득 캣
    public EquipCat lastAcquireCat = new EquipCat();

    // 로비씬의 슬롯
    //public MergeComponent[] MergeComponents = new MergeComponent[9];
    public ComponentSlot[] ComponentSlots = new ComponentSlot[9];

    // 장착고양이와 착용가능한 아이템 리스트
    public EquipCat EquipCat = new EquipCat();
    public List<EquipCat> Items = new List<EquipCat>();

    // 시도 횟수
    public int TryCount = 0;
    public int PieceBuyCount = 0;
    // 언어
    public int language = 0;
    public bool option_Sound = true;
    public bool option_Vibrate = true;

    // 특수 옵션
    public bool IsAdRemoved = false;
    public bool IsTutorial = true;
}

public class GameManager
{
    public PlayerController Player { get { return Managers.Object?.Player; } }
    public MapController Map { get { return Managers.Object?.MapController; } }
    // Save데이터 관련 정보들은 전부 게임 매니저단에서 관리
    public GameData _gameData = new GameData();
    public bool IsLoaded = false;
    public bool IsGameEnd = false;
    public bool IsGamePaused = false;

    #region Action모음
    public event Action OnLobbyRefresh;
    public event Action OnGameUIRefresh;

    public void LobbyRefresh()
    {
        OnLobbyRefresh?.Invoke();
    }
    public void GameRefresh()
    {
        OnGameUIRefresh?.Invoke();
    }
    #endregion
    #region 게임데이터 접근
    public int Cash
    {
        get { return _gameData.Cash; }
        set
        {
            _gameData.Cash = value;
            SaveGame();
        }
    }
    public int UserLevel
    {
        get { return _gameData.UserLevel; }
        set
        {
            _gameData.UserLevel = value;
            SaveGame();
        }
    }
    public EquipCat EquipCat
    {
        get { return _gameData.EquipCat; }
        set
        {
            _gameData.EquipCat = value;
            SaveGame();
        }
    }
    public int BuyCount
    {
        get { return _gameData.PieceBuyCount; }
        set { _gameData.PieceBuyCount = value; }
    }
    public bool OpSound
    {
        get { return _gameData.option_Sound; }
        set
        {
            _gameData.option_Sound = value;
            SaveGame();
        }
    }
    public bool OpVibrate
    {
        get { return _gameData.option_Vibrate; }
        set
        {
            _gameData.option_Vibrate = value;
            SaveGame();
        }
    }
    public bool AdRemove
    {
        get { return _gameData.IsAdRemoved; }
        set { _gameData.IsAdRemoved = value; }
    }

    public bool IsTutorial
    {
        get { return _gameData.IsTutorial; }
        set { _gameData.IsTutorial = value; }
    }

    #endregion

    string _path;

    #region 이동
    Vector2 _moveDir;

    public event Action<Vector2> OnMoveDirChanged;
    public event Action<float> OnMoveDistanceChanged;
    
    float _moveDistance;
    
    public float MoveDistance
    {
        get { return _moveDistance; }
        set { OnMoveDistanceChanged?.Invoke(value); }
    }

    public Vector2 MoveDir
    {
        get { return _moveDir; }
        set
        {
            _moveDir = value;
            OnMoveDirChanged?.Invoke(_moveDir);
        }
    }
    #endregion

    public void SaveGame()
    {
        string jsonStr = JsonConvert.SerializeObject(_gameData);
        PlayerPrefs.SetString("GameData",jsonStr);
        //File.WriteAllText(_path, jsonStr);
    }
    public bool LoadGame()
    {
        // 안해도 상관 없나?
        //StorageCoreManager.GetInstance().GetApi().ConnectInfos(ConnectType.APP, "Login", FlowType.IN);

        if (PlayerPrefs.GetInt("ISFIRST", 1) == 1)
        {
            string path = Application.persistentDataPath + "/SaveData.json";
            //if (File.Exists(path))
            //{
            //    File.Delete(path);
            //}
            PlayerPrefs.SetString("GameData", "");
            // 삭제가 안되었다는 건데... ISFIRST == 1에 마킹이 된게 맞나?
            Debug.Log("playerPrefs : ISFIRST 는 세팅 되어잇음");
            return false;
        }

        //if (File.Exists(_path) == false)
        //{
        //    Debug.Log("[LoadGame] : 파일이 존재하지 않음");
        //    return false;
        //}
        if(PlayerPrefs.GetString("GameData") == "")
        {
            Debug.Log("[LoadGame] : 파일이 존재하지 않음");
            return false;
        }

        //string fileStr = File.ReadAllText(_path);
        string fileStr = PlayerPrefs.GetString("GameData");

        GameData data = JsonConvert.DeserializeObject<GameData>(fileStr);
        if (data != null)
            _gameData = data;
        

        // 추가적으로 한번더 로드할 애들
        _gameData.language = LanguageSetting();
        IsLoaded = true;
        return true;
    }

    public void Init()
    {

        //_path = Application.persistentDataPath + "/SaveData.json";
        // 프레임 고정
        Application.targetFrameRate = 60;

        if (LoadGame())
        {
            Debug.Log("LoadGame Success");
            Managers.Iap.InitUnityIAP();
            return;
        }
        Debug.Log("LoadGame Failed");

        // 읽어올 데이터가 없으면 초기 데이터 세팅
        PlayerPrefs.SetInt("ISFIRST", 1);

        IsLoaded = true;
        // 초장기 게임데이터 세팅은 전부 함수로 빼버리자.
        SettingInitialInfo();
        SaveGame();

        Managers.Iap.InitUnityIAP();

        //OnInitialized();
    }

    // 장착한 정보를 토대로 스탯을 가져와야함.
    // 장착한 고양이 기본정보 + 파츠에 붙어있는 정보
    // 
    public void GetPartInfo()
    {

    }
    public void GameStart()
    {
        Managers.Scene.ChangeScene(Define.Scene.GameScene);
        PlayerPrefs.SetInt("ISFIRST", 0);

    }
    public void SettingInitialInfo()
    {
        Debug.Log("SettingInitail Call");

        // 1단계 고양이 장착된 상태로 게임 시작
        EquipCat equipCat = new EquipCat();
        equipCat.id = 101;
        _gameData.EquipCat = equipCat;

        _gameData.UserLevel = 0;
        _gameData.Cash = 100;
        _gameData.TryCount = 0;
        _gameData.PieceBuyCount = 0;
        _gameData.language = LanguageSetting();
        Debug.Log($"ComponentSlots Length : {_gameData.ComponentSlots.Length}");

        _gameData.ComponentSlots = new ComponentSlot[9];
        for (int i = 0; i < _gameData.ComponentSlots.Length; i++)
        {
            if (_gameData.ComponentSlots[i] == null)
            {
                _gameData.ComponentSlots[i] = new ComponentSlot();
            }
            _gameData.ComponentSlots[i].SlotIndex = i;
            //_gameData.ComponentSlots[i].mergeComponent = new MergeComponent();
        }
        AddComponent();

        StorageCoreManager.GetInstance().GetApi().InstallInfos(InstallType.INSTALL, StorageCoreManager.GetReferrerName(), "APPVersion", StateType.FINISH, ResultType.SUCCESS, "InstallErrorMessage", "");

    }

    // 새로운 고양이 지급
    public bool AddNewCat()
    {
        Debug.Log("Add new Cat");
        //EquipCat PrevEquipCat = EquipCat;
        //CatSO CatData = Managers.Data.CatTable.GetCatSO(PrevEquipCat.id + 1);
        // 이것만 해도 된다고??
        EquipCat.id += 1;
        EquipCat.boxComponent = null;
        EquipCat.chokeComponent = null;
        EquipCat.flyComponent = null;

        return true;
    }

    // 머지 컴포넌트 추가

    public bool PurchasePiece()
    {
        int price = (10 +  5 * BuyCount ); //5(x-1) +10
        if (price > Cash)
            return false;
        bool isPurchase = AddComponent();
        if (isPurchase)
        {
            Cash -= price;
            BuyCount++;
        }
        return isPurchase;
    }
    public bool AddComponent(int id = 1, bool isPurchase = false)
    {
        var PieceSO = Managers.Data.piece_Table.GetPieceSO(id);
        MergeComponent mergeComponent = new MergeComponent();
        //
        mergeComponent.ID = id;
        mergeComponent.ComponentLevel = PieceSO.piece_level;
        mergeComponent.NextMerge = PieceSO.piece_next_merge;
        mergeComponent.Prefab = PieceSO.piece_prefab;

        for (int i = 0; i < _gameData.ComponentSlots.Length; i++)
        {
            if (_gameData.ComponentSlots[i] == null)
            {
                _gameData.ComponentSlots[i].mergeComponent = new MergeComponent();
                _gameData.ComponentSlots[i].mergeComponent = mergeComponent;
                return true;
            }
            if (_gameData.ComponentSlots[i].mergeComponent == null)
            {
                _gameData.ComponentSlots[i].mergeComponent = mergeComponent;
                return true;
            }

        }
        return false;
    }
    public bool DeleteComponent(int index)
    {
        _gameData.ComponentSlots[index].mergeComponent = null;
        SaveGame();
        return true;
    }
    public void SwapComponent(int a, int b)
    {
        MergeComponent tempComponent;
        tempComponent = _gameData.ComponentSlots[a].mergeComponent;
        _gameData.ComponentSlots[a].mergeComponent = _gameData.ComponentSlots[b].mergeComponent;
        _gameData.ComponentSlots[b].mergeComponent = tempComponent;
        SaveGame();

    }

    public void CombineComponent(int a, int b)
    {
        if (Managers.Game.IsTutorial)
        {
            (Managers.UI.SceneUI as UI_LobbyScene).sequeceNext.Invoke(2);
        }
        _gameData.ComponentSlots[a].mergeComponent = null;
        _gameData.ComponentSlots[b].mergeComponent = null;
        SaveGame();


    }
    // 컴포넌트 값에 대해서 
    public int GetDamage()
    {
        CatSO catData = Managers.Data.CatTable.GetCatSO(_gameData.EquipCat.id);

        return catData.stats_power_value;
    }
    public float GetRate()
    {
        CatSO catData = Managers.Data.CatTable.GetCatSO(_gameData.EquipCat.id);
        float rate = catData.stats_rate_value;

        if (_gameData.EquipCat.boxComponent != null)
        {
            PartsSO boxpart = Managers.Data.parts_Table.GetPartsSO(100 + _gameData.EquipCat.boxComponent.ID);
            rate = rate + rate * boxpart.parts_rate;
        }
        if (_gameData.EquipCat.chokeComponent != null)
        {
            PartsSO chocke = Managers.Data.parts_Table.GetPartsSO(200 + _gameData.EquipCat.chokeComponent.ID);
            rate = rate + rate * chocke.parts_rate;
        }
        if (_gameData.EquipCat.flyComponent != null)
        {
            PartsSO fly = Managers.Data.parts_Table.GetPartsSO(300 + _gameData.EquipCat.flyComponent.ID);
            rate = rate + rate * fly.parts_rate;
        }

        return (float)rate;
    }
    public float GetDistance()
    {
        CatSO catData = Managers.Data.CatTable.GetCatSO(_gameData.EquipCat.id);
        float distance = catData.stats_range_value;

        if (_gameData.EquipCat.boxComponent != null)
        {
            PartsSO boxpart = Managers.Data.parts_Table.GetPartsSO(100 + _gameData.EquipCat.boxComponent.ID);
            distance = distance + distance * boxpart.parts_range;
        }
        if (_gameData.EquipCat.chokeComponent != null)
        {
            PartsSO chocke = Managers.Data.parts_Table.GetPartsSO(200 + _gameData.EquipCat.chokeComponent.ID);
            distance = distance + distance * chocke.parts_range;
        }
        if (_gameData.EquipCat.flyComponent != null)
        {
            PartsSO fly = Managers.Data.parts_Table.GetPartsSO(300 + _gameData.EquipCat.flyComponent.ID);
            distance = distance + distance * fly.parts_range;
        }

        return (float)Math.Round(distance);
    }

    public int LanguageSetting()
    {
        // 한국어 말고는 전부 영어 반환
        if (Application.systemLanguage == SystemLanguage.Korean)
        {
            return (int)SystemLanguage.Korean;
        }
        else
        {
            return (int)SystemLanguage.English;
        }
    }

    // 필요할때마다 게임 매니저에서 Call
    public void Vibrate()
    {
        if (_gameData.option_Vibrate == false)
            return;
        Handheld.Vibrate();
    }

    public void Reward(int id)
    {
        RewardSO reward = Managers.Data.reward_Table.GetRewardSO(id);
        switch (reward.id)
        {

            case (int)Define.RewardType.Cash:
                Cash += 5000;
                LobbyRefresh();
                break;
            case (int)Define.RewardType.GrowCash:
                Cash += 500 + UserLevel * (int)reward.reward_value;
                LobbyRefresh();
                break;

            case (int)Define.RewardType.StatUp:
                Player.PowerUp();
                break;

            case (int)Define.RewardType.AtkUp:
                Player.Damage = Player.Damage + Player.Damage * (int)reward.reward_value;
                break;

            case (int)Define.RewardType.RateUp:
                Player.CoolTimeWeight = Player.CoolTimeWeight + Player.CoolTimeWeight * (int)reward.reward_value;

                break;

            case (int)Define.RewardType.RangeUp:
                Player.Distance = Player.Distance + Player.Distance * (int)reward.reward_value;

                break;
            case (int)Define.RewardType.Revive:
                if (Player.CanRevive == true)
                    Player.Revive();
                break;
            case (int)Define.RewardType.OnePiece:

                AddComponent(7);
                LobbyRefresh();
                break;

            case (int)Define.RewardType.DassPiece:

                for (int i = 0; i < 9; i++)
                {
                    var isAdd = AddComponent(2);
                    if (isAdd == false)
                        break;
                }
                LobbyRefresh();

                break;
            case (int)Define.RewardType.AdRemove:

                AdRemove = true;
                LobbyRefresh();
                Managers.UI.ClosePopupUI();
                break;
            case (int)Define.RewardType.Package:


                AdRemove = true;

                if (BuyCount <= 1)
                {
                    return;
                }

                for (int i = 0; i < 9; i++)
                {
                    var isAdd = AddComponent(2);
                    if (isAdd == false)
                        break;
                }
                Cash += 5000;
                Managers.UI.ClosePopupUI();

                LobbyRefresh();
                break;
            default:
                break;
        }
        SaveGame();
    }


    // 로비 진입시 광고 돌리기 확률
    public void LobbyPopupGatcha()
    {

        if(IsTutorial == true)
            return;
        
        var rand = UnityEngine.Random.Range(0, 1f);
        var adlist = Managers.Data.advertise_Table.GetAdType(1);
        var accumvalue = 0f;
        for (int i = 0; i < adlist.members.Length; i++)
        {
            accumvalue += adlist.members[i].popup_prob;

            if (rand <= accumvalue)
            {
                if (adlist.members[i].reward_id == 0)
                {
                }
                else if (adlist.members[i].reward_id == 402)
                {
                    Managers.UI.ShowPopup<UI_DassPiecePopup>().Setting();
                }
                else if (adlist.members[i].reward_id == 102)
                {
                    Managers.UI.ShowPopup<UI_CashMotivePopup>().Setting();
                }

                break;
            }
        }
    }


}
