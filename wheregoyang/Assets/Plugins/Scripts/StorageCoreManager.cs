using UnityEngine;
using CoreLogCollector.DataModel.Models.Enums;
using CoreLogCollector.DataModel.Util;
using CoreLogCollector.DataModel.Models.NestedObject;
using CoreLogCollector.DataModel.Models;
using System.Collections.Generic;
using System.Runtime.InteropServices;

using System.Net.Sockets;
using System.Net.NetworkInformation;

public class StorageCoreManager : MonoBehaviour
{
    public string serverIp, authKey, gameVersion, channelCode, channelID, memberID, nickName,charID;

    static StorageCoreManager _instance;
	StorageCoreApi m_api;

    void Awake()
    {
		_instance = this;
		DontDestroyOnLoad(gameObject);

        //안드로이드 레퍼러 수집 = 최대한 빠른 시점에 호출하자.
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaObject nativePlugin = new AndroidJavaObject("com.coresight.storagecoresdk.NativePlugin");
        AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject activity = jclass.GetStatic<AndroidJavaObject>("currentActivity");
        nativePlugin.Call("setActivity", activity);

        nativePlugin.Call("CollectReferrer");
#endif

        //API Init
        InitApi(serverIp, authKey);

		//Set Account Level
		//m_api.SetAccountLevel(1);
		//When Character Change
		//m_api.SetCharacterID("TestCharID");
    }

    public static StorageCoreManager GetInstance()
    {
        if (_instance == null)
        {
            _instance = new GameObject("StorageCoreManager").AddComponent<StorageCoreManager>();
        }
        return _instance;
    }

    public void InitApi(string server, string key)
    {
        serverIp = server;
        authKey = key;

        m_api = new StorageCoreApi(serverIp, authKey, gameVersion, channelCode, channelID, memberID, charID, nickName,
                                    GetContryCode(),
                                #if UNITY_EDITOR
                                    "UnityEditor",
                                #else
                                    #if UNITY_IOS
									    "iOS",
                                    #elif UNITY_ANDROID
									    "Android",
                                    #elif UNITY_STANDALONE_WIN
                                        "Windows",
                                    #elif UNITY_STANDALONE_OSX
                                        "OSX",
                                    #else
                                        "UnityEditor",
                                    #endif
                                #endif
                                    GetOSVersion(),
                                    GetDeviceID(),
                                    GetDeviceModel(),
                                    GetIpAddress());
    }

    public StorageCoreApi GetApi()
    {
        return m_api;
    }

#region Api Usages

    public List<JoinContent> joinContents = new List<JoinContent>();

    public void ClearJoinContents()
    {
        joinContents.Clear();
    }
    
    public void AddJoinContents(int JoinChoice, int JoinLevel, int JoinStep)
    {
        JoinContent joinContent = new JoinContent();
        joinContent.JoinChoice = JoinChoice;
        joinContent.JoinLevel = JoinLevel;
        joinContent.JoinStep = JoinStep;
        joinContents.Add(joinContent);
    }
    public List<JoinContent> GetJoinContents()
    {
        return joinContents;
    }

    private List<ItemsInfo> itemChangeInfos = new List<ItemsInfo>();

    public void ClearItemChangeInfos()
    {
        itemChangeInfos.Clear();
    }
    
    public void AddItemChangeInfos(int ItemAmount,string ItemGrade, byte ItemImputeType,int ItemLevel,string ItemName,string ItemUniqueCode, string MoneyCode, string MoneyName, int MoneyAmount)
    {
        ItemsInfo iteminfo = new ItemsInfo();
        iteminfo.ItemAmount = ItemAmount;
        iteminfo.ItemGrade = ItemGrade;
        iteminfo.ItemImputeType = ItemImputeType;
        iteminfo.ItemLevel = ItemLevel;
        iteminfo.ItemName = ItemName;
        iteminfo.ItemUniqueCode = ItemUniqueCode;
        iteminfo.MoneyCode = MoneyCode;
        iteminfo.MoneyName = MoneyName;
        iteminfo.MoneyAmount = MoneyAmount;
        itemChangeInfos.Add(iteminfo);
    }

