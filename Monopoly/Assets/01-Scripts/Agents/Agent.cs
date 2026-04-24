using System.Collections;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class Agent : MonoBehaviour
{
    private int position;
    private void Start()
    {
        //TODO: rotation
        transform.position = Board.Instance.GetTile(0).Position;
        position = 0;
        //StartCoroutine(DoTheWalk());
    }

    private IEnumerator DoTheWalk()
    {
        while (Application.isPlaying) {
            yield return new WaitForSeconds(2);
            ExecuteTurn();
        }
    }
    
    void ExecuteTurn()
    {
        int dieRoll = DieManager.RollDie();
        
        position = (position + dieRoll) % Board.Instance.TileCount;
        Tile t = Board.Instance.GetTile(position);
        Debug.Log($"Rolled a {dieRoll} landed on {position}: ({t.Desc.name})");
        transform.position = t.Position;
        t.VisitTile(this);
    }
    
    #if UNITY_EDITOR
    [CustomEditor(typeof(Agent))]
    private class AgentEditor : Editor{
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            Agent agent = (Agent) target;
            if (GUILayout.Button("Do Step")) {
                agent.ExecuteTurn();
            }
        }
    }
    #endif
}
