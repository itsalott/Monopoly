using UnityEngine;

[CreateAssetMenu(fileName = "Action", menuName = "Monopoly/Tiles/Action", order = 10)]
public class ActionTileDescription : TileDescription
{
    [SerializeField] protected Type type;
    public override void ExecuteAction()
    {
        switch (type) {
            case Type.Start:
                //TODO: start action
                break;
            case Type.Community:
                CardManager.Instance.GetCommunityCard().Execute();
                break;
            case Type.Chance:
                CardManager.Instance.GetCommunityCard().Execute();
                break;
        }
    }

    public enum Type
    {
        Start = 0,
        Community = 1,
        Chance = 2,
        Tax = 3,
        JailVisit = 4,
        FreeParking = 5,
        GotoJail = 6,
    }
}
