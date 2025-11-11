/*
 * @Author: sunweihang
 * @Description: UIComponentBind
 * @Date: 2025年11月8日 星期六
 */

using System;
using Sirenix.OdinInspector;
using SunixUIFramework;
using UnityEngine;

namespace SunixUIBind.Base
{
    /// <summary>
    /// 点击事件绑定
    /// 与按钮无关
    /// 只要是任何可以被射线检测的物体都可以响应点击事件
    /// </summary>
    [LabelText("组件对象")]
    [AddComponentMenu("SunixUIBind/Component/挂载组件")]
    public class UIComponentBind : MonoBehaviour
    {
        /// <summary>
        /// 本数据不再进行序列化
        /// 运行时不再使用本数据
        /// 只在编辑器中使用
        /// </summary>
        private UIBindComponentTable m_ComponentTable;

        [LabelText("关联的CDE表的guid")]
#if UNITY_EDITOR
        [SerializeField]
        [ShowInInspector]
#endif
        [ReadOnly]
        [PropertyOrder(-99)]
        private string m_Guid;

        public string Guid => m_Guid;

        [LabelText("组件名称")]
#if UNITY_EDITOR
        [SerializeField]
        [ShowInInspector]
#endif
        public string Name;

        [LabelText("组件")]
#if UNITY_EDITOR
        [SerializeField]
        [ShowInInspector]
#endif
        public Component Component;

        private void OnValidate()
        {
            RefreshComponentTable();
        }

        /// <summary>
        /// 自动命名
        /// </summary>
        [Button("自动命名")]
        public void AutoName()
        {
#if UNITY_EDITOR
            if (m_ComponentTable == null)
            {
                var config = this.GetComponentInParentHard<UIBindCDETableRuntime>();
                m_ComponentTable = config.GetUIBindComponentTable();
                Name = m_ComponentTable.GetAutoGenName(Component, Name);
            }
#endif
        }

        /// <summary>
        /// 刷新组件表
        /// </summary>
        private void RefreshComponentTable()
        {
            //编辑器下递归的从父节点获取CDETable的guild 
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(m_Guid))
            {
                var config = this.GetComponentInParentHard<UIBindCDETableRuntime>();
                m_Guid = config.LinkGuid;
            }

#else
  throw new NotImplementedException();

#endif
        }
    }
}