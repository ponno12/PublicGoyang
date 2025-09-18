using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HuddleStageController : StageController
{

    [SerializeField]
    GameObject _obastaclePos;

    public override void Setting(int index)
    {
        base.Setting();
        //StageSO stageSO = Managers.Data.StageTable.GetStageSO(index);
        HurdleSO hurdleSO = Managers.Data.HurdleTable.GetHurdleSO(index);
        List<int> hpValue = new List<int>();
        List<int> rewardValue = new List<int>();
        // 单捞磐 技泼
        for (int i = 0; i < hurdleSO.huddle_count; i++)
        {
            hpValue.Add(hurdleSO.huddle_hp_value_add[i]);
            rewardValue.Add(hurdleSO.huddle_reward[i]);
        }
        // 积己
        for (int i = 0; i < hurdleSO.huddle_count; i++)
        {

            for (int j = 0; j < 3; j++)
            {
                var huddle = Managers.Resource.Instantiate("Huddle", _obastaclePos.transform);
                
                huddle.transform.localPosition = new Vector3( (float)2.5 * j,  4 * i);
                var huddleCtr = huddle.GetComponent<HuddleObstacle>();
                huddleCtr.SetInfo(hurdleSO.huddle_hp_value_add[i], hurdleSO.huddle_reward[i], "hurdle" + (i/4 +1).ToString() );

                

            }
        }

    }
}
