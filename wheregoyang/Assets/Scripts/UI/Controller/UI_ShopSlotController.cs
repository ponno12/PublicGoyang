using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_ShopSlotController : UI_Base
{
    enum Texts
    {
        ItemNameText,
        PriceText,
        PurchaseText,

    }
    enum Images
    {
        ItemImage
    }
    enum Buttons
    {
        BuyButton
    }

    private int rewardID = 0;

    private void Awake()
    {
        Init();
    }
    public override bool Init()
    {

        if(base.Init() == false)
        {
            return false;
        }
        BindText(typeof(Texts));
        BindButton(typeof(Buttons));
        BindImage(typeof(Images));

        GetButton((int)Buttons.BuyButton).gameObject.BindEvent(() =>
        {
            InAppPurchsing();
            //Managers.Game.Reward(rewardID);

        });

        return true;
    }
    public void Setting(ShopSO shopSo)
    {
        switch (shopSo.id)
        {
            case 1:
                if (Managers.Game.AdRemove == true)
                {
                    gameObject.SetActive(false);
                    return;
                }
            break;
            case 3:
                if (Managers.Game.AdRemove == true)
                {
                    gameObject.SetActive(false);
                    return;
                }
            break;
            default:
                break;
        }
        
        GetImage((int)Images.ItemImage).sprite = Managers.Resource.Load<Sprite>(shopSo.item_icon);
        GetText((int)Texts.ItemNameText).text = Utils.Localization(shopSo.exclusive_text);
        GetText((int)Texts.PriceText).text = Utils.Localization(shopSo.item_price);
        GetText((int)Texts.PurchaseText).text = Utils.Localization((int)Define.TextType.UI_Shop_Purchase);



        rewardID = shopSo.exclusive_item;
        GetText((int)Texts.PriceText).text = string.Format("{0} {1}", Managers.Iap.GetProduct(rewardID.ToString()).metadata.localizedPrice, Managers.Iap.GetProduct(rewardID.ToString()).metadata.isoCurrencyCode);
    }

    public void InAppPurchsing()
    {
        //var category = Managers.Data.reward_Table.GetRewardSO(rewardID).reward_category;
        //if (category == 5 || category == 6)
        //    gameObject.SetActive(false);

        //Managers.Game.Reward(rewardID);
        Debug.Log($"InAppPurcasing button {rewardID.ToString()}");
        Managers.Iap.Purchase(rewardID.ToString());
        
    }
}
