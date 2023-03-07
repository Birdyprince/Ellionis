using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
public class GraphTest : EditorWindow
    {
        [MenuItem("Window/UI Toolkit/GraphTest")]
        public static void ShowExample()
        {
            GraphTest wnd = GetWindow<GraphTest>();
            wnd.titleContent = new GUIContent("GraphTest");
        }

        public void CreateGUI()
        {
            // Each editor window contains a root VisualElement object
            VisualElement root = rootVisualElement;

            // VisualElements objects can contain other VisualElement following a tree hierarchy.
            VisualElement label = new Label("Hello World! From C#");
            root.Add(label);

            // Import UXML
            var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Items/Generator/Edgar/Runtime/Common/LevelGraphs/EditorControls/GraphTest.uxml");
            VisualElement labelFromUXML = visualTree.Instantiate();
            root.Add(labelFromUXML);

            // A stylesheet can be added to a VisualElement.
            // The style will be applied to the VisualElement and all of its children.
            var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Items/Generator/Edgar/Runtime/Common/LevelGraphs/EditorControls/GraphTest.uss");
            VisualElement labelWithStyle = new Label("Hello World! With Style");
            labelWithStyle.styleSheets.Add(styleSheet);
            root.Add(labelWithStyle);
        }
    }
#endif 