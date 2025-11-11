using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SunixUIFramework;
using UnityEditor;
using UnityEngine;

namespace SunixUIBind
{
    [ExecuteInEditMode]
    public abstract partial class UIEventBind : MonoBehaviour
    {
        [ReadOnly] [HideReferenceObjectPicker] [Required("必须选择")] [HideLabel] [PropertyOrder(-999)]
        private UIBindEventTable m_EventTable;

        public UIBindEventTable EventTable => m_EventTable;


        [LabelText("事件名称")]
        [SerializeField]
#if UNITY_EDITOR
        [ValueDropdown("GetEventNameKeys")]
        [OnValueChanged("OnEventNameSelected")]
        [ShowInInspector]
#endif
        [PropertyOrder(-99)]
        protected string m_EventName = null;

        /// <summary>
        /// 当前的UI事件
        /// </summary>
        [HideInInspector] protected UIEventBase m_UIEvent;

        /// <summary>
        /// 运行时数据存储器
        /// </summary>
        private UIBindCDETableRuntime m_CdeTable;


        /// <summary>
        /// 编辑器状态下的数据表
        /// </summary>
        public UIBindCDETableRuntime CdeTable => m_CdeTable;

        private UIEventBase GetEvent(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                //Logger.LogErrorContext(this,$"{name} 尝试获取一个空名称的事件 请检查");
                return null;
            }

            if (m_EventTable == null)
            {
                Debug.LogError($"{name} 事件表==ull 请检查");
                return null;
            }

            var uiEvent = m_EventTable.FindEvent(eventName);
            if (uiEvent == null)
            {
                Debug.LogError($"{name}没找到这个事件 {eventName} 请检查配置");
            }

            return uiEvent;
        }

        protected abstract bool IsTaskEvent { get; }

        protected abstract List<EUIEventParamType> GetFilterParamType();

        private bool m_Binded;

        internal void Initialize(UIEventBase uiEvent, bool refresh = false)
        {
            if (!refresh && m_Binded) return;
            m_UIEvent = uiEvent;
            if (m_UIEvent == null)
            {
                m_EventName = string.Empty;
            }

            m_Binded = true;
            OnRefreshEvent();
        }

        protected void Update()
        {
            if (m_Binded)
            {
                return;
            }

            OnValidate();
        }

        protected void OnValidate()

        {
#if GAME_RUNTIME
            if (m_CdeTable == null)
            {
                m_CdeTable = this.GetComponentInParentHard<UIBindCDETableRuntime>();
            }

            if (!m_CdeTable.EventInit)
            {
                return;
            }
#endif
            OnRefreshEvent();
        }

        private void RefreshEventName()
        {
            if (m_UIEvent != null)
            {
                m_EventName = m_UIEvent.EventName;
            }
        }

        protected virtual void RefreshBind()
        {
        }

        private void OnRefreshEvent()
        {
            RefreshEventTable();
#if UNITY_EDITOR
            UnbindEvent();
#endif
            RefreshEventName();

#if !GAME_RUNTIME
            m_UIEvent = GetEvent(m_EventName);
#else
            m_UIEvent = CdeTable.FindEvent(m_EventName);
#endif


            // 

            m_Binded = true;
            RefreshEventName();
#if UNITY_EDITOR
            BindEvent();
#endif
            RefreshBind();
        }

        private void RefreshEventTable()
        {
            //编辑器下递归的从父节点获取CDETable的guild 
#if UNITY_EDITOR && !GAME_RUNTIME
            if (m_EventTable == null)
            {
                var config = this.GetComponentInParentHard<UIBindCDETableRuntime>();
                m_EventTable = config.GetUIBindEventTable();
                if (m_EventTable == null)
                {
                    UnityTipsHelper.ShowError($"{name} 没有找到事件表 请检查配置");
                    return;
                }
            }


#endif
        }
    }
}