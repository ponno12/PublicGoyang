using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



#region ����ü ������
[CreateAssetMenu(fileName = "MissileSO", menuName = "Scriptable Object/MissileSO", order = int.MaxValue)]
public class MissileSO : ScriptableObject
{
    public Sprite itemIcon;
    public int speed;
    public int distance;
}
#endregion

[Serializable]
public class StageData
{
    [SerializeField]
    private List<EndingData> endingSO;
    [SerializeField]
    private List<HuddleSO> huddleSO;
    [SerializeField]
    private List<BuildSo> buildSO;

}
public class EndingData
{
    [SerializeField]
    private string zombieName;
    public string ZombieName { get { return zombieName; } }
    [SerializeField]
    private int hp;
    public int Hp { get { return hp; } }
    [SerializeField]
    private int damage;
    public int Damage { get { return damage; } }
    [SerializeField]
    private float sightRange;
    public float SightRange { get { return sightRange; } }
    [SerializeField]
    private float moveSpeed;
    public float MoveSpeed { get { return moveSpeed; } }
}

// ��� ����ü ���� �ʿ�
[CreateAssetMenu(fileName = "huddleSO", menuName = "Scriptable Object/huddleSO", order = int.MaxValue)]
public class HuddleSO : ScriptableObject
{
    public int[] huddleHP;
}
[CreateAssetMenu(fileName = "BuildSO", menuName = "Scriptable Object/BuildSO", order = int.MaxValue)]
public class BuildSo : ScriptableObject
{
    public Dictionary<int, int> obstacle;

    public BuildSo(Dictionary<int, int> obstacle)
    {
        this.obstacle = obstacle;
    }
}
