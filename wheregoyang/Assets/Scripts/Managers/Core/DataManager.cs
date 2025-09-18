using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public interface ILoader<Key, Value>
{
    Dictionary<Key, Value> MakeDict();
}

public class DataManager
{
    // 게임 시작될때 바로 데이터 로딩, 
    public Cat_table CatTable { get; private set; }
    public Hurdle_table HurdleTable { get; private set; }
    public Level_table LevelTable { get; private set; }
    public Spawn_table SpawnTable { get; private set; }
    public Stage_table StageTable { get; private set; }
    public Parts_table parts_Table { get; private set; }
    public Piece_table piece_Table { get; private set; }
    public TextName_table textName_Table { get; private set; }
    public Advertise_table advertise_Table { get; private set; }
    public Reward_table reward_Table { get; private set; }
    public Popup_table popup_Table { get; private set; }
    public Shop_table shop_table { get ; private set; }
    public void Init()
    {
        //CatTable = (Cat_table)LoadScriptable("Cat_table");
        //HurdleTable = (Hurdle_table)LoadScriptable("Hurdle_table");
        //LevelTable = (Level_table)LoadScriptable("Level_table");
        //SpawnTable = (Spawn_table)LoadScriptable("Spawn_table");
        //StageTable = (Stage_table)LoadScriptable("Stage_table");
        //parts_Table = (Parts_table)LoadScriptable("Parts_table");
        //piece_Table = (Piece_table)LoadScriptable("Piece_table");
        //textName_Table = (TextName_table)LoadScriptable("TextName_table");
        //advertise_Table = (Advertise_table)LoadScriptable("Advertise_table");
        //reward_Table = (Reward_table)LoadScriptable("Reward_table");
        //popup_Table = (Popup_table)LoadScriptable("Popup_table");
        CatTable = Resources.Load<Cat_table>("Data/Scriptable/Cat_table");
        HurdleTable = Resources.Load<Hurdle_table>("Data/Scriptable/Hurdle_table");
        LevelTable = Resources.Load<Level_table>("Data/Scriptable/Level_table");
        SpawnTable = Resources.Load<Spawn_table>("Data/Scriptable/Spawn_table");
        StageTable =    Resources.Load<Stage_table>("Data/Scriptable/Stage_table");
        parts_Table = Resources.Load<Parts_table>("Data/Scriptable/Parts_table");
        piece_Table = Resources.Load<Piece_table>("Data/Scriptable/Piece_table");
        //piece_Table = ScriptableObject.CreateInstance<Piece_table>();
        textName_Table = Resources.Load<TextName_table>("Data/Scriptable/TextName_table");
        advertise_Table = Resources.Load<Advertise_table>("Data/Scriptable/Advertise_table");
        reward_Table = Resources.Load<Reward_table>("Data/Scriptable/Reward_table");
        popup_Table = Resources.Load<Popup_table>("Data/Scriptable/Popup_table");
        shop_table = Resources.Load<Shop_table>("Data/Scriptable/Shop_table");


    }
    // T LoadScriptable<T>(string path)
    //{
    //    //ScriptableObject scriptableObject = Managers.Resource.Load<ScriptableObject>($"{path}");
    //    //T scriptableObject = new();

    //    //return scriptableObject;
    //}
    Loader LoadJson<Loader, Key, Value>(string path) where Loader : ILoader<Key, Value>
    {
        TextAsset textAsset = Managers.Resource.Load<TextAsset>($"{path}");
        return JsonUtility.FromJson<Loader>(textAsset.text);
    }

    Item LoadSingleXml<Item>(string name)
    {
        XmlSerializer xs = new XmlSerializer(typeof(Item));
        TextAsset textAsset = Managers.Resource.Load<TextAsset>(name);
        using (MemoryStream stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(textAsset.text)))
            return (Item)xs.Deserialize(stream);
    }

    Loader LoadXml<Loader, Key, Item>(string name) where Loader : ILoader<Key, Item>, new()
    {
        XmlSerializer xs = new XmlSerializer(typeof(Loader));
        TextAsset textAsset = Managers.Resource.Load<TextAsset>(name);
        using (MemoryStream stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(textAsset.text)))
            return (Loader)xs.Deserialize(stream);
    }


}