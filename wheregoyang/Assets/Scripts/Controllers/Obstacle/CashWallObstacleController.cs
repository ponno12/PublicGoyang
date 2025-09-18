using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CashWallObstacleController : ObstacleController
{
    [SerializeField]
    float _hp = 0.0f;
    public float HP
    {
        get { return _hp; }
        set
        {
            _hp = value;
            _hp = Mathf.CeilToInt(_hp);
            Text_HP.text = _hp.ToString();
        }

    }
    [SerializeField]
    int _cash = 0;

    [SerializeField]
    private TextMeshPro Text_HP;

    public override void SetInfo(int index = 0)
    {
        // float말고 index로 적용해서 
        base.SetInfo(index);
        SpawnSO spawnSO = Managers.Data.SpawnTable.GetSpawnSO(index);
        HP = spawnSO.obstacle_hp;
        _cash = Random.Range(spawnSO.obstacle_reward_value_min, spawnSO.obstacle_reward_value_max);
        
        if(Managers.Game.UserLevel > 50)
        {
            HP = Managers.Game.UserLevel + 2;
            _cash = Random.Range(Managers.Game.UserLevel, Managers.Game.UserLevel + 9);
        }

    }

    public override void Hit()
    {
        base.Hit();
        // 데미지는 미사일이 들고있는게 아니라 플레이어가 들고있음
        HP -= Managers.Game.Player.Damage;
        if (_hp <= 0)
        {
            _hp = 0;
            var cash = Managers.Resource.Instantiate("Cash",Managers.Game.Map.gameObject.transform);
            cash.GetComponent<CashController>().SetInfo(_cash);
            cash.transform.position = transform.position;
            Managers.Resource.Destroy(gameObject);

        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController target = collision.gameObject.GetComponent<PlayerController>();
        if (target == null)
            return;
        if (target.CanCrushObstacle == false)
            return;
        target.CanCrushObstacle = false;
        target.CrushWall();
        Managers.Game.Vibrate();
        Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_character_hurt");
    }

}
