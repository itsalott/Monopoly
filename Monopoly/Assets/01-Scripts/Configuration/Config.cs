using UnityEngine;

public static class Config
{
    public static BoardConfig Board {
        get {
            if (!boardLoaded) {
                board = Resources.Load<BoardConfig>("Config/BoardConfig");
                boardLoaded = true;
            }

            return board;
        }
    }

    private static BoardConfig board;
    private static bool boardLoaded = false;
}
