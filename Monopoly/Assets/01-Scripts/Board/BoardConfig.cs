using UnityEngine;

[CreateAssetMenu(fileName = "BoardConfig", menuName = "Configuration/BoardConfig", order = 0)]
public class BoardConfig : ScriptableObject
{
    public TileDescription[] tiles;
}
