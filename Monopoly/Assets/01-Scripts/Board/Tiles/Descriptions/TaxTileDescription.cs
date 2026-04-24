using UnityEngine;

[CreateAssetMenu(fileName = "Tax", menuName = "Monopoly/Tiles/Action(Tax)", order = 11)]
public class TaxTileDescription : ActionTileDescription
{
    [SerializeField] private int costs;
    
    TaxTileDescription()
    {
        type = Type.Tax;
    }
    
    public override void ExecuteAction()
    {
        //TODO: pay tax
    }
}