    public List<ItemsInfo> GetItemChangeInfos()
    {
        return itemChangeInfos;
    }

    public List<PartnersInfo> contentActPartnersInfos = new List<PartnersInfo>();

    public void ClearPartnersInfo()
    {
        contentActPartnersInfos.Clear();
    }

    public void AddPartnersInfo(string MemberID, string PartnerCharUQCode, int PartnerHP, string PartnerID, int PartnerLevel, int PartnerMP, PartnerType PartnerType)
    {
        PartnersInfo partnersInfo = new PartnersInfo();
        partnersInfo.MemberID = MemberID;
        partnersInfo.PartnerCharUQCode = PartnerCharUQCode;
        partnersInfo.PartnerHP = PartnerHP;
        partnersInfo.PartnerID = PartnerID;
        partnersInfo.PartnerLevel = PartnerLevel;
        partnersInfo.PartnerMP = PartnerMP;
        partnersInfo.PartnerType = PartnerType;
        contentActPartnersInfos.Add(partnersInfo);
    }

    public List<PartnersInfo> GetPartnersInfo()
    {
        return contentActPartnersInfos;
    }
    
    public List<WearItemInfo> WearItemInfos = new List<WearItemInfo>();
    public void ClearWearItemInfos()
    {
        WearItemInfos.Clear();
    }

    public void AddWearItemInfos(string PartnerID, string ItemCode, string ItemDeckCode, string ItemDeckName, string ItemGrade, int ItemLevel, string ItemName)
    {
        WearItemInfo wearIteminfo = new WearItemInfo();
        wearIteminfo.PartnerID = PartnerID;
        wearIteminfo.ItemCode = ItemCode;
        wearIteminfo.ItemDeckCode = ItemDeckCode;
        wearIteminfo.ItemDeckName = ItemDeckName;
        wearIteminfo.ItemGrade = ItemGrade;
        wearIteminfo.ItemLevel = ItemLevel;
        wearIteminfo.ItemName = ItemName;
        WearItemInfos.Add(wearIteminfo);
    }

    public List<WearItemInfo> GetWearItemInfos()
    {
        return WearItemInfos;
    }
    
    public List<SkillInfo> SkillInfos = new List<SkillInfo>();

    public void ClearSkillInfos()
    {
        SkillInfos.Clear();
    }

    public void AddSkillInfos(string PartnerID, int SkillDamage, int SkillDuration, string SkillName, string SkillType)
    {
        SkillInfo skillinfo = new SkillInfo();
        skillinfo.PartnerID = PartnerID;
        skillinfo.SkillDamage = SkillDamage;
        skillinfo.SkillDuration = SkillDuration;
        skillinfo.SkillName = SkillName;
        skillinfo.SkillType = SkillType;
        SkillInfos.Add(skillinfo);
    }
    public List<SkillInfo> GetSkillInfos()
    {
        return SkillInfos;
    }

    public List<ItemInfo> ItemInfos = new List<ItemInfo>();

    public void ClearItemInfos()
    {
        ItemInfos.Clear();
    }

    public void AddItemInfos(string PartnerID, int ItemAmount, int ItemDuration, string ItemName)
    {
        ItemInfo iteminfo = new ItemInfo();
        iteminfo.PartnerID = PartnerID;
        iteminfo.ItemAmount = ItemAmount;
        iteminfo.ItemDuration = ItemDuration;
        iteminfo.ItemName = ItemName;
        ItemInfos.Add(iteminfo);
    }
    public List<ItemInfo> GetItemInfos()
    {
        return ItemInfos;
    }
    public List<EnemyInfo> EnemyInfos = new List<EnemyInfo>();
    public List<EnemyInfo> GetEnemyInfos()
    {
        return EnemyInfos;
    }
    public void ClearEnemyInfos()
    {
        EnemyInfos.Clear();
    }
    
