/*
 * @Author: sunweihang
 * @Description: UIBindCDETableRuntime_Component
 * @Date: 2025年11月10日 星期一
 */

using System.Collections.Generic;
using Sirenix.OdinInspector;
using SunixUIBind;
using SunixUIBind.Code;
using UnityEngine;

namespace SunixUIFramework
{
    public partial class UIBindCDETableRuntime
    {
        /// <summary>
        /// 组件序列化池
        /// </summary>
        [SerializeField] [ShowInInspector] [LabelText("基础组件序列化池")]
        private List<UIComponentBase> m_AllComponent = new List<UIComponentBase>();

        public List<UIComponentBase> AllComponent => m_AllComponent;

        /// <summary>
        /// 本数据不再进行序列化
        /// 运行时不再使用本数据
        /// 只在编辑器中使用
        /// </summary>
        private UIBindComponentTable m_ComponentTable;


        [ShowInInspector] [LabelText("基础组件")] private UIComponentBase m_NewComponet = new UIComponentBase();

        [Button("自动命名 ")]
        public void AutoName()
        {
#if UNITY_EDITOR
            if (m_ComponentTable == null)
            {
                var config = this.GetComponentInParentHard<UIBindCDETableRuntime>();
                m_ComponentTable = config.GetUIBindComponentTable();
                m_NewComponet.Name = m_ComponentTable.GetAutoGenName(m_NewComponet.Component, m_NewComponet.Name);
            }
#endif
        }

        [Button("添加组件")]
        public void AddComponent()
        {
            m_AllComponent.Add(m_NewComponet);
            m_NewComponet = new UIComponentBase();
        }

        [Button("清理全部组件")]
        public void Clear()
        {
            m_AllComponent.Clear();
            m_NewComponet = new UIComponentBase();
        }
    }
}