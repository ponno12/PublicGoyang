using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class MissileController : BaseController
{
    Image _image;
    float _speed = 22.0f;

    float _damage = 0f;
    float _distance = 10;
    bool _isCollision = true;

    private void Update()
    {
        transform.position += Vector3.up * _speed * Time.deltaTime;
        if(transform.position.magnitude >_distance)
        {
            Managers.Resource.Destroy(gameObject);

        }
    }

    public override void UpdateController()
    {
        base.UpdateController();
        
    }

    public void SetInfo(float damage, float distance)
    {
        _isCollision = true;
        _distance = distance;
        _damage = damage;
    }

    // collsion이 벽일시 일단 파괴 하는 방식으로 추후 HP 차감 방식으로 만들어줘야함
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if(_isCollision == false)
            return;
        if (collision != null) {
            if(collision.tag == "Obstacle")
            {
                _isCollision = false;
                var block = collision.GetComponent<ObstacleController>();
                block.Hit();
                Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_projectile_hit");
                Managers.Resource.Instantiate("Fx_target_hit", collision.transform);

                Managers.Resource.Destroy(gameObject);

            }
        }
    }

}
