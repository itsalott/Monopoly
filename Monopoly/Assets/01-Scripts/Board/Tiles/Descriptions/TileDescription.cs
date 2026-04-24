using UnityEngine;

public abstract class TileDescription : ScriptableObject
{
    public virtual Color Color {
        get { return Color.white;}
    }

    /// <summary>
    /// Determine action based on tile and it's type
    /// </summary>
    public abstract void ExecuteAction();
}
