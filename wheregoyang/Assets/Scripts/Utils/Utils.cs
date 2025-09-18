using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Utils
{
	public static T GetOrAddComponent<T>(GameObject go) where T : UnityEngine.Component
	{
		T component = go.GetComponent<T>();
		if (component == null)
			component = go.AddComponent<T>();
		return component;
	}

	public static GameObject FindChild(GameObject go, string name = null, bool recursive = false)
	{
		Transform transform = FindChild<Transform>(go, name, recursive);
		if (transform == null)
			return null;

		return transform.gameObject;
	}

	public static T FindChild<T>(GameObject go, string name = null, bool recursive = false) where T : UnityEngine.Object
	{
		if (go == null)
			return null;

		if (recursive == false)
		{
			for (int i = 0; i < go.transform.childCount; i++)
			{
				Transform transform = go.transform.GetChild(i);
				if (string.IsNullOrEmpty(name) || transform.name == name)
				{
					T component = transform.GetComponent<T>();
					if (component != null)
						return component;
				}
			}
		}
		else
		{
			foreach (T component in go.GetComponentsInChildren<T>())
			{
				if (string.IsNullOrEmpty(name) || component.name == name)
					return component;
			}
		}

		return null;
	}

	public static Vector2 GenerateMonsterSpawnPosition(Vector2 characterPosition, float minDistance = 10.0f, float maxDistance = 20.0f)
	{
		float angle = Random.Range(0, 360) * Mathf.Deg2Rad;
		float distance = Random.Range(minDistance, maxDistance);

		float xDist = Mathf.Cos(angle) * distance;
		float yDist = Mathf.Sin(angle) * distance;

		Vector2 spawnPosition = characterPosition + new Vector2(xDist, yDist);

		return spawnPosition;
	}


	// 이것도 일단 미루는건가?? 미룬 부분들 언제 다하지
	
	public static string Localization(int id)
	{
		// 한국어 아니면 영어반환
		if(Managers.Game._gameData.language == (int)SystemLanguage.Korean)
		{
            return Managers.Data.textName_Table.GetNameSO(id).text_kr;
		}
		else
		{
            return Managers.Data.textName_Table.GetNameSO(id).text_eng;
        }
	}

	public static string ImageLocalization(string name)
	{
		string localName;
        if (Managers.Game._gameData.language == (int)SystemLanguage.Korean)
        {
            localName = name +"_kr";
			return localName;
        }
        else
        {
            localName = name + "_en";
            return localName;
        }
	}

}
