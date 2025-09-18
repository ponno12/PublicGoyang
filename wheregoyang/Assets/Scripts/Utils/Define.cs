using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Define
{
    public enum UIEvent
    {
        Click,
        Pressed,
        PointerDown,
        PointerUp,
        BeginDrag,
        Drag,
        EndDrag,
    }

    public enum Scene
    {
        Unknown,
        DevScene,
        GameScene,
        TitleScene,
        LobbyScene,
    }

    public enum Sound
    {
        Bgm,
        Effect,
        Max
    }

    public enum ObjectType
    {
        Player,
        Monster,
        Projectile,
        Env
    }

    public enum SkillType
    {
        None,
        Sequence,
        Repeat,
    }

    public enum StageType
    {
        Normal,
        Boss,
    }

    public enum CreatureState
    {
        Idle,
        Moving,
        Skill,
        Dead
    }

    public enum Tag
    {
        Player,
        Obstacle

    }

    public enum ObstacleType
    {
        None = 0,
        CashWall = 1,
        UtillWall = 2,
        CountWall = 3,
        HorizionWall = 4,
        VerticalWall = 5,
        FastWall = 6,
        SlowWall = 7

    }
    public enum ObstacleWeightType
    {
        Atk  = 0,
        Rate  = 1,
        Range = 2,
    }
    public enum ObstacleOperateType
    {
        None,
        Plus,
        Minus,
        Multy,

    }

    public enum TextType
    {
        UI_Atk = 21,
        UI_Rate = 22,
        UI_Range = 23,
        UI_Shop = 23,
        UI_Codex = 24,
        UI_NewCat = 31,
        UI_LevelComplete = 32,
        UI_Revive = 33,
        UI_QuickOffer= 34,
        UI_Upgrade = 35,
        UI_NoThanks = 36,
        UI_Shop_NoAds = 101,
        UI_Shop_Fish = 103,
        UI_Shop_Package = 104,
        UI_Shop_StarterPackage = 105,
        UI_Shop_Purchase = 213,

    }

    public enum RewardType
    {
        Cash = 101,
        GrowCash = 102,
        StatUp = 201,
        AtkUp = 202,
        RateUp = 203,
        RangeUp = 204,
        Revive = 301,
        OnePiece = 401,
        DassPiece = 402,
        AdRemove = 501,
        Package = 601,
    }


}