    public void AddEnemyInfos(string PartnerID, int EnemyAttack,int EnemyDefense,string EnemyID,int EnemyLevel,int EnemyStamina)
    {
        EnemyInfo enemyInfo = new EnemyInfo();
        enemyInfo.PartnerID = PartnerID;
        enemyInfo.EnemyAttack = EnemyAttack;
        enemyInfo.EnemyDefense = EnemyDefense;
        enemyInfo.EnemyID = EnemyID;
        enemyInfo.EnemyLevel = EnemyLevel;
        enemyInfo.EnemyStamina = EnemyStamina;
        EnemyInfos.Add(enemyInfo);
    }

    public List<ItemChangeInfo> ItemChangeInfoList = new List<ItemChangeInfo>();
    public List<ItemChangeInfo> GetItemChangeInfoList()
    {
        return ItemChangeInfoList;
    }
    public void ClearItemChangeInfoList()
    {
        ItemChangeInfoList.Clear();
    }

    public void AddItemChangeInfoList(FlowType ItemFlowType, ChangeType ItemChangeType, string ChangeDetail, string ContentName, string ContentCode, IEnumerable<ItemsInfo> ItemsInfo, string ChangeName = "")
    {
        ItemChangeInfo itemChangeInfo = new ItemChangeInfo();
        itemChangeInfo.ItemFlowType = ItemFlowType;
        itemChangeInfo.ItemChangeType = ItemChangeType;
        itemChangeInfo.ChangeDetail = ChangeDetail;
        itemChangeInfo.ContentName = ContentName;
        itemChangeInfo.ContentCode = ContentCode;
        itemChangeInfo.ItemsInfo = ItemsInfo;
        itemChangeInfo.ChangeName = ChangeName;

        ItemChangeInfoList.Add(itemChangeInfo);
    }

    public List<VMoneyChangeInfo> VMoneyChangeInfoList = new List<VMoneyChangeInfo>();
    public List<VMoneyChangeInfo> GetVMoneyChangeInfoList()
    {
        return VMoneyChangeInfoList;
    }
    public void ClearVMoneyChangeInfoList()
    {
        VMoneyChangeInfoList.Clear();
    }

    public void AddVMoneyChangeInfoList(FlowType MoneyFlowType, string MoneyName, MoneyChangeType MoneyChangeType, string MoneyChangeDetail, string ContentName, string ContentCode, MoneyType MoneyType, long Amount, long HoldAmount, string MoneyChangeName = "")
    {
        VMoneyChangeInfo vmoneyChangeInfo = new VMoneyChangeInfo();
        vmoneyChangeInfo.MoneyFlowType = MoneyFlowType;
        vmoneyChangeInfo.MoneyName = MoneyName;
        vmoneyChangeInfo.MoneyChangeType = MoneyChangeType;
        vmoneyChangeInfo.MoneyChangeDetail = MoneyChangeDetail;
        vmoneyChangeInfo.ContentName = ContentName;
        vmoneyChangeInfo.ContentCode = ContentCode;
        vmoneyChangeInfo.MoneyType = MoneyType;
        vmoneyChangeInfo.Amount = Amount;
        vmoneyChangeInfo.HoldAmount = HoldAmount;
        vmoneyChangeInfo.MoneyChangeName = MoneyChangeName;

        VMoneyChangeInfoList.Add(vmoneyChangeInfo);
    }

    //public void SendConnectInfos_Login_APP()
    //{
    //    //유저 로그인
    //    strLog = m_api.ConnectInfos(ConnectType.APP, "Login", FlowType.IN);
    //}

    //public void SendConnectInfos_LogOut_APP()
    //{
    //    //유저 로그아웃
    //    strLog = m_api.ConnectInfos(ConnectType.APP, "Logout", FlowType.OUT);
    //}

    public void SendContentActInfos()
    {
        List<PartnersInfo> partnersInfos = new List<PartnersInfo>();
        PartnersInfo partnersInfo = new PartnersInfo();
        partnersInfo.MemberID = "123456";
        partnersInfos.Add(partnersInfo);

        List<WearItemInfo> wearItemInfos = new List<WearItemInfo>();
        WearItemInfo wearItemInfo = new WearItemInfo();
        wearItemInfo.ItemCode = "10001";
        wearItemInfos.Add(wearItemInfo);

        List<SkillInfo> skillInfos = new List<SkillInfo>();
        SkillInfo skillInfo = new SkillInfo();
        skillInfo.SkillName = "skill1";
        skillInfos.Add(skillInfo);

        List<ItemInfo> itemInfos = new List<ItemInfo>();
        ItemInfo itemInfo = new ItemInfo();
        itemInfo.ItemName = "Item10001";
        itemInfos.Add(itemInfo);

        List<EnemyInfo> enemyInfos = new List<EnemyInfo>();
        EnemyInfo enemyInfo = new EnemyInfo();
        enemyInfo.EnemyID = "Enemy10001";
        enemyInfos.Add(enemyInfo);

        StorageCoreManager.GetInstance().GetApi().ContentActInfos(StageType.STAGE, "StageName01", AutoType.AUTO, "StageGrade", "StageResultGrade", 100, ResultType.SUCCESS, partnersInfos, 100, 100, wearItemInfos,
        skillInfos, itemInfos, 10, enemyInfos);

    }

    public void SendAdPerformInfos()
    {
        List<JoinContent> joinContents = new List<JoinContent>();
        JoinContent joinContent = new JoinContent();
        joinContent.JoinChoice = 1;
        joinContent.JoinLevel = 1;
        joinContent.JoinStep = 1;
        joinContents.Add(joinContent);

        m_api.AdPerformInfos(ContentType.EVENT, AdsActType.IMPRESSION, "promotecontentname", "promotecontent", "promotejoinkey", joinContents, "referrerPageaName");
    }

    public void SendFileDownloadInfos()
    {
        m_api.FileDownloadInfos("FileName", 1, "FileVersion", "ErrorMessage");
    }

    public void SendInstallInfos()
    {
        m_api.InstallInfos(InstallType.INSTALL, GetReferrerName(), "APPVersion", StateType.FINISH, ResultType.SUCCESS, "InstallErrorMessage", "");
    }

    public void SendFriendshipInfos()
    {
        m_api.FriendshipInfos(RequestType.ASK, "FriendMemberId","TestCharID", "FriendNickName","FriendCharID", 1);
    }

    public void SendItemChangeInfos()
    {
        List<ItemsInfo> items = new List<ItemsInfo>();
        ItemsInfo item = new ItemsInfo();
        item.ItemUniqueCode = "123";
        items.Add(item);

        m_api.ItemChangeInfos(FlowType.IN, ChangeType.ETC, "ChangeDetail", "ContentName", "ContentCode", items, "ChangeName");
    }

    public void SendVMoneyChangeInfos()
    {
        m_api.VMoneyChangeInfos(FlowType.IN, "MoneyName", MoneyChangeType.ETC, "MoneyChangeDetail", "ContentName", "ContentCode", MoneyType.MILEAGE, 1000, 10000, "MoneyChangeName");
    }

    public void SendResourceChangeInfos()
    {
        m_api.ResourceChangeInfos(ObjectType.ITEM, "UniqueCode", 2, "Name", "TargetUniqueCode", "TargetSeqCode", "TargetName", ChangeActType.LEVEL, "1", "2", "BeforeLevelDesc", "AfterLevelDesc", ResultType.SUCCESS, "MoneyCode", "MoneyName", 100);
    }

    public void SendBuyInfos()
    {
			m_api.BuyInfos("OrderNO", "GoodsCode", PurchaseType.PURCHARSE, "ItemCode", "ItemName", 100, CurrencyType.VND, 100.99f, ToolCodeType.CARD, System.DateTime.Now, System.DateTime.Today, "ReceiveMemberID", 100, ResultType.SUCCESS, "PayResultMessage");
    }


