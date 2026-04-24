using UnityEngine;

public abstract class BuyableTileDescription : TileDescription
{
    public int Cost {
        get { return cost; }
    }
    
    public int Mortgage {
        get { return mortgage; }
    }
    
    public abstract int Rent { get; }
    
    [SerializeField] private int cost;
    [SerializeField] private int mortgage;
}
