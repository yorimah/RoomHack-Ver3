using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "ToolData")]

public class ToolDataBank : ScriptableObject
{
    public List<ToolData> toolDataList = new List<ToolData>();

    public bool TryGetToolData(ToolTag _toolTag, out ToolData _data)
    {
        if (toolDataList != null)
        {
            for (int i = 0; i < toolDataList.Count; i++)
            {
                ToolData item = toolDataList[i];
                if (item != null && item.toolTag == _toolTag)
                {
                    _data = item;
                    return true;
                }
            }
        }
        _data = null;
        return false;
    }

    public bool TryGetToolDataByInt(int _id, out ToolData _data)
    {
        return TryGetToolData((ToolTag)_id, out _data);
    }
}

//System.Serializableを設定しないと、データを保持できない(シリアライズできない)ので注意
[System.Serializable]
public class ToolData
{
    public ToolTag toolTag;
    public ToolType toolType;
    public string toolName;
    public int toolCost;
    public string toolText;
    public Sprite toolIconSprite;
    public ToolEventBase toolEvent;
}


public enum ToolTag
{
    none,
    VisionHack,
    DeadRock,
    WeponGlitch,
    OverHeat,
    Detonation,
    BitCrack,
    ResourceClip,
    LightResource,
    InstantMemory,
    FastReload,
    Armorust,
    Disruption,
    ClockReplication,
    RiotBurst,
    NullWorld,
    Salvage,
    HotReload,
}

public enum ToolType
{
    none,
    Attack,
    Buff,
    Debuff,
    Resource,
    Special
}

public enum UnionTag
{
    none,
    Vandalers,
    Vigilante,
    NetSec,
}