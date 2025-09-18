using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UtillWallObstacleController : ObstacleController
{
    [SerializeField]
    float _value = 0;
    [SerializeField]
    SpriteRenderer _sprite;

    Collider2D _collider2d;
    public float Value
    {
        get { return _value; }
        set
        {
            //_value = value;
            _value = Mathf.Round(value * 10f) * 0.1f;
            Text_Value.text = _value.ToString();
        }
    }

    float _obstacleWeight = 0;
    float _obstacleOperator = 0;
    private bool _isReward = false;
    // 양수에서 음수로 음수에서 양수로 전환될때 한번만 가져오는 방법없나?
    float _sign;
    [SerializeField]
    private TextMeshPro Text_Value;
    [SerializeField]
    private TextMeshPro Text_Type;
    [SerializeField]
    private TextMeshPro Text_Weight;


    public override void SetInfo(int index = 0)
    {
        base.SetInfo(index);
        _collider2d = gameObject.GetComponent<Collider2D>();
        SpawnSO spawnSO = Managers.Data.SpawnTable.GetSpawnSO(index);
        _value = spawnSO.obstacle_hp;
        _obstacleWeight = spawnSO.obstacle_weight;
        _obstacleOperator = spawnSO.obstacle_item_type;



        if (spawnSO.obstacle_add1 == 1 || spawnSO.obstacle_add2 == 1)
        {
            ColliderEnabeld(false);
            var blindWall = Managers.Resource.Instantiate("BlindWall", transform);
            blindWall.GetComponent<BlindWallController>().UtillWall = this;
        }

        switch (_obstacleOperator)
        {
            case 0:
                break;
            case 1:
                // 레벨 비례 가충치 추가
                if (Managers.Game.UserLevel > 50)
                {
                    _value =  Managers.Game.UserLevel/2 + 0.5f;
                    _obstacleWeight = 0.2f;
                }
                Text_Type.text = Utils.Localization((int)Define.TextType.UI_Atk);

                break;
            case 2:
                if (Managers.Game.UserLevel > 50)
                {
                    _value = Managers.Game.UserLevel * 1.5f + 1;
                    _obstacleWeight = 1;
                }
                Text_Type.text = Utils.Localization((int)Define.TextType.UI_Rate);

                break;
            case 3:
                if (Managers.Game.UserLevel > 50)
                {
                    _value = Managers.Game.UserLevel;
                    _obstacleWeight = 0.2f;
                }
                Text_Type.text = Utils.Localization((int)Define.TextType.UI_Range);

                break;
            case 4:
                if (Managers.Game.UserLevel > 50)
                {
                    _value = Managers.Game.UserLevel + 10f;
                    _obstacleWeight = 5f;
                }
                Text_Type.text = "CASH";

                break;
            default:
                break;
        }

        Text_Weight.text = _obstacleWeight.ToString();
        Text_Value.text = Value.ToString();

        if (spawnSO.obstacle_add1 == 3 || spawnSO.obstacle_add2 == 3)
        {
            Debug.Log("RewardWall Init");
            _isReward = true;
            _sprite.sprite = Managers.Resource.Load<Sprite>("videowall");
            return;
        }
        else
        {
            _sign = Mathf.Sign(_value);
            if (_sign < 0)
            {
                _sprite.sprite = Managers.Resource.Load<Sprite>("wall-_01");
            }
            else
            {
                _sprite.sprite = Managers.Resource.Load<Sprite>("wall+_02");
            }
        }

    }

    public override void Hit()
    {
        base.Hit();
        Value += _obstacleWeight;
        _sign = Mathf.Sign(_value);

        if (_isReward == true)
            return;
        if (_sign < 0)
        {
            _sprite.sprite = Managers.Resource.Load<Sprite>("wall-_01");
        }
        else
        {
            _sprite.sprite = Managers.Resource.Load<Sprite>("wall+_02");

        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        bool canReward = false;
        if (_isReward == true)
        {
            if (Managers.Game.AdRemove == true)
            {
                canReward = true;
            }
            else
            {
                //canReward = true;

                Managers.Ad.ShowRewardedAd(() => { canReward = true; });
            }
        }

        if (_isReward == true && canReward == false)
        {
            return;
        }

        if (collision != null)
        {
            PlayerController target = collision.gameObject.GetComponent<PlayerController>();
            if (target == null)
                return;
            if (target.CanCrushUtill == false)
                return;
            target.CanCrushUtill = false;
            switch (_obstacleOperator)
            {
                case 1:
                    target.Damage += Value;
                    break;
                case 2:
                    target.CoolTimeWeight += Value;
                    break;
                case 3:
                    target.Distance += Value;
                    break;
                case 4:
                    Managers.Game.Cash += (int)Value;
                    break;
                default:
                    break;
            }
            Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_evolve_01");
            Managers.Resource.Instantiate("Fx_character_mini_evolve", target.transform);
            Managers.Resource.Instantiate("Fx_powerup", target.transform);

            Managers.Resource.Destroy(gameObject);
        }



    }

    public void ColliderEnabeld(bool isEanbeld)
    {
        _collider2d.enabled = isEanbeld;
    }

}
