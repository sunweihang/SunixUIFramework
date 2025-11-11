/*
 * @Author: sunweihang
 * @Description: UIBindCDETableRuntime_Editor
 * @Date: 2025年11月11日
 */

using SunixUIBind;
using UnityEditor;
using UnityEngine;

namespace SunixUIFramework
{
    public partial class UIBindCDETableRuntime
    {
        private GameObject m_Prefab;

        /// <summary>
        /// 获取事件表
        /// </summary>
        /// <returns></returns>
        public UIBindEventTable GetUIBindEventTable()
        {
            UIBindEventTable eventTable = null;
#if UNITY_EDITOR
            var path = AssetDatabase.GUIDToAssetPath(LinkGuid);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            eventTable = prefab.GetComponent<UIBindEventTable>();
#endif
            return eventTable;
        }

        /// <summary>
        /// 获取组件表
        /// </summary>
        /// <returns></returns>
        public UIBindComponentTable GetUIBindComponentTable()
        {
            UIBindComponentTable componentTable = null;
#if UNITY_EDITOR
            var path = AssetDatabase.GUIDToAssetPath(LinkGuid);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            componentTable = prefab.GetComponent<UIBindComponentTable>();
#endif
            return componentTable;
        }
    }
}