using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;


public class IapManager : MonoBehaviour, IDetailedStoreListener
{

    [Header("Product ID")]
    public readonly string Package = "601";
    public readonly string AdRemove = "501";
    public readonly string DassPiece = "402";
    public readonly string Cash = "101";



    [Header("Cache")]
    private IStoreController storeController; //구매 과정을 제어하는 함수 제공자
    private IExtensionProvider storeExtensionProvider; //여러 플랫폼을 위한 확장 처리 제공자
    IGooglePlayStoreExtensions m_GooglePlayStoreExtensions;
    IAppleExtensions m_AppleExtensions;

    private void Awake()
    {
        // 초기화가 이미 되어있는건가?
        //return;
        //InitUnityIAP(); //Start 문에서 초기화 필수
    }

    /* Unity IAP를 초기화하는 함수 */
    public void InitUnityIAP()
    {
        ConfigurationBuilder builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        /* 구글 플레이 상품들 추가 */
        builder.AddProduct(Package, ProductType.NonConsumable, new IDs() { { Package, GooglePlay.Name }, { Package, MacAppStore.Name } } );
        builder.AddProduct(AdRemove, ProductType.NonConsumable, new IDs() { { AdRemove, GooglePlay.Name }, { AdRemove, MacAppStore.Name } });
        builder.AddProduct(DassPiece, ProductType.Consumable, new IDs() { { DassPiece, GooglePlay.Name }, { DassPiece, MacAppStore.Name } });
        builder.AddProduct(Cash, ProductType.Consumable, new IDs() { { Cash, GooglePlay.Name }, { Cash, MacAppStore.Name } });

        UnityPurchasing.Initialize(this, builder);
    }

    /* 구매하는 함수 */
    public void Purchase(string productId)
    {
        Product product = storeController.products.WithID(productId); //상품 정의

        if (product != null && product.availableToPurchase) //상품이 존재하면서 구매 가능하면
        {
            storeController.InitiatePurchase(product); //구매가 가능하면 진행
        }
        else //상품이 존재하지 않거나 구매 불가능하면
        {
            Debug.Log("상품이 없거나 현재 구매가 불가능합니다");
        }
    }
    public Product GetProduct(string _productId)
    {
        return storeController.products.WithID(_productId);
    }
    public void Restore()
    {
        m_AppleExtensions.RestoreTransactions(OnRestore);
    }
    void OnRestore(bool success, string error)
    {
        var restoreMessage = "";
        if (success)
        {
            // This does not mean anything was restored,
            // merely that the restoration process succeeded.
            restoreMessage = "Restore Successful";
        }
        else
        {
            // Restoration failed.
            restoreMessage = $"Restore Failed with error: {error}";
        }

        Debug.Log(restoreMessage);

    }
    #region Interface
    /* 초기화 성공 시 실행되는 함수 */
    public void OnInitialized(IStoreController controller, IExtensionProvider extension)
    {
        Debug.Log("초기화에 성공했습니다");

        storeController = controller;
        storeExtensionProvider = extension;
        m_GooglePlayStoreExtensions = extension.GetExtension<IGooglePlayStoreExtensions>();
        m_AppleExtensions = extension.GetExtension<IAppleExtensions>();

    }

    /* 초기화 실패 시 실행되는 함수 */
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.Log("초기화에 실패했습니다");
    }

    /* 구매에 실패했을 때 실행되는 함수 */
    public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
    {
        Debug.Log("구매에 실패했습니다");
    }

    /* 구매를 처리하는 함수 */
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        Debug.Log("구매에 성공했습니다");

        if (args.purchasedProduct.definition.id == AdRemove)
        {
            Debug.Log("501 구매에 성공");
            Managers.Game.Reward(501);

        }
        else if (args.purchasedProduct.definition.id == Package)
        {
            Debug.Log("601 구매에 성공");
            Managers.Game.Reward(601);
        }
        else if (args.purchasedProduct.definition.id == DassPiece)
        {
            Managers.Game.Reward(402);
            Debug.Log("402 구매에 성공");
        }
        else if (args.purchasedProduct.definition.id == Cash)
        {
            Managers.Game.Reward(101);
            Debug.Log("101 구매에 성공");


        }



        return PurchaseProcessingResult.Complete;
    }

    void IStoreListener.OnInitializeFailed(InitializationFailureReason error, string message)
    {
        //throw new System.NotImplementedException();
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        Debug.Log($"Purchase failed - Product: '{product.definition.id}'");

    }



    #endregion
}