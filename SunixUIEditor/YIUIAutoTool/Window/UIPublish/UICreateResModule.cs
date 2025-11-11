#if UNITY_EDITOR

using Sirenix.OdinInspector;
using UnityEditor;
using SunixUIBind;

namespace SunixUIFramework.Editor
{
    public enum EnumCreateType
    {
        Panel = 1,
        Component = 2,
    }

    [HideReferenceObjectPicker]
    [HideLabel]
    public class UICreateResModule : BaseCreateModule
    {
        [LabelText("新增模块名称")] public string Name;

        [GUIColor(0, 1, 0)]
        [Button("创建面板", 30)]
        private void CreatePanel()
        {
            if (!UIOperationHelper.CheckUIOperation()) return;

            Create(Name, EnumCreateType.Panel);
        }

        [GUIColor(0, 1, 0)]
        [Button("创建组件", 30)]
        private void CreateComponent()
        {
            if (!UIOperationHelper.CheckUIOperation()) return;

            Create(Name, EnumCreateType.Component);
        }

        public static void Create(string createName, EnumCreateType type = EnumCreateType.Panel)
        {
            if (string.IsNullOrEmpty(createName))
            {
                UnityTipsHelper.ShowError("请设定 名称");
                return;
            }

            createName = NameUtility.ToFirstUpper(createName);

            var basePath = $"{UIStaticHelper.UIProjectResPath}/{createName}";
            var prefabsPath = $"{basePath}/{UIStaticHelper.UIPrefabs}";
            var editorPath = $"{basePath}/{UIStaticHelper.UIEditor}";
            var spritesPath = $"{basePath}/{UIStaticHelper.UISprites}";
            var spritesAtlas1Path = $"{basePath}/{UIStaticHelper.UISprites}/{UIStaticHelper.UISpritesAtlas1}";
            var atlasIgnorePath = $"{basePath}/{UIStaticHelper.UISprites}/{UIStaticHelper.UIAtlasIgnore}";
            var atlasPath = $"{basePath}/{UIStaticHelper.UIAtlas}";
            var sourcePath = $"{basePath}/{UIStaticHelper.UISource}";

            EditorHelper.CreateExistsDirectory(prefabsPath);
            EditorHelper.CreateExistsDirectory(editorPath);
            EditorHelper.CreateExistsDirectory(spritesPath);
            EditorHelper.CreateExistsDirectory(spritesAtlas1Path);
            EditorHelper.CreateExistsDirectory(atlasIgnorePath);
            EditorHelper.CreateExistsDirectory(atlasPath);
            EditorHelper.CreateExistsDirectory(sourcePath);

            switch (type)
            {
                case EnumCreateType.Panel:
                    MenuItemYIUIPanel.CreateYIUIPanelByPath(sourcePath, createName);
                    break;
                case EnumCreateType.Component:
                    MenuItemYIUIComponent.CreateYIUIComponent(sourcePath, createName);
                    break;
            }


            YIUIAutoTool.CloseWindowRefresh();
        }
    }
}
#endif