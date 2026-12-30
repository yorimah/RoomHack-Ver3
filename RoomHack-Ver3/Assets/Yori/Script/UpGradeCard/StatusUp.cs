using UnityEngine;

public class StatusUp : MonoBehaviour, ICardType
{
    enum StatusType
    {
        none,
        MaxRam,
        HandSize,
        HitPoint,
        MoveSpeed,
    }

    [SerializeField]
    StatusType statusType = StatusType.none;

    PlayerSaveData data;
    public int cardWeight { get; set; } = 10;
    public int cardLevel { get; set; } = 1;

    public PlayerSaveData Choiced(PlayerSaveData _data)
    {
        data = _data;

        switch (statusType)
        {
            case StatusType.none:
                break;

            case StatusType.MaxRam:
                data.maxRamCapacity += cardLevel;
                break;

            case StatusType.HandSize:
                data.maxHandSize += cardLevel;
                break;

            case StatusType.HitPoint:
                data.maxHitPoint += 10 * cardLevel;
                data.nowHitPoint = data.maxHitPoint;
                break;

            case StatusType.MoveSpeed:
                data.moveSpeed += 0.5f * cardLevel;
                break;
        }

        return data;
    }
}