    #endregion

#if UNITY_IOS && !UNITY_EDITOR

    public static string GetIpAddress() 
    { 
        return GetIP();
    }

	public static string GetDeviceModel()
    {
        return SystemInfo.deviceModel;
    }

	[DllImport("__Internal")]
	public extern static string GetDeviceID();

	[DllImport("__Internal")]
	public extern static string GetContryCode();

	[DllImport("__Internal")]
	public extern static string GetOSVersion();

	[DllImport("__Internal")]
	public extern static string GetReferrerName();


#elif UNITY_ANDROID && !UNITY_EDITOR

    public static string GetIpAddress()
    {
        AndroidJavaObject nativePlugin = new AndroidJavaObject("com.coresight.storagecoresdk.NativePlugin");
        AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject activity = jclass.GetStatic<AndroidJavaObject>("currentActivity");
        nativePlugin.Call("setActivity", activity);

        return nativePlugin.Call<string> ("GetIpAddress");
    }

    public static string GetDeviceModel()
	{
		AndroidJavaObject nativePlugin = new AndroidJavaObject("com.coresight.storagecoresdk.NativePlugin");
		AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject activity = jclass.GetStatic<AndroidJavaObject>("currentActivity");
		nativePlugin.Call("setActivity", activity);

		return nativePlugin.Call<string> ("GetDeviceModel");
	}

    public static string GetDeviceID()
	{
		AndroidJavaObject nativePlugin = new AndroidJavaObject("com.coresight.storagecoresdk.NativePlugin");
		AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject activity = jclass.GetStatic<AndroidJavaObject>("currentActivity");
		nativePlugin.Call("setActivity", activity);

		return nativePlugin.Call<string> ("GetDeviceID");
	}

    public static string GetContryCode()
	{
		AndroidJavaObject nativePlugin = new AndroidJavaObject("com.coresight.storagecoresdk.NativePlugin");
		AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject activity = jclass.GetStatic<AndroidJavaObject>("currentActivity");
		nativePlugin.Call("setActivity", activity);

		return nativePlugin.Call<string> ("GetContryCode");
	}

    public static string GetOSVersion()
	{
		AndroidJavaObject nativePlugin = new AndroidJavaObject("com.coresight.storagecoresdk.NativePlugin");
		AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject activity = jclass.GetStatic<AndroidJavaObject>("currentActivity");
		nativePlugin.Call("setActivity", activity);

		return nativePlugin.Call<string> ("GetOSVersion");
	}

    public static string GetReferrerName()
	{
		AndroidJavaObject nativePlugin = new AndroidJavaObject("com.coresight.storagecoresdk.NativePlugin");
		AndroidJavaClass jclass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject activity = jclass.GetStatic<AndroidJavaObject>("currentActivity");
		nativePlugin.Call("setActivity", activity);

		return nativePlugin.Call<string> ("GetReferrerName");
	}

#else
    public static string GetIpAddress() { return GetIP(); }
    public static string GetDeviceModel() { return SystemInfo.deviceName; }
    public static string GetDeviceID() { return SystemInfo.deviceUniqueIdentifier; }
    public static string GetContryCode() { return GetCountryCodeByLanguage(Application.systemLanguage); }
    public static string GetOSVersion() { return SystemInfo.operatingSystem; }
    public static string GetReferrerName() { return "organic"; }

