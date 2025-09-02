using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Tools.EditorExtensions
{
    public class ScriptableObjectBrowser : EditorWindow
    {
        private const string LIST_VIEW_ID = "vertical-container";
        private const string SCROLL_VIEW_ID = "ScriptableObjectContainer";

        [SerializeField]
        private VisualTreeAsset m_VisualTreeAsset = default;
        private VisualElement _root;
        [SerializeField]
        private ScriptableObjectBrowserDataContainer _scriptableObjectBrowserDataContainer;

        [MenuItem(nameof(EditorExtensions) + "/" + nameof(ScriptableObjectBrowser))]
        public static void ShowWindow()
        {
            ScriptableObjectBrowser window = GetWindow<ScriptableObjectBrowser>();
            window.titleContent = new GUIContent(nameof(ScriptableObjectBrowser));
        }

        public void CreateGUI()
        {
            // Each editor window contains a root VisualElement object
            _root = rootVisualElement;
            // Instantiate and import UXML
            VisualElement uxml = m_VisualTreeAsset.Instantiate();
            _root.Add(uxml);
            CreateListView();
        }

        private void CreateListView()
        {
            if (_scriptableObjectBrowserDataContainer.data == null)
            {
                return;
            }

            ListView listView = _root.Q<ListView>(LIST_VIEW_ID);
            listView.makeItem = MakeListViewItem;
            listView.bindItem = BindListViewItem;
            listView.itemsSource = _scriptableObjectBrowserDataContainer.data;
            listView.itemsChosen += OnListItemSelected;
            listView.selectionType = SelectionType.Single;
        }

        /// <summary>
        /// when the ListView needs more items to render it will call this function to create a new <see cref="Label"/>
        /// </summary>
        /// <returns>any <see cref="VisualElement"/> to be placed in the list</returns>
        private VisualElement MakeListViewItem()
        {
            return new Label();
        }

        /// <summary>
        /// bind item is called as callback for <see cref="MakeListViewItem"/> to update the <see cref="VisualElement"/> providing it's index
        /// </summary>
        /// <param name="visualElement">Visual element that was generated</param>
        /// <param name="index"> index in the list</param>
        private void BindListViewItem(VisualElement visualElement, int index)
        {
            if (visualElement is Label label)
            {
                label.text = _scriptableObjectBrowserDataContainer.data[index].name;
            }
        }

        /// <summary>
        /// Function called whenever an item is selected in the list
        /// </summary>
        /// <param name="selectedItem">the selected item based on the index and the item source list</param>
        private void OnListItemSelected(IEnumerable<object> selectedItem)
        {
            //getting the container to fill
            VisualElement scriptableObjectContainer = _root.Q<VisualElement>(SCROLL_VIEW_ID);
            //clearing previous content
            scriptableObjectContainer.Clear();

            foreach (object item in selectedItem)
            {
                if (item is ScriptableObjectBrowserData data)
                {
                    foreach (ScriptableObject selectedData in data.scriptableObjects)
                    {
                        if (selectedData == null)
                        {
                            return;
                        }
                        //creating an editor view based on the SO
                        Editor editor = Editor.CreateEditor(selectedData);

                        if (editor != null)
                        {
                            scriptableObjectContainer.Add(CreateTitleLabel(selectedData.name));
                            scriptableObjectContainer.Add(CreateEditorContainer(editor));
                        }
                    }
                }
            }
        }

        private Label CreateTitleLabel(string text)
        {
            Label title = new Label();
            title.text = text;
            title.style.marginTop = 10;
            title.style.marginBottom = 5;
            title.style.marginLeft = 10;
            title.style.fontSize = 15;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            return title;
        }

        private IMGUIContainer CreateEditorContainer(Editor editor)
        {
            IMGUIContainer imgui = new IMGUIContainer(editor.OnInspectorGUI);
            imgui.style.marginBottom = 25;
            imgui.style.marginLeft = 10;
            return imgui;
        }
    }
}