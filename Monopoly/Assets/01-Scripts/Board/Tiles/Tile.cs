using System;
using Mathbuddy;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public static string Shader {
        get { return shader; }
        set {
            shader = value;
            onShaderChanged?.Invoke();
        }
    }
    private const string DEFAULT_SHADER = "unlit/vertexColors";
    
    private static Action onShaderChanged;
    private static string shader = DEFAULT_SHADER;
    
    public Color Color {
        get { return _desc.Color; }
    }
        
    public TileDescription Desc {
        get { return _desc; }
    }
        
    public Vector3 Position {
        get { return transform.position; }
    }
    
    [SerializeField] private TileDescription _desc;

    private int _index = -1;
    private Material _material;
    private int _visited = 0;
    
    public static Tile CreateTile(TileDescription desc, int index, Vector3 position, Vector2 size, Material material)
    {
        //create object with renderer
        GameObject go = new GameObject(desc.name);
        go.transform.position = position;
        MeshRenderer rnd = go.AddComponent<MeshRenderer>();
        
        //get tile mesh
        Mesh m = Meshing.GetRect(size, true, desc.Color);
        m.RecalculateNormals();
        MeshFilter flt = go.AddComponent<MeshFilter>();
        flt.sharedMesh = m;

        //add component
        Tile t = go.AddComponent<Tile>();
        t._index = index;
        //create tile unique material
        t._material = new Material(material);
        t._material.name = $"tile-{index}-mtl";
        if (material.shader.name != shader) {
            //if needed swap shader
            t.OnShaderChanged();
        }
        
        //subscribe to future shader changes
        Tile.onShaderChanged += t.OnShaderChanged;
        t._desc = desc;
        return t;
    }

    private void OnDestroy()
    {
        //unsubscribe callback(s)
        Tile.onShaderChanged -= OnShaderChanged;
    }
    
    public void VisitTile(Agent a)
    {
        _visited++;
        _desc.ExecuteAction();
    }

    public void OnShaderChanged()
    {
        _material.shader = UnityEngine.Shader.Find(Shader);
    }
}
