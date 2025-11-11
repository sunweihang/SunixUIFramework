/*
 * @Author: sunweihang
 * @Description: UIDataBind_Editor
 * @Date: 2025年11月4日 星期二
 */


using System;
using System.ComponentModel;
using SunixUIFramework;
using SunixUIFramework;
using UnityEditor;
using UnityEngine;

namespace SunixUIBind
{
    /// <summary>
    /// 本类是数据绑定基类，仅在编辑器下使用
    /// 本类中禁止任何序列化操作
    /// </summary>
    public abstract partial class UIDataBind
    {
        /// <summary>
        /// 本数据不再进行序列化
        /// 运行时不再使用本数据
        /// 只在编辑器中使用
        /// </summary>
        private UIBindDataTable m_DataTable;


        /// <summary>
        /// 编辑器状态下的数据表
        /// </summary>
        public UIBindDataTable DataTable => m_DataTable;

        /// <summary>
        /// 本数据不再进行序列化
        /// 运行时不再使用本数据
        /// 只在编辑器中使用
        /// </summary>
        private UIBindCDETableRuntime m_CdeTable;


        /// <summary>
        /// 编辑器状态下的数据表
        /// </summary>
        public UIBindCDETableRuntime CdeTable => m_CdeTable;


        /// <summary>
        /// 因为UIData被删除了
        /// 所以对应的需要处理相关关联绑定
        /// </summary>
        public abstract void RemoveBindData(UIData data);

        /// <summary>
        /// 刷新数据表
        ///
        /// 每一个面板拥有唯一的数据表
        /// 应该递归的查找父级数据表
        /// </summary>
        private void RefreshDataTable()
        {
            //编辑器下递归的从父节点获取CDETable的guild 
#if UNITY_EDITOR && !GAME_RUNTIME
            if (m_DataTable == null)
            {
                var config = this.GetComponentInParentHard<UIBindCDETableRuntime>();
                var path = AssetDatabase.GUIDToAssetPath(config.LinkGuid);
                var cdeGameObject = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (cdeGameObject == null)
                {
                    //此处进行数据同步时会报错，忽略就好
                    return;
                }

                m_DataTable = cdeGameObject.GetComponent<UIBindDataTable>();
                if (m_DataTable == null)
                {
                    UnityTipsHelper.ShowError($"{name} 没有找到数据表 请检查配置");
                    return;
                }
            }

#endif
            //强制读取一下本地序列化的数据
            OnRefreshDataTable();
        }

        protected abstract void OnRefreshDataTable();
    }
}