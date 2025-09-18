using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapController : MonoBehaviour
{
    // 맵 생성시 장애물 배치 및 속도 조절 컨트롤러

    // Ending, Huddle, BuildUP, Start로 나눠져있음
    public GameObject EndingZone;
    public EndingStageController _endingStageCtr;
    public BuildStageController _buildStagesCtr;
    public HuddleStageController _huddleStageCtr;
    float _speed = 0f;
    public float Speed
    {
        get { return _speed; }
        set { _speed = value; }

    }
    private void Start()
    {
        // 7일때 플레이타임 30초
        // 총 1분 만들려면 3.5?? 4로 해보고 나중에 맵을 더 늘리는 방향으로 가는게 좋을듯
        _speed = 5.4f;

        if(_endingStageCtr == null)
        {
            
        }
    }
 
    private void LateUpdate()
    {
        if(Managers.Game.IsGamePaused == true)
        {
            return;
        }

        transform.position -= new Vector3(0, _speed * Time.deltaTime);
    }


    void MapMove(float distance)
    {
        transform.position += new Vector3(0,distance);
    }

    // 첫 생성시 맵 세팅해주는 부분,
    // 각 부분에 대해서는 따로 만들어줘야하나?
    public void Setting(int index)
    {
        // equipCat id
        // 엔딩 캣 소유 비례
        var equipCat = Managers.Game._gameData.EquipCat.id;
        _endingStageCtr.EndingSetting(equipCat);
        // 허들은 캣 소유 비례
        _huddleStageCtr.Setting(equipCat);
        // 빌드업
        // 레벨 비례
        _buildStagesCtr.Setting(Managers.Game.UserLevel);
    }
    public void ReviveMove()
    {
        MapMove(10);
    }

    
}