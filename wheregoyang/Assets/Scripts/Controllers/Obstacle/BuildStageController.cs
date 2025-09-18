using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildStageController : StageController
{
    [SerializeField]
    GameObject _obstaclePos;
    
    public EvolveController[] evolveControllers;
    //void Start()
    //{
    //    _obstaclePos = Utils.FindChild<GameObject>(gameObject, "ObstaclePos", true);
    //}
    private float y_Weight = 13f;
    
    public override void Setting(int index)
    {
        base.Setting(index);
        // _obstaclePos의 자식 객체로 만들어서 생성해야함.

        // index가 stageinfo에 대한 정보를 알려주고있음
        // 레벨이 준비된 레벨보다 높을경우
        int level = index;
        var levelMax = Managers.Data.LevelTable._LevelSOItems.Length -1;
        if(levelMax < level)
        {
            level = Random.Range(1, levelMax);
        }
        LevelSO levelSO = Managers.Data.LevelTable.GetLevelSO(level);
        List<SpawnSO> spawns = new List<SpawnSO>();
        for (int i = 0; i < levelSO.level_start.Length; i++)
        {
            spawns.Add(Managers.Data.SpawnTable.GetSpawnSO(levelSO.level_start[i]));
        }
        for (int i = 0; i < spawns.Count; i++)
        {
            // 종류
            var type = spawns[i].obstacle_type;
            
            switch (type)
            {
                case (int)Define.ObstacleType.CashWall:
                    var CashWall = Managers.Resource.Instantiate("CashWall", _obstaclePos.transform);
                    CashWall.transform.localPosition = new Vector3(spawns[i].location_x * 4, spawns[i].location_y * y_Weight);
                    CashWall.GetComponent<CashWallObstacleController>().SetInfo(spawns[i].id);

                    break;
                case (int)Define.ObstacleType.UtillWall:
                    var UtillWall = Managers.Resource.Instantiate("UtillWall", _obstaclePos.transform);
                    UtillWall.transform.localPosition = new Vector3(spawns[i].location_x * 4, spawns[i].location_y * y_Weight);
                    UtillWall.GetComponent<UtillWallObstacleController>().SetInfo(spawns[i].id);

                    break;
                case (int)Define.ObstacleType.CountWall:
                    var CountWall = Managers.Resource.Instantiate("CountWall", _obstaclePos.transform);
                    CountWallController CountWallCtr = CountWall.GetComponent<CountWallController>();
                    CountWallCtr.SetSection(spawns[i].level_section);
                    CountWallCtr.SetInfo(spawns[i].id);
                    CountWall.transform.localPosition = new Vector3(spawns[i].location_x * 4, spawns[i].location_y * y_Weight);

                    break;
                case (int)Define.ObstacleType.HorizionWall:
                    var HorizionWall = Managers.Resource.Instantiate("HoriziontalWall", _obstaclePos.transform);
                    HorizionWall.transform.localPosition = new Vector3(spawns[i].location_x * 4, spawns[i].location_y * y_Weight);


                    break;
                case (int)Define.ObstacleType.VerticalWall:
                    var VerticalWall = Managers.Resource.Instantiate("VerticalWall", _obstaclePos.transform);
                    VerticalWall.transform.localPosition = new Vector3(spawns[i].location_x * 4, spawns[i].location_y * y_Weight);

                    break;
                case (int)Define.ObstacleType.FastWall:
                    var FastWall = Managers.Resource.Instantiate("SpeedWall", _obstaclePos.transform);
                    FastWall.GetComponent<SpeedWall>().SetFast();
                    FastWall.GetComponent<SpeedWall>().SetInfo(spawns[i].id);
                    FastWall.transform.localPosition = new Vector3(spawns[i].location_x * 4, spawns[i].location_y * y_Weight);

                    break;
                case (int)Define.ObstacleType.SlowWall:
                    var SlowWall = Managers.Resource.Instantiate("SpeedWall", _obstaclePos.transform);
                    SlowWall.GetComponent<SpeedWall>().SetSlow();
                    SlowWall.GetComponent<SpeedWall>().SetInfo(spawns[i].id);
                    SlowWall.transform.localPosition = new Vector3(spawns[i].location_x * 4, spawns[i].location_y * y_Weight);

                    break;
                default:
                    break;
            }
        }
        // = levelSO.level_start;
        //for (int i = 0; i < tempPos.Length; i++)
        //{
        //    var obstacle = Managers.Resource.Instantiate("Wall", _obstaclePos.transform);
        //    obstacle.transform.localPosition = tempPos[i] * 3;
        //}
    }
}
