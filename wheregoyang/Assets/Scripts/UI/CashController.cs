using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CashController : MonoBehaviour
{
    [SerializeField]
    int Cash = 10;


    public void SetInfo(int value)
    {
        Cash = value;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision != null) {
            if (collision.gameObject.tag == "Player")
            {

                Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_get_money");
                Managers.Resource.Instantiate("Fx_get_coin", collision.transform);

                //Managers.Game.Cash += Cash;
                Managers.Resource.Destroy(gameObject);

                // 게임이 플레이중이면 gameUI Refresh
                if(Managers.Game.IsGameEnd == false)
                {
                    Managers.Game.Player.OnCoinAcquire.Invoke(Cash);
                    Managers.Game.GameRefresh();
                }
            }
        }
    }
 
}
