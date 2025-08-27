using UnityEditor;
using UnityEngine;

namespace CounterApp.Editor{
    public class EditorCounterApp : EditorWindow
    {
        [MenuItem("CounterApp/Open")]
        static void Open(){
            var window = GetWindow<EditorCounterApp>();
            window.position = new Rect(100, 100, 400, 600);
            window.titleContent = new GUIContent("CounterApp");
            window.Show();
        }

        private void OnGUI(){
            if(GUILayout.Button("+")){
                new AddCountCommand()
                    .Execute();
            }

            // GUILayout.Label(CounterApp.Get<CounterModel>().Count.Value.ToString());

            if(GUILayout.Button("-")){
                new SubCountCommand()
                    .Execute();
            }
        }
    }
}
