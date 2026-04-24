using UnityEngine;

[CreateAssetMenu(fileName = "Utility", menuName = "Monopoly/Tiles/Utility", order = 1)]
public class UtilityTileDescription : BuyableTileDescription
{
    [SerializeField] private string name;
    
    public override void ExecuteAction()
    {
        
    }

    public override int Rent {
        //TODO: die times 10 if both owned by agent
        get { return DieManager.RollDie(); }
    }
}
