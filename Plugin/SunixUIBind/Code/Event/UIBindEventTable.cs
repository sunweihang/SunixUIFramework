//------------------------------------------------------------
// Author: 亦亦
// Mail: 379338943@qq.com
// Data: 2023年2月12日
//------------------------------------------------------------

using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;
using SunixUIFramework;


namespace SunixUIBind
{
    //[DetailedInfoBox("UI 事件表 点击展开详细介绍", @"李胜扬")]
    [LabelText("UI 事件表")]
    [AddComponentMenu("SunixUIBind/★★★UI Event Table 事件表★★★")]
    public sealed partial class UIBindEventTable : SerializedMonoBehaviour
    {
        [OdinSerialize]
        [ShowInInspector]
        [LabelText("所有事件")]
        [Searchable]
        [DictionaryDrawerSettings(KeyLabel = "事件名称", ValueLabel = "事件内容", IsReadOnly = true,
            DisplayMode = DictionaryDisplayOptions.ExpandedFoldout)]
        [Delayed]
        private Dictionary<string, UIEventBase> m_EventDic = new Dictionary<string, UIEventBase>();

        public Dictionary<string, UIEventBase> EventDic => m_EventDic;

        public UIEventBase FindEvent(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogError($"空的事件名称  请检查");
                return null;
            }

            return m_EventDic.TryGetValue(eventName, out var value) ? value : null;
        }

        public T FindEvent<T>(string eventName) where T : UIEventBase
        {
            return (T)FindEvent(eventName);
        }

        /// <summary>
        /// 清除事件
        /// </summary>
        public bool ClearEvent(string eventName)
        {
            if (!m_EventDic.TryGetValue(eventName, out var uiEvent))
            {
                Debug.LogError($"没有这个事件定义{eventName}");
                return false;
            }

            return uiEvent.Clear();
        }

        /// <summary>
        /// 清除所有事件
        /// 危险运行时没这个需求
        /// </summary>
        public void ClearAllEvents()
        {
            foreach (var uiEvent in m_EventDic.Values)
            {
                uiEvent.Clear();
            }

            m_EventDic.Clear();
        }

        private void OnDestroy()
        {
            foreach (var uiEvent in m_EventDic.Values)
            {
                uiEvent.Clear();
            }

            m_EventDic = null;
        }

        private void Awake()
        {
            InitEventTable();
        }

        #region 递归初始化所有绑定数据

        /// <summary>
        /// 所有事件都通过子对象自行序列化，
        /// 事件表不再负责初始化
        /// </summary>
        private void InitEventTable()
        {
            //遍历所有的事件
            // foreach (var iter in m_EventDic.Values)
            // {
            //     Debug.LogError($"初始化全部的事件:{iter}");
            //     //再拿到所有的绑定关系
            //     foreach (var bind in iter.Binds)
            //     {
            //         Debug.LogError($"事件:{iter} 绑定内容:{bind}");
            //         //再把事件绑定关系还原到组件上
            //         bind.Initialize(iter, true);
            //     }
            // }

            // foreach (var bind in m_SubEventSelectDic)
            // {
            //     bind.Key.Initialize(bind.Value, true);
            // }
            //
            // InitializeBinds(transform);
        }

        private static void InitializeBinds(Transform transform)
        {
#if YIUIMACRO_BIND_INITIALIZE
            Debug.LogErrorContext(transform,$"{transform.name} 初始化调用所有子类 UIEventBind 绑定");
#endif

            //var binds = ListPool<UIEventBind>.Get();
            //transform.GetComponents(binds);


            //  ListPool<UIEventBind>.Put(binds);

            // foreach (Transform child in transform)
            // {
            //     InitializeBindsDeep(child);
            // }
        }

        private static void InitializeBindsDeep(Transform transform)
        {
            // if (transform.HasComponent<UIBindEventTable>())
            // {
            //     return;
            // }
            //
            // var binds = ListPool<UIEventBind>.Get();
            // transform.GetComponents(binds);
            // foreach (var bind in binds)
            // {
            //     bind.Initialize(true);
            // }
            //
            // ListPool<UIEventBind>.Put(binds);
            //
            // foreach (Transform child in transform)
            // {
            //     InitializeBindsDeep(child);
            // }
        }

        #endregion
    }
}