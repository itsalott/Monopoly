using UnityEngine;

[CreateAssetMenu(fileName = "RailRoad", menuName = "Monopoly/Tiles/RailRoad", order = 2)]
public class RailRoadTileDescription : BuyableTileDescription
{
    [SerializeField] private string name;
    [SerializeField] private int baseRent;

    public override void ExecuteAction()
    {
        
    }

    public override int Rent {
        //TODO: replace one with amount of owned railroads
        get { return baseRent * 1; }
    }
}
