using DG.Tweening;
using DG.Tweening.Core.Easing;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlayerController : CreatureController
{
    Vector2 _moveDir = Vector2.zero;

    [SerializeField]
    UnityEngine.Transform _indicator;
    [SerializeField]
    UnityEngine.Transform _fireSocket;

    // 파츠 이미지들
    [SerializeField]
    SpriteRenderer _hoverBack;
    [SerializeField]
    SpriteRenderer _hoverFront;
    [SerializeField]
    SpriteRenderer _cat;
    [SerializeField]
    SpriteRenderer _choke;
    [SerializeField]
    SpriteRenderer _fly;

    [SerializeField]
    private float _coolTime = 1f;
    [SerializeField]
    private float _tempTime = 0.0f;
    [SerializeField]
    private float _distance = 10;
    [SerializeField]
    private float _damage = 5;

    public int _acquireCoin = 0;

    private bool _canRevive = true;
    public bool CanRevive
    {
        get { return _canRevive; }
        set { _canRevive = value; }
    }
    public UnityEngine.Transform Indicator { get { return _indicator; } }
    public Vector3 FireSocket { get { return _fireSocket.position; } }
    public Vector3 ShootDir { get { return (_fireSocket.position - _indicator.position).normalized; } }

    public Vector2 MoveDir
    {
        get { return _moveDir; }
        set { _moveDir = value.normalized; }
    }
    float _MovePos;
    public float MovePos
    {
        get { return _MovePos; }
        set { _MovePos = value; }
    }

    [SerializeField]
    private float _coolTimeWeight = 5f;
    public float CoolTimeWeight
    {
        get { return _coolTimeWeight; }
        set
        {
            _coolTimeWeight = value;
            //_coolTime = 1 - (1 / Mathf.Log(1000) * Mathf.Log(_coolTimeWeight + 1));
            _coolTime = 1 / (1 / Mathf.Log(3, CoolTimeWeight));
        }
    }
    public float Distance
    {
        get { return _distance; }
        set { _distance = value; }
    }

    public float Damage
    {
        get { return _damage; }
        set
        {
            _damage = value;
            if (_damage <= 1)
                _damage = 1;
        }
    }
    public int AcquireCoin
    {
        get { return _acquireCoin; }
        set { _acquireCoin = value; }
    }


    // 무적과 증감벽 쿨타임 필요
    bool _canCrushObstacle = true;
    public bool CanCrushObstacle
    {
        get { return (_canCrushObstacle); }
        set
        {
            _canCrushObstacle = value;
            if (value == false)
            {
                StartCoroutine(CanCrushCooltime());
            }
        }
    }
    IEnumerator CanCrushCooltime()
    {
        yield return new WaitForSeconds(2f);
        CanCrushObstacle = true;
    }
    bool _canCrushUtill = true;
    public bool CanCrushUtill
    {
        get { return _canCrushUtill; }
        set
        {
            _canCrushUtill = value;
            if (value == false)
            {
                StartCoroutine(CanCrushCooltimeUtill());
            }
        }
    }
    IEnumerator CanCrushCooltimeUtill()
    {
        yield return new WaitForSeconds(0.5f);
        CanCrushUtill = true;
    }

    #region 이벤트들
    public Action<int> OnCoinAcquire;
    #endregion
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        //_damage = Managers.Game._gameData.EquipItem
        //Setting();
        _speed = 5.0f;
        //_coolTime = 1 - (1 / Mathf.Log(1000) * Mathf.Log(_coolTimeWeight + 1));
        Managers.Game.OnMoveDistanceChanged += HandleOnMoveDistance;
        //Managers.Game.OnMoveDirChanged += HandleOnMoveDirChanged;
        OnCoinAcquire += HandleOnAcquireCoin;
        return true;
    }

    public void Setting()
    {
        Managers.Game.IsGamePaused = false;

        // 아이디를 가져와서 세팅 값에 맞는 공격력으로 치환.
        var gameData = Managers.Game._gameData;
        CatSO catData = new CatSO();
        catData = Managers.Data.CatTable.GetCatSO(Managers.Game._gameData.EquipCat.id);
        Damage = Managers.Game.GetDamage();
        CoolTimeWeight = Managers.Game.GetRate();
        Distance = Managers.Game.GetDistance();
        _acquireCoin = 0;
        Debug.Log($"플레이어 데이터 데미지 : {_damage}, 쿨타임 : {_coolTimeWeight} , 거리 : {_distance}");
        // 부품에 대한 데이터도 가져와야하는데 이건 로비씬에도 필요한거니 그냥 게임매니저 단에서 다루는게 좋을듯


        // 이미지 변경
        _cat.sprite = Managers.Resource.Load<Sprite>(catData.cat_image);
        if (gameData.EquipCat.boxComponent != null)
        {


            //이미지 세팅
            _hoverFront?.gameObject.SetActive(true);
            _hoverBack?.gameObject.SetActive(true);
            PartsSO hover = Managers.Data.parts_Table.GetPartsSO(100 + gameData.EquipCat.boxComponent.ID);
            _hoverBack.sprite = Managers.Resource.Load<Sprite>(hover.parts_prefab + "_01");

            var tempSprite = Managers.Resource.Load<Sprite>(hover.parts_prefab + "_00");
            if (tempSprite != null)
            {
                _hoverFront.gameObject.SetActive(true);
                _hoverFront.sprite = tempSprite;
            }
            else
            {
                _hoverFront.gameObject.SetActive(false);
            }


        }
        else
        {
            _hoverFront?.gameObject.SetActive(false);
            _hoverBack?.gameObject.SetActive(false);
        }
        if (gameData.EquipCat.chokeComponent != null)
        {
            _choke?.gameObject.SetActive(true);
            PartsSO chocke = Managers.Data.parts_Table.GetPartsSO(200 + gameData.EquipCat.chokeComponent.ID);
            _choke.sprite = Managers.Resource.Load<Sprite>(chocke.parts_prefab);
        }
        else
        {
            _choke?.gameObject.SetActive(false);

        }

        if (gameData.EquipCat.flyComponent != null)
        {
            _fly.gameObject.SetActive(true);
            PartsSO fly = Managers.Data.parts_Table.GetPartsSO(300 + gameData.EquipCat.flyComponent.ID);
            _fly.sprite = Managers.Resource.Load<Sprite>(fly.parts_prefab);
        }
        else
        {
            _fly?.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (Managers.Game != null)
            Managers.Game.OnMoveDistanceChanged -= HandleOnMoveDistance;
        //Managers.Game.OnMoveDirChanged -= HandleOnMoveDirChanged;
        OnCoinAcquire -= HandleOnAcquireCoin;
    }

    void HandleOnMoveDistance(float dir)
    {

        if (Managers.Game.IsGamePaused == true)
            return;
        var tempPos = new Vector3((float)dir, 0);

        if (transform.position.x < -2.5)
        {
            transform.position = new Vector3(-2.45f, 0);

        }
        else if (transform.position.x > 2.8)
        {
            transform.position = new Vector3(2.75f, 0);

        }
        transform.position = new Vector3(tempPos.x + transform.position.x, 0);
    }
    void HandleOnMoveDirChanged(Vector2 dir)
    {
        _moveDir = dir;
    }
    void HandleOnAcquireCoin(int coin)
    {
        AcquireCoin += coin;
    }
    //void Update()
    //{
    //    MovePlayer();
    //    //CollectEnv();
    //}

    public override void UpdateController()
    {
        if (Managers.Game.IsGamePaused == true)
        {
            return;
        }

        // 캐릭터 움직임
        // 
        //MovePlayer();
        //MovePlayerPostion();
        base.UpdateController();
        // 미사일 발사
        CheckCoolTime();
    }

    private void CheckCoolTime()
    {
        _tempTime += Time.deltaTime;
        if (_tempTime > _coolTime)
        {
            Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_projectile_shoot");

            CallGenerateMissile();
            _tempTime = 0;
        }
    }

    private void CallGenerateMissile()
    {
        // missile정보, 오너,스타트 포스
        GenerateMissile();

    }
    void MovePlayerPostion()
    {
        transform.position = new Vector3(MovePos + transform.position.x, 0);
        if (transform.position.x < -2.5)
        {
            transform.position = new Vector3((float)-2.5, transform.position.y);
        }
        else if (transform.position.x > 2.8)
        {
            transform.position = new Vector3((float)2.8, transform.position.y);
        }
    }
    void MovePlayer()
    {
        //float dirX = _moveDir.x * _XSpeed * Time.deltaTime;
        if (transform.position.x < -2.5)
        {
            transform.position = new Vector3((float)-2.5, transform.position.y);
        }
        else if (transform.position.x > 2.8)
        {
            transform.position = new Vector3((float)2.8, transform.position.y);
        }

    }

    public void GameOver()
    {
        if (CanRevive == true)
        {
            Managers.UI.ShowPopup<UI_RevivePopup>().Setting();
        }
        else
        {
            Managers.UI.ShowPopup<UI_CashRewardPopup>().Setting();
        }
        // isPlay를 넣어놔야겠다.
        Managers.Game.IsGamePaused = true;
        //Managers.Scene.ChangeScene(Define.Scene.LobbyScene);

    }

    public void GameClear()
    {
        // 다음단계 고양이 지급
        CanRevive = false;
        Managers.UI.ShowPopup<UI_CatRewardPopup>().Setting();
        Managers.Game.IsGamePaused = true;
        //catReward.Setting(Managers.Game.EquipCat.id +1);

    }
    public void GameEnd()
    {
        Managers.Game.UserLevel++;
        Managers.Scene.ChangeScene(Define.Scene.LobbyScene);

    }
    public void CrushWall()
    {

        StartCoroutine(MoveBack());
        if (Managers.Game.Cash > 100)
        {
            var cash = Managers.Resource.Instantiate("Cash", Managers.Game.Map.gameObject.transform);
            cash.GetComponent<CashController>().SetInfo(100);
            cash.transform.position = transform.position + new Vector3(0, 2);
            Vector3[] waypoint = { new Vector3(cash.transform.position.x - 2, cash.transform.position.y +1), new Vector3(0, cash.transform.position.y +4) };
            cash.transform.DOPath(waypoint, 0.5f).SetEase(Ease.OutQuart);
            
            //cash.transform.DOLocalJump(cash.transform.position + new Vector3(0, 4), 2, 1, 1,true);
            //cash.transform.position = transform.position + new Vector3(0, 4);
            Managers.Game.Cash -= 100;
            Managers.Game.GameRefresh();


        }

    }
    IEnumerator MoveBack()
    {
        float Speed = Managers.Game.Map.Speed;
        Managers.Game.Map.Speed = -4 * Speed;
        yield return new WaitForSeconds(0.2f);
        Managers.Game.Map.Speed = Speed;
    }


    public override void OnDamaged(BaseController attacker, int damage)
    {
        base.OnDamaged(attacker, damage);

        Debug.Log($"OnDamaged ! {Hp}");

        // TEMP
        CreatureController cc = attacker as CreatureController;
        cc?.OnDamaged(this, 10000);
    }


    //protected void GenerateMissile(MissileSO missileSO, CreatureController owner, Vector3 startPos)
    //{
    //    MissileController msc = Managers.Object.Spawn<MissileController>(_fireSocket.position);
    //    //msc.SetInfo(missileSO);
    //}
    protected void GenerateMissile()
    {
        if (_fireSocket == null)
            return;

        // 게임씬끝날때 clear 해줘야함.
        MissileController msc = Managers.Object.Spawn<MissileController>(_fireSocket.position);
        msc.SetInfo(_damage, _distance);
    }

    public void Revive()
    {
        CanRevive = false;
        Managers.Game.Map.ReviveMove();
        PowerUp();
        Managers.Game.IsGamePaused = false;

        Time.timeScale = 1;

    }

    public void PowerUp()
    {
        _damage = (float)Math.Round(_damage * 1.2f);
        _coolTimeWeight = _coolTimeWeight * 1.2f;
        _distance = _distance * 1.2f;
    }
}
