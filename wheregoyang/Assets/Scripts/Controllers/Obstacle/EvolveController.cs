using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class EvolveController : ObstacleController
{
    [SerializeField]
    private int maxCount = 18;
    [SerializeField]
    int evolveCount = 0;
    [SerializeField]
    Slider gage;
    [SerializeField]
    GameObject[] evolveBlockWalls;


    public void CountUp()
    {

        evolveCount++;

        if (evolveCount == 6)
        {
            evolveBlockWalls[0].SetActive(false);
        }
        else if (evolveCount == 12)
        {
            evolveBlockWalls[1].SetActive(false);
        }
        else if (evolveCount == maxCount)
        {
            evolveBlockWalls[2].SetActive(false);
            Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_evolve_02");
            Managers.Resource.Instantiate("Fx_gage_max", transform);


        }
        if (evolveCount > 0) {
            gage.value = evolveCount / (float)maxCount;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {

            if (evolveCount >= 6)
                Managers.Game.Player.PowerUp();

            if (evolveCount >= 12)
                Managers.Game.Player.PowerUp();

            if (evolveCount >= 18)
                Managers.Game.Player.PowerUp();

            Managers.Resource.Destroy(gameObject);
            Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_evolve_01");
            Managers.Resource.Instantiate("Fx_character_evolve", collision.transform);
            Managers.Resource.Instantiate("Fx_character_mini_evolve", collision.transform);


        }


    }


}
