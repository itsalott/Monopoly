using System.Globalization;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class Tester : MonoBehaviour
{
    [SerializeField] private int testCount = int.MaxValue;
    
    private Board a;
    private bool b = false;
    
    void TestFunction()
    {
        int c;
        float t = Time.realtimeSinceStartup;
        for (int i = 0; i < testCount; i++) {
            if (a == null) {
                c = 0;
            }
        }

        t = Time.realtimeSinceStartup - t;
        Debug.Log($"Test A: ({t.ToString("G", CultureInfo.InvariantCulture)})");
        
        t = Time.realtimeSinceStartup;
        for (int i = 0; i < testCount; i++) {
            if (b) {
                c = 0;
            }
        }
        
        t = Time.realtimeSinceStartup - t;
        Debug.Log($"Test B: ({t.ToString("G", CultureInfo.InvariantCulture)})");
    }
    
    #if UNITY_EDITOR
    [CustomEditor(typeof(Tester))]
    private class TesterEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            Tester t = (Tester) target;
            if (GUILayout.Button("Test")) {
                t.TestFunction();
            }
        } 
    }
        #endif
}
