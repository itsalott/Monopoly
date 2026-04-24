using UnityEngine;

[CreateAssetMenu(fileName = "Street", menuName = "Monopoly/Tiles/Street", order = 0)]
public class StreetTileDescription : BuyableTileDescription
{
    public override Color Color {
        get { return color; }
    }

    [SerializeField] private Color color;
    [SerializeField] private string name;
    //TODO: doubled if whole color is owned
    [SerializeField] private int baseRent;
    [Space] 
    [SerializeField] private int[] houseRent;
    [SerializeField] private int hotelRent;
    [Space] 
    [SerializeField] private int houseCost;
    [SerializeField] private int hotelCost;

    private int houses = 0;
    private bool hotel = false;
    
    public override int Rent {
        get { return baseRent + GetBuildingRent(); }
    }

    public int GetBuildingRent()
    {
        int value = (hotel) ? hotelRent : 0;
        if (houses > 0) {
            value +=  houseRent[houses - 1];
        }

        return value;
    }

    public bool BuyHouse()
    {
        if (houses < houseRent.Length) {
            houses++;
            return true;
        }

        return false;
    }

    public bool BuyHotel()
    {
        if (houses >= 4) {
            houses -= 4;
            hotel = true;
        }

        return hotel;
    } 
    
    public override void ExecuteAction()
    {
        
    }
}
