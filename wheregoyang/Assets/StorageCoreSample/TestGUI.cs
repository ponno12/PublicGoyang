using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using CoreLogCollector.DataModel.Models.Enums;
using UnityEngine.UI;

public class TestGUI : MonoBehaviour
{
	public Text LogText;
	public InputField ServerIP;
	public InputField AuthKey;
	public InputField TraceLog;

    private void Awake()
    {
		Screen.orientation = ScreenOrientation.Portrait;
		//		Screen.SetResolution(720, 1280, true);

		Application.logMessageReceivedThreaded += Application_logMessageReceived;

		Log("SDK 초기화...");
		StorageCoreManager.GetInstance ().GetApi ();
		Log("SDK 초기화 성공");

		//Log(StorageCoreManager.GetDeviceModel());
		//Log(StorageCoreManager.GetDeviceID());

		//ServerIP.text = StorageCoreManager.GetInstance().serverIp;
		//AuthKey.text = StorageCoreManager.GetInstance().authKey;
    }

	private void OnDestroy()
	{
		Application.logMessageReceivedThreaded -= Application_logMessageReceived;
	}

	void Update ()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			if (Input.GetKey(KeyCode.Escape))
			{
				Application.Quit();
				return;
			}
		}
	}

	public bool CheckServerIpAuthKey()
    {
		// 서버주소,인증키 입력창 비어있으면
		if (ServerIP.text.Trim().Equals("") || AuthKey.text.Trim().Equals(""))
        {
			LogClear();
			Log("서버주소 또는 인증키가 비어있습니다.");
			Log("입력후 InitSDK 진행후 다시 시도해주세요.");
			return false;
		}

		// 기존 sdk 초기화시 서버주소와 인증키가 같다면
		if (!StorageCoreManager.GetInstance().serverIp.Equals(ServerIP.text) || !StorageCoreManager.GetInstance().authKey.Equals(AuthKey.text))
        {
			LogClear();
			Log("서버주소 또는 인증키 변경이 있습니다.");
			Log("InitSDK 진행후 다시 시도해주세요.");
			return false;
		}

		return true;
    }

	public void InitSDK()
    {
		if (ServerIP.text.Trim().Equals("") || AuthKey.text.Trim().Equals(""))
		{
			LogClear();
			Log("서버주소 또는 인증키가 비어있습니다.");
			return;
		}

		LogClear();
		Log("SDK 초기화...");
		StorageCoreManager.GetInstance().InitApi(ServerIP.text, AuthKey.text);
		Log("SDK 초기화 성공");
	}
		
	public void Login()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("Send Login...");

		//Send Login
		StorageCoreManager.GetInstance ().GetApi ().ConnectInfos (ConnectType.APP, "Login", FlowType.IN);

		Log ("Send Login 성공");
	}

	public void Logout()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("Send Logout...");

		//Send Logout
		StorageCoreManager.GetInstance ().GetApi ().ConnectInfos (ConnectType.APP, "Logout", FlowType.OUT);

		Log ("Send Logout 성공");
	}

	public void ContentActInfos()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("ContentActInfos...");

		StorageCoreManager scManager = StorageCoreManager.GetInstance ();

		//Partner List Init
		scManager.ClearPartnersInfo ();
        scManager.AddPartnersInfo ("1000", "2", 100, "1001", 10, 50, PartnerType.GUILD);
        scManager.AddPartnersInfo ("1000", "3", 105, "1002", 11, 55, PartnerType.ETC);

		//WearItem List Init
		scManager.ClearWearItemInfos ();
		scManager.AddWearItemInfos ("PartnerID", "1", "1", "1", "A", 1, "Helmet");
        scManager.AddWearItemInfos ("PartnerID", "2", "1", "1", "B", 1, "Shield");

		//Skill List Init
		scManager.ClearSkillInfos ();
        scManager.AddSkillInfos ("PartnerID", 100, 10, "Fire Ball", "Magic");
        scManager.AddSkillInfos ("PartnerID", 50, 5, "ICE Ball", "Magic");

		//List Init
		scManager.ClearItemInfos ();
        scManager.AddItemInfos ("PartnerID", 10, 4, "Potion");
        scManager.AddItemInfos ("PartnerID", 1, 5, "Mana Potion");

		//List Init
		scManager.ClearEnemyInfos ();
        scManager.AddEnemyInfos ("PartnerID", 40, 10, "1001", 2, 10);
        scManager.AddEnemyInfos ("PartnerID", 50, 20, "1002", 3, 20);

		//Send ContentActInfos
		scManager.GetApi ().ContentActInfos (StageType.STAGE, "StageName01", 
            AutoType.AUTO, "StageGrade", "StageResultGrade", 100, ResultType.SUCCESS, 
			scManager.GetPartnersInfo (), 100, 100, scManager.GetWearItemInfos (), 
			scManager.GetSkillInfos (), scManager.GetItemInfos (), 10, 
			scManager.GetEnemyInfos ());

		Log ("ContentActInfos 성공");
	}

	public void AdPerformInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("AdPerformInfo...");

		StorageCoreManager scManager = StorageCoreManager.GetInstance ();

		//Partner List Init
		scManager.ClearJoinContents ();
		scManager.AddJoinContents (1, 10, 2);
		scManager.AddJoinContents (2, 12, 1);

		//Send AdPerformInfo
		StorageCoreManager.GetInstance ().GetApi ().AdPerformInfos (ContentType.EVENT, AdsActType.IMPRESSION, 
			"promotecontentname", "promotecontent", "promotejoinkey", scManager.GetJoinContents (), "referrerPageaName");

		Log ("AdPerformInfo 성공");
	}

	public void FileDownloadInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("FileDownloadInfo...");

		StorageCoreManager.GetInstance ().GetApi ().FileDownloadInfos ("FileName", 1, "FileVersion", "ErrorMessage");

		Log ("FileDownloadInfo 성공");
	}

	public void InstallInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("InstallInfo...");

        StorageCoreManager.GetInstance ().GetApi ().InstallInfos (InstallType.INSTALL, StorageCoreManager.GetReferrerName(), "APPVersion", StateType.FINISH, ResultType.SUCCESS, "InstallErrorMessage", "");

		Log ("InstallInfo 성공");
	}

	public void FriendshipInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("FriendshipInfo...");

		StorageCoreManager.GetInstance ().GetApi ().FriendshipInfos (RequestType.ASK, "FriendMemberId", "TestCharID", "FriendNickName", "FriendCharID", 1);

		Log ("FriendshipInfo 성공");
	}

	public void ItemChangeInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("ItemChangeInfo...");

		StorageCoreManager scManager = StorageCoreManager.GetInstance ();
		//List Init
		scManager.ClearItemChangeInfos ();
		scManager.AddItemChangeInfos (1, "B", 2, 1, "Wood Shield", "1001", "MoneyCode", "MoneyName", 100);
		scManager.AddItemChangeInfos (1, "A", 2, 1, "Iron Shield", "1002", "MoneyCode", "MoneyName", 100);

        //ItemChangeInfoList
        scManager.ClearItemChangeInfoList();
        scManager.AddItemChangeInfoList(FlowType.IN, ChangeType.BUY, "ChangeDetail1", "ContentName", "ContentCode",
                                                                     scManager.GetItemChangeInfos());
        scManager.AddItemChangeInfoList(FlowType.IN, ChangeType.COLLECT, "ChangeDetail2", "ContentName", "ContentCode",
                                                                     scManager.GetItemChangeInfos());
        scManager.AddItemChangeInfoList(FlowType.OUT, ChangeType.COUPON, "ChangeDetail3", "ContentName", "ContentCode",
                                                                     scManager.GetItemChangeInfos());
        scManager.AddItemChangeInfoList(FlowType.OUT, ChangeType.DEAL, "ChangeDetail4", "ContentName", "ContentCode",
                                                                     scManager.GetItemChangeInfos());
        scManager.AddItemChangeInfoList(FlowType.IN, ChangeType.ETC, "ChangeDetail5", "ContentName", "ContentCode",
                                                                     scManager.GetItemChangeInfos(), "ChangeName");

        //Send ItemChangeInfo
        StorageCoreManager.GetInstance ().GetApi ().ItemChangeInfos (scManager.GetItemChangeInfoList());

		Log ("ItemChangeInfo 성공");
	}

	public void VMoneyChangeInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("VMoneyChangeInfo...");

        StorageCoreManager scManager = StorageCoreManager.GetInstance();

        //VMoneyChangeInfoList
        scManager.ClearVMoneyChangeInfoList();
        scManager.AddVMoneyChangeInfoList(FlowType.IN, "MoneyName", MoneyChangeType.INIT,
            "MoneyChangeDetail1", "ContentName", "ContentCode", MoneyType.EXP, 1000, 50000);
        scManager.AddVMoneyChangeInfoList(FlowType.IN, "MoneyName", MoneyChangeType.DEAL,
            "MoneyChangeDetail2", "ContentName", "ContentCode", MoneyType.EXP, 2000, 40000);
        scManager.AddVMoneyChangeInfoList(FlowType.IN, "MoneyName", MoneyChangeType.DISMANTLE,
            "MoneyChangeDetail3", "ContentName", "ContentCode", MoneyType.EXP, 3000, 30000);
        scManager.AddVMoneyChangeInfoList(FlowType.IN, "MoneyName", MoneyChangeType.EVENTREWARD,
            "MoneyChangeDetail4", "ContentName", "ContentCode", MoneyType.EXP, 4000, 20000);
        scManager.AddVMoneyChangeInfoList(FlowType.IN, "MoneyName", MoneyChangeType.ETC,
            "MoneyChangeDetail5", "ContentName", "ContentCode", MoneyType.EXP, 5000, 10000, "MoneyChangeName");

        //Send VMoneyChangeInfo
        StorageCoreManager.GetInstance ().GetApi ().VMoneyChangeInfos (scManager.GetVMoneyChangeInfoList());

		Log ("VMoneyChangeInfo 성공");
	}

	public void ResourceChangeInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("ResourceChangeInfo...");

		//Send ResourceChangeInfo
		StorageCoreManager.GetInstance ().GetApi ().ResourceChangeInfos (ObjectType.ITEM, "UniqueCode", 2,
            "Name", "TargetUniqueCode", "TargetSeqCode", "TargetName", ChangeActType.LEVEL, "1", "2", "BeforeLevelDesc", "AfterLevelDesc", ResultType.SUCCESS, "MoneyCode", "MoneyName", 100);

		Log ("ResourceChangeInfo 성공");
	}

	public void BuyInfo()
	{
		if (!CheckServerIpAuthKey()) return;

		LogClear ();
		Log ("BuyInfo...");

		System.DateTime today = System.DateTime.Now;
		//Send BuyInfo
		StorageCoreManager.GetInstance ().GetApi ().BuyInfos ("OrderNO", "GoodsCode", PurchaseType.PURCHARSE, 
			"ItemCode", "ItemName", 100, CurrencyType.VND, 100.99f, ToolCodeType.CARD, today, today.AddDays (10), 
			"ReceiveMemberID", 100, ResultType.SUCCESS, "PayResultMessage");

		Log ("BuyInfo 성공");
	}

	private void Application_logMessageReceived(string condition, string stackTrace, LogType type)
	{
		DoOnMainThread.ExecuteOnMainThread.Enqueue(() =>
		{
			string log = "[" + type + "] " + condition;// + " " + stackTrace;

			TraceLog.text = log + "\n\n" + TraceLog.text;

			TraceLog.MoveTextStart(false);
		});
	}

	void Log(string log)
	{
		LogText.text += log + "\n";
	}

	void LogClear()
	{
		LogText.text = "";
	}
   
}