using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlindWallController : ObstacleController
{

    public UtillWallObstacleController UtillWall;
    [SerializeField]
    SpriteRenderer _sprite;
    private int count = 5;

    public override void Hit()
    {
        base.Hit();
        count--;
        _sprite.sprite = Managers.Resource.Load<Sprite>("blindwall" + count.ToString());
        if(count == 0)
        {
            Managers.Resource.Destroy(gameObject);
            UtillWall.ColliderEnabeld(true);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController target = collision.gameObject.GetComponent<PlayerController>();
        if (target == null)
            return;

        target.CrushWall();

    }
}
