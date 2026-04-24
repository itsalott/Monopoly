using UnityEngine;


public static class DieManager
{
    public static int RollDie()
    {
        return Random.Range(1,7);
    }
}
