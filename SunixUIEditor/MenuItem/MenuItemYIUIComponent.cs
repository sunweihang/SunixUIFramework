#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using SunixUIBind;

namespace SunixUIFramework.Editor
{
    public static class MenuItemYIUIComponent
    {
        [MenuItem("GameObject/YIUI/Create UIComponent", false, 2)]
        static void CreateYIUIComponent()
        {
            var activeObject = Selection.activeObject as GameObject;
            if (activeObject == null)
            {
                UnityTipsHelper.ShowError($"请选择一个目标");
                return;
            }

            //Component
            var componentObject = new GameObject();
            var viewRect        = componentObject.GetOrAddComponent<RectTransform>();
            componentObject.GetOrAddComponent<CanvasRenderer>();
            var cdeTable = componentObject.GetOrAddComponent<UIBindCDETable>();
            cdeTable.UICodeType = EUICodeType.Component;
            viewRect.SetParent(activeObject.transform, false);


            componentObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));
            Selection.activeObject = componentObject;
        }
        
        internal static void CreateYIUIComponent(string path, string name = null)
        {
            if (!path.Contains(UIStaticHelper.UIProjectResPath))
            {
                UnityTipsHelper.ShowError(
                    $"请在路径 {UIStaticHelper.UIProjectResPath}/xxx/{UIStaticHelper.UISource} 下右键创建");
                return;
            }

            var saveName = string.IsNullOrEmpty(name)
                ? UIStaticHelper.UIYIUIComponentSourceName
                : $"{name}{UIStaticHelper.UIComponentSourceName}";
            var savePath = $"{path}/{saveName}.prefab";

            if (AssetDatabase.LoadAssetAtPath(savePath, typeof(Object)) != null)
            {
                UnityTipsHelper.ShowError($"已存在 请先重命名 {saveName}");
                return;
            }

            var createPanel = CreateSunixUIComponent();
            var panelPrefab = PrefabUtility.SaveAsPrefabAsset(createPanel, savePath);
            Object.DestroyImmediate(createPanel);
            Selection.activeObject = panelPrefab;
        }
        
         static GameObject CreateSunixUIComponent(GameObject activeObject = null)
        {
            //panel
            var panelObject = new GameObject();
            var panelRect   = panelObject.GetOrAddComponent<RectTransform>();
            panelObject.GetOrAddComponent<CanvasRenderer>();
            var cdeTable = panelObject.GetOrAddComponent<UIBindCDETable>();
            cdeTable.UICodeType  = EUICodeType.Component;
            cdeTable.IsSplitData = true;
            
            panelObject.SetLayerRecursively(LayerMask.NameToLayer("UI"));

            return panelObject;
        }
    }
}
#endif