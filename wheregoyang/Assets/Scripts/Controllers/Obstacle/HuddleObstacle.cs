using DG.Tweening;
using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HuddleObstacle : ObstacleController
{

    [SerializeField]
    SpriteRenderer _sprite;
    private float _hp = 0;
    public float HP
    {
        get { return _hp; }
        set
        {
            _hp = value;
            _hp = Mathf.CeilToInt(_hp);
            Text_HP.text = _hp.ToString();
            //Text_HP.DOCounter((int)_hp - (int)value, (int)_hp, 0.05f);
        }

    }
    private int _cash = 0;
    [SerializeField]
    private TextMeshPro Text_HP;
    public override void SetInfo(int huddleid)
    {
        base.SetInfo();

    }
    public void SetInfo(float hp, int cash, string imageName)
    {
        HP = hp;
        _cash = cash;
        _sprite.sprite = Managers.Resource.Load<Sprite>(imageName);
    }

    public override void Hit()
    {
        base.Hit();
        // 데미지는 미사일이 들고있는게 아니라 플레이어가 들고있음
        HP -= Managers.Game.Player.Damage;
        if (_hp <= 0)
        {
            _hp = 0;
            var cash = Managers.Resource.Instantiate("Cash", Managers.Game.Map.gameObject.transform);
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
        Managers.Game.Vibrate();
        Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_character_hurt");

        target.GameOver();

    }
}
