using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System;
using Object = UnityEngine.Object;
using UnityEngine.U2D;

public class ResourceManager
{
	Dictionary<string, UnityEngine.Object> _resources = new Dictionary<string, UnityEngine.Object>();
	public T Load<T>(string key) where T : Object
	{

        if (typeof(T) == typeof(Sprite))
        {
			// 디폴트가 메인
            return Managers.Atlas.GetSprite(key) as T;
        }

        if (_resources.TryGetValue(key, out Object resource))
			return resource as T;

        
        return null;
	}

	public GameObject Instantiate(string key, Transform parent = null, bool pooling = false)
	{
		GameObject prefab = Load<GameObject>($"{key}");
		if (prefab == null)
		{
			Debug.Log($"Failed to load prefab : {key}");
			return null;
		}

		// Pooling
		if (pooling)
			return Managers.Pool.Pop(prefab);

		GameObject go = Object.Instantiate(prefab, parent);
		go.name = prefab.name;
		return go;
	}

	public void Destroy(GameObject go)
	{
		if (go == null)
			return;

		if (Managers.Pool.Push(go))
			return;

		Object.Destroy(go);
	}
    // 일반 리소스 버전
    //public void LoadAsync<T>(string key, Action<T> callback = null) where T : UnityEngine.Object
    //{
    //    // 캐시 확인.
    //    if (_resources.TryGetValue(key, out Object resource))
    //    {
    //        callback?.Invoke(resource as T);
    //        return;
    //    }

    //    // 로딩은 시작했지만 완료되지 않았다면, 콜백만 추가.
    //    if (_handles.ContainsKey(key))
    //    {
    //        _handles[key].Completed += (op) => { callback?.Invoke(op.Result as T); };
    //        return;
    //    }

    //    // 리소스 비동기 로딩 시작.
    //    _handles.Add(key, Addressables.LoadAssetAsync<T>(key));
    //    HandlesCount++;
    //    _handles[key].Completed += (op) =>
    //    {
    //        _resources.Add(key, op.Result as UnityEngine.Object);
    //        callback?.Invoke(op.Result as T);
    //        HandlesCount--;
    //    };
    //}

    #region 어드레서블
    public void LoadAsync<T>(string key, Action<T> callback = null) where T : UnityEngine.Object
	{
		// 캐시 확인.
		if (_resources.TryGetValue(key, out Object resource))
		{
			callback?.Invoke(resource as T);
			return;
		}

		string loadKey = key;
		if (key.Contains(".sprite"))
			loadKey = $"{key}[{key.Replace(".sprite", "")}]";

		// 리소스 비동기 로딩 시작.
		var asyncOperation = Addressables.LoadAssetAsync<T>(loadKey);
		asyncOperation.Completed += (op) =>
		{
			_resources.Add(key, op.Result);
			callback?.Invoke(op.Result);
		};
	}
	public void LoadAllAsync<T>(string label, Action<string, int, int> callback) where T : UnityEngine.Object
	{
		var opHandle = Addressables.LoadResourceLocationsAsync(label, typeof(T));
		opHandle.Completed += (op) =>
		{
			int loadCount = 0;
			int totalCount = op.Result.Count;

			foreach (var result in op.Result)
			{
				LoadAsync<T>(result.PrimaryKey, (obj) =>
				{
					loadCount++;
					callback?.Invoke(result.PrimaryKey, loadCount, totalCount);
				});
			}
		};
	}
	public void SettingAtlas()
	{
		Debug.Log("메인 아틀라스 설정 완료");
		Managers.Atlas = Load<SpriteAtlas>("MainAtlas");
	}
	#endregion
}
