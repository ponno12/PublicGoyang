using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    // 장애물의 기본이 되는 컨트롤러
 
    // 종류에 상관없이 다 쓸수있어야함.
    // 종류 대분류가 필요할듯
    // HP가 있는 

    private void Update()
    {
        UpdateController();
    }
    protected virtual void UpdateController()
    {

    }

    public virtual void SetInfo(int spawnID = 0) {
        SpawnSO spawnSO = Managers.Data.SpawnTable.GetSpawnSO(spawnID);

        if (spawnSO.obstacle_add1 == 2 || spawnSO.obstacle_add2 == 2)
        {
            Vector3[] waypoint = { new Vector3(0, transform.localPosition.y), new Vector3(3.8f, transform.localPosition.y) };
            transform.DOLocalPath(waypoint, 1).SetAutoKill(true).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);

        }
    }


    // 미사일 맞았을때 각각에 대해서 처리
    public virtual void Hit()
    {

    }

    
}
