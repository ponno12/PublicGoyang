using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class Managers : MonoBehaviour
{
	static Managers s_instance;
	static bool s_init = false;

	#region Contents
	GameManager _game = new GameManager();
	ObjectManager _object = new ObjectManager();
	PoolManager _pool = new PoolManager();
	SpriteAtlas _atlas;

    public static GameManager Game { get { return Instance?._game; } }
	public static ObjectManager Object { get { return Instance?._object; } }
	public static PoolManager Pool { get { return Instance?._pool; } }
	public static SpriteAtlas Atlas { get { return Instance?._atlas; } set { Instance._atlas = value; } }
	#endregion

	#region Core
	DataManager _data = new DataManager();
	ResourceManager _resource = new ResourceManager();
	SceneManagerEx _scene = new SceneManagerEx();
	SoundManager _sound = new SoundManager();
	UIManager _ui = new UIManager();

	AdManager _ad;
	IapManager _iap;
	public static DataManager Data { get { return Instance?._data; } }
	public static ResourceManager Resource { get { return Instance?._resource; } }
	public static SceneManagerEx Scene { get { return Instance?._scene; } }
	public static SoundManager Sound { get { return Instance?._sound; } }
	public static UIManager UI { get { return Instance?._ui; } }

	public static AdManager Ad { get { return Instance?._ad; } }
	public static IapManager Iap { get { return Instance?._iap; } }
	#endregion

	public static Managers Instance
    {
        get
        {
			Init();
            return s_instance;
		}
	}
    private static void Init()
    {

        if (s_init == false)
        {
            s_init = true;

            GameObject go = GameObject.Find("@Managers");
            if (go == null)
            {
                go = new GameObject() { name = "@Managers" };
                go.AddComponent<Managers>();
            }

            DontDestroyOnLoad(go);
            s_instance = go.GetComponent<Managers>();
            s_instance._sound.Init();

            s_instance._atlas = new SpriteAtlas();
            s_instance._ad = go.AddComponent<AdManager>() as AdManager;
			s_instance._iap = go.AddComponent<IapManager>();

        }

    }
    public static void AllClear()
	{
		Scene.Clear();
		Sound.Clear();
		//Object.Clear();
		UI.Clear();
		Scene.Clear();
		Pool.Clear();
	}
}
