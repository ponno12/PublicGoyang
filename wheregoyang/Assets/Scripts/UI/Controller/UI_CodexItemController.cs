using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_CodexItemController : UI_Base
{
    enum Texts
    {
        CatNameText,
    }
    enum Images
    {
        CatImage,
    }
    private void Awake()
    {
        Init();
    }
    public override bool Init()
    {
        if (base.Init() == false)
        {
            return false;
        }
        BindText(typeof(Texts));
        BindImage(typeof(Images));


        return true;
    }

    public void Setting(CatSO catSo)
    {
        if(Managers.Game.EquipCat.id < catSo.id)
        {
            GetText((int)Texts.CatNameText).text = "";

            GetImage((int)Images.CatImage).sprite = Managers.Resource.Load<Sprite>("codexblind");
        }
        else
        {
            GetImage((int)Images.CatImage).sprite = Managers.Resource.Load<Sprite>(catSo.cat_codex_image);
            GetText((int)Texts.CatNameText).text = Utils.Localization(catSo.cat_name);

        }

    }
}
