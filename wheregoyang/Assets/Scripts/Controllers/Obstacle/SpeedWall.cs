using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedWall : ObstacleController
{
    private float _originSpeed = 0f;
    private float _forceSpeed = 0f;
    private Animator _animator;


    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    public override void SetInfo(int spawnid = 0)
    {
        base.SetInfo(spawnid);
  

    }
    public void SetFast()
    {
        _forceSpeed = 2f;
        _animator.Play("FastWall");
    }
    public void SetSlow()
    {
        _forceSpeed = -2f;
        _animator.Play("SlowWall");

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController target = collision.gameObject.GetComponent<PlayerController>();
        if (target == null)
            return;

        _originSpeed = Managers.Game.Map.Speed;
        Managers.Game.Map.Speed = _originSpeed + _forceSpeed;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        PlayerController target = collision.gameObject.GetComponent<PlayerController>();
        if (target == null)
            return;

        Managers.Game.Map.Speed = _originSpeed;
    }


}
