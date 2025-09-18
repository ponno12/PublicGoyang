using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Popup : UI_Base
{
    enum Object{
        SafeArea
    }
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Managers.UI.SetCanvas(gameObject, true);
        BindObject(typeof(Object)); 

        return true;
    }

    public virtual void Setting()
    {
        GetObject((int)Object.SafeArea).transform.localScale = Vector3.one * 0.05f;
        GetObject((int)Object.SafeArea).transform.DOScale(1, 0.1f);
    }
    public virtual void ClosePopupUI()
    {
        GetObject((int)Object.SafeArea).transform.DOScale(0.05f, 0.1f).OnComplete(()=> Managers.UI.ClosePopupUI(this));
        //Managers.UI.ClosePopupUI(this);
    }

}
