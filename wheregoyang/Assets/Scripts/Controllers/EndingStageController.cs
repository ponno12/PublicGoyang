using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EndingStageController : StageController
{
    [SerializeField]
    SpriteRenderer _nextCatImage;
    // 유저 정보읽어와서 다음보상에 대한 정보 넣어야줘야함
    public void EndingSetting(int catId)
    {
        if(Managers.Data.CatTable.GetCatSO(catId).cat_level >= Managers.Data.CatTable._CatSOItems.Length)
        {
            return;
        }
        Debug.Log($"cat level: ${Managers.Data.CatTable.GetCatSO(catId).cat_level} data length : {Managers.Data.CatTable._CatSOItems.Length - 1}");

        var nextCat = Managers.Data.CatTable.GetCatSO(catId + 1);
        _nextCatImage.sprite = Managers.Resource.Load<Sprite>(nextCat.cat_image);
    }

    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Player")
        {
            //Managers.Sound.Play(Define.Sound.Effect, "yu_sfx_projectile_shoot");

            Debug.Log($"clear cat level: ${Managers.Data.CatTable.GetCatSO(Managers.Game.EquipCat.id).cat_level} data length : {Managers.Data.CatTable._CatSOItems.Length - 1}");
            Managers.Resource.Instantiate("Fx_new_cat_celebration", collision.transform);

            if (Managers.Data.CatTable.GetCatSO(Managers.Game.EquipCat.id).cat_level >= Managers.Data.CatTable._CatSOItems.Length)
            {
                Managers.Game.Player.GameOver();
            }
            else
            {
                Managers.Game.Player.GameClear();
            }
        }
    }
}
