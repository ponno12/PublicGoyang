using DG.Tweening;
using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountWallController : ObstacleController
{
    [SerializeField]
    SpriteRenderer _sprite;

    private int count = 6;
    private int _section = 0;
    public override void Hit()
    {
        base.Hit();
        Managers.Game.Map._buildStagesCtr.evolveControllers[_section - 1].CountUp();
        count--;
        _sprite.sprite = Managers.Resource.Load<Sprite>("evolvewall"+count.ToString());
        if(count == 0)
        {
            Managers.Resource.Destroy(gameObject);
        }
    }
    public override void SetInfo(int spawnID = 0)
    {
        base.SetInfo(spawnID);
        SpawnSO spawnSO = Managers.Data.SpawnTable.GetSpawnSO(spawnID);

        if (spawnSO.obstacle_add1 == 2 || spawnSO.obstacle_add2 == 2)
        {
            Vector3[] waypoint = { new Vector3(0, transform.localPosition.y), new Vector3(3.8f, transform.localPosition.y) };
            transform.DOLocalPath(waypoint, 1).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);

        }
    }
    public void SetSection(int sectionID)
    {
        _section = sectionID;
    }
}
