using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Partcontroller : MonoBehaviour
{
    public Image Image_Cat_Body;
    public Image Image_Hover_Back;
    public Image Image_Hover_Front;
    public Image Image_Chocke;
    public Image Image_Fly;

    public Animator _CatbodyAnimator;
    public void PartSetting()
    {

        var gameData = Managers.Game._gameData;
        CatSO catso = Managers.Data.CatTable.GetCatSO(gameData.EquipCat.id);
        Image_Cat_Body.sprite = Managers.Resource.Load<Sprite>(catso.cat_image);

        if (gameData.EquipCat.boxComponent != null)
        {
            Image_Hover_Front?.gameObject.SetActive(true);
            Image_Hover_Back?.gameObject.SetActive(true);
            PartsSO hover = Managers.Data.parts_Table.GetPartsSO(100 + gameData.EquipCat.boxComponent.ID);

            Sprite tempSprite = Managers.Resource.Load<Sprite>(hover.parts_prefab + "_00");
            if (tempSprite != null)
            {
                Image_Hover_Front.gameObject.SetActive(true);
                Image_Hover_Front.sprite = tempSprite;
            }
            else
            {
                Image_Hover_Front.gameObject.SetActive(false);
            }


            tempSprite = Managers.Resource.Load<Sprite>(hover.parts_prefab + "_01");
            if(tempSprite != null)
            {
                Image_Hover_Back.gameObject.SetActive(true);
                Image_Hover_Back.sprite = tempSprite;
            }
            else
            {
                Image_Hover_Back.gameObject.SetActive(false);
            }

        }
        else
        {
            Image_Hover_Front?.gameObject.SetActive(false);
            Image_Hover_Back?.gameObject.SetActive(false);
        }


        if(gameData.EquipCat.chokeComponent != null)
        {
            Image_Chocke?.gameObject.SetActive(true);
            PartsSO chocke = Managers.Data.parts_Table.GetPartsSO(200 + gameData.EquipCat.chokeComponent.ID);
            Image_Chocke.sprite = Managers.Resource.Load<Sprite>(chocke.parts_prefab);
        }
        else
        {
            Image_Chocke?.gameObject.SetActive(false);

        }

        if (gameData.EquipCat.flyComponent != null)
        {
            Image_Fly.gameObject.SetActive(true);
            PartsSO fly = Managers.Data.parts_Table.GetPartsSO(300 + gameData.EquipCat.flyComponent.ID);
            Image_Fly.sprite = Managers.Resource.Load<Sprite>(fly.parts_prefab);
        }
        else
        {
            Image_Fly?.gameObject.SetActive(false);
        }

    }

    public void playAnimation()
    {
        var Catlevel = Managers.Data.CatTable.GetCatSO(Managers.Game.EquipCat.id).cat_level;
        _CatbodyAnimator.enabled = true;
        _CatbodyAnimator.Play("Cat" + Catlevel, -1,0f);
    }
}
