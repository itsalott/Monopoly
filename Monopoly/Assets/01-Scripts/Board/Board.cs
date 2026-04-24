using Mathbuddy;
using UnityEditor;
using UnityEngine;

public class Board : MonoBehaviour
{
    public static Board Instance {
        get { return instance; }
    }
    
    public int TileCount {
        get { return tiles.Length; }
    }

    private static Board instance;

    [SerializeField] private Vector2 size;
    [SerializeField] private float tileLength = 1f;
    [SerializeField] private Tile[] tiles;
    [Space]
    
    [SerializeField] private MeshFilter flt;
    [SerializeField] private Material tileMaterial;

    public Tile GetTile(int i)
    {
        return tiles[i];
    }
    
    private void Awake()
    {
        if (instance != null) {
            Debug.LogError("Double singleton exception!");
            enabled = false;
            gameObject.SetActive(false);
        }

        instance = this;
        SetupMesh();
    }

    private void SetupMesh()
    {
        if (tiles == null || tiles.Length != Config.Board.tiles.Length) {
            ClearTiles();
            flt.sharedMesh = GetMesh();
        }
        else {
            Debug.LogWarning("Board already set up, skipping regenerate");
        }
    }

    private void ClearTiles()
    {
        int n = transform.childCount;
        for (int i = 0; i < n; i++) {
            GameObject.DestroyImmediate(transform.GetChild(0).gameObject);
        }

        tiles = null;
    }
    
    private Mesh GetMesh()
    {
        
        tiles = new Tile[Config.Board.tiles.Length];
        if (tiles.Length % 4 != 0) {
            Debug.LogError("Tiles should be a multiple of 4");
        }

        Vector2 hSize = size / 2f;
        for (int i = 0; i < tiles.Length; i++) {
            int side = i / (tiles.Length / 4);
            bool corner = i % (tiles.Length / 4) == 0;
            
            //tilepos in range 0, 1
            Vector2 tPos = GetNormalizedTilePosition(i, side);
            //range -1 to 1
            tPos = (tPos * 2f) - Vector2.one;
            //range size to size
            

            Vector2 tSize = new Vector2(tileLength, tileLength);
            //bool corner = Mathf.Abs(tPos.x % 1f) <= FloatValues.labda && Mathf.Abs(tPos.y % 1f) <= FloatValues.labda;
            //scale non corner tiles to width of board, move positions to the edge of the board
            switch (side) {
                case 0: //%2 is x, !%2 is y
                    if (!corner) {
                        tPos *= hSize - new Vector2(((size / ((tiles.Length / 4f) - 1)) / 2f).x, 0f);
                        tSize.x = (size / ((tiles.Length / 4f) - 1)).x;
                    }
                    else {
                        tPos *= hSize;
                        tPos.x += tileLength * 0.5f;
                    }

                    tPos.y -= tileLength * 0.5f;
                    break;
                case 1:
                    if (!corner) {
                        tPos *= hSize - new Vector2(0f, ((size / ((tiles.Length / 4f) - 1)) / 2f).y);
                        tSize.y = (size / ((tiles.Length / 4f) - 1)).y;
                    }
                    else {
                        tPos *= hSize;
                        tPos.y -= tileLength * 0.5f;
                    }

                    tPos.x -= tileLength * 0.5f;
                    break;

                case 2:
                    if (!corner) {
                        tSize.x = (size / ((tiles.Length / 4f) - 1)).x;
                        tPos *= hSize - new Vector2(((size / ((tiles.Length / 4f) - 1)) / 2f).x, 0f);
                    }
                    else {
                        tPos *= hSize;
                        tPos.x -= tileLength * 0.5f;
                    }

                    tPos.y += tileLength * 0.5f;
                    break;

                case 3:
                    if (!corner) {
                        tPos *= hSize - new Vector2(0f, ((size / ((tiles.Length / 4f) - 1)) / 2f).y);
                        tSize.y = (size / ((tiles.Length / 4f) - 1)).y;
                    }
                    else {
                        tPos *= hSize;
                        tPos.y += tileLength * 0.5f;
                    }

                    tPos.x += tileLength * 0.5f;
                    break;

                default:
                    Debug.LogError($"Unknown side ({side})");
                    break;
            }

            tiles[i] = Tile.CreateTile(Config.Board.tiles[i], i, new Vector3(tPos.x, 0f, tPos.y), tSize, tileMaterial);
            tiles[i].transform.SetParent(transform);
            //ci[i].mesh = Meshing.GetRect(tSize, true, tiles[i].Color);
            //ci[i].transform = Matrix4x4.TRS(tiles[i].Position, Quaternion.identity, Vector3.one);
        }
        
        Mesh m = new Mesh();
        m = Meshing.GetRect(size, true, Color.white);
        //ci[tiles.Length].transform = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one);

        
        //m.CombineMeshes(ci, true);
        m.RecalculateNormals();
        
        return m;
    }

    private Vector2 GetNormalizedTilePosition(int tileIndex, int side)
    {
        //relative position in side (0 = corner, 1 is other corner)
        //mapped index, to account for corners (corners get mapped to 0, just like the first tile, but are moved later)
        int i = Mathf.Max(0, (tileIndex % 10) - 1);
        
        float t = i / 8f;
        switch (side) {
            case 0:
                return new Vector2(1f - t, 0f);
            case 1:
                return new Vector2(0f, t);
            case 2:
                return new Vector2(t, 1f);
            case 3:
                return new Vector2(1f, 1f - t);
            default:
                Debug.LogError($"Unknown side ({side})");
                return new Vector2(-1f, -1f);
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(Board))]
    private class BoardEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            Board board = (Board)target;
            if(GUILayout.Button("Setup Mesh"))
            {
                board.SetupMesh();
            }
            
            if(GUILayout.Button("Clear Mesh"))
            {
                board.ClearTiles();
            }
        }
    }
    #endif
}
