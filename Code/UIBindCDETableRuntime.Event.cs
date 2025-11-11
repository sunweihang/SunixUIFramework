/*
 * @Author: sunweihang
 * @Description: UIBindCDETableRuntime_Event
 * @Date: 2025年11月10日 星期一
 */

using System.Collections.Generic;
using SunixUIBind;
using UnityEngine;

namespace SunixUIFramework
{
    public partial class UIBindCDETableRuntime
    {
        /// <summary>
        /// 运行时绑定的事件集合
        /// </summary>
        private Dictionary<string, UIEventBase> m_EventDic = new Dictionary<string, UIEventBase>();

        public Dictionary<string, UIEventBase> EventDic => m_EventDic;

        /// <summary>
        /// 事件初始化完成标记
        /// </summary>
        private bool m_EventInit = false;

        public bool EventInit => m_EventInit;

        /// <summary>
        /// 标记事件初始化完成
        /// </summary>
        public void SetEventInit()
        {
            m_EventInit = true;
        }


        /// <summary>
        /// 存储数据
        /// </summary>
        /// <param name="eventBase"></param>
        public void SetEvent(UIEventBase eventBase)
        {
            m_EventDic.Add(eventBase.EventName, eventBase);
        }

        /// <summary>
        /// 查找指定名称的事件
        /// </summary>
        /// <param name="eventName"></param>
        /// <returns></returns>
        public UIEventBase FindEvent(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError($"空的事件名称  请检查");
                return null;
            }

            return m_EventDic.TryGetValue(eventName, out var value) ? value : null;
        }
    }
}