using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockObstacleController : ObstacleController
{

    public override void SetInfo(int index = 0)
    {
        base.SetInfo(index);
    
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