    //Unity Player용 ContryCode
    private static readonly Dictionary<SystemLanguage, string> COUTRY_CODES = new Dictionary<SystemLanguage, string>()
    {
        { SystemLanguage.Afrikaans, "ZAF" },
        { SystemLanguage.Arabic    , "SAU" },
        { SystemLanguage.Basque    , "USA" },
        { SystemLanguage.Belarusian    , "BLR" },
        { SystemLanguage.Bulgarian    , "BEN" },
        { SystemLanguage.Catalan    , "ESP" },
        { SystemLanguage.Chinese    , "CHN" },
        { SystemLanguage.Czech    , "HKG" },
        { SystemLanguage.Danish    , "DNK" },
        { SystemLanguage.Dutch    , "BEL" },
        { SystemLanguage.English    , "USA" },
        { SystemLanguage.Estonian    , "EST" },
        { SystemLanguage.Faroese    , "FRO" },
        { SystemLanguage.Finnish    , "FIN" },
        { SystemLanguage.French    , "FRA" },
        { SystemLanguage.German    , "DEU" },
        { SystemLanguage.Greek    , "GRC" },
        { SystemLanguage.Hebrew    , "ISR" },
        { SystemLanguage.Icelandic    , "ISL" },
        { SystemLanguage.Indonesian    , "IDN" },
        { SystemLanguage.Italian    , "ITA" },
        { SystemLanguage.Japanese    , "JPN" },
        { SystemLanguage.Korean    , "KOR" },
        { SystemLanguage.Latvian    , "LVA" },
        { SystemLanguage.Lithuanian    , "LTU" },
        { SystemLanguage.Norwegian    , "NOR" },
        { SystemLanguage.Polish    , "POL" },
        { SystemLanguage.Portuguese    , "PRT" },
        { SystemLanguage.Romanian    , "ROU" },
        { SystemLanguage.Russian    , "RUS" },
        { SystemLanguage.SerboCroatian    , "SRB" },
        { SystemLanguage.Slovak    , "SVK" },
        { SystemLanguage.Slovenian    , "SVN" },
        { SystemLanguage.Spanish    , "ESP" },
        { SystemLanguage.Swedish    , "SWE" },
        { SystemLanguage.Thai    , "THA" },
        { SystemLanguage.Turkish    , "TUR" },
        { SystemLanguage.Ukrainian    , "UKR" },
        { SystemLanguage.Vietnamese    , "VNM" },
        { SystemLanguage.ChineseSimplified    , "CHN" },
        { SystemLanguage.ChineseTraditional    , "CHN" },
        { SystemLanguage.Unknown    , "USA" },
        { SystemLanguage.Hungarian    , "HUN" },
    };

    private static string GetCountryCodeByLanguage(SystemLanguage language)
    {
        string result;
        if (COUTRY_CODES.TryGetValue(language, out result))
        {
            return result;
        }
        else
        {
            return COUTRY_CODES[SystemLanguage.Unknown];
        }
    }

#endif

    // PC Standalone / iOS용 IP주소 얻어오기 함수     
    public enum ADDRESSFAM
    {
        IPv4, IPv6
    }

    public static string GetIP(ADDRESSFAM Addfam = ADDRESSFAM.IPv4)
    {
        //Return null if ADDRESSFAM is Ipv6 but Os does not support it
        if (Addfam == ADDRESSFAM.IPv6 && !Socket.OSSupportsIPv6)
        {
            return null;
        }

        string output = "";

        foreach (NetworkInterface item in NetworkInterface.GetAllNetworkInterfaces())
        {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            NetworkInterfaceType _type1 = NetworkInterfaceType.Wireless80211;
            NetworkInterfaceType _type2 = NetworkInterfaceType.Ethernet;

            if ((item.NetworkInterfaceType == _type1 || item.NetworkInterfaceType == _type2) && item.OperationalStatus == OperationalStatus.Up)
#endif
            {
                foreach (UnicastIPAddressInformation ip in item.GetIPProperties().UnicastAddresses)
                {
                    //IPv4
                    if (Addfam == ADDRESSFAM.IPv4)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            output = ip.Address.ToString();
                        }
                    }

                    //IPv6
                    else if (Addfam == ADDRESSFAM.IPv6)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetworkV6)
                        {
                            output = ip.Address.ToString();
                        }
                    }
                }
            }
        }
        return output;
    }


}
