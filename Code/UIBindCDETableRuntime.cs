/*
 * @Author: sunweihang
 * @Description: UIBindCDETableRuntime
 * @Date: 2025年11月8日 星期六
 */

using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SunixUIFramework
{
    [Serializable]
    public partial class UIBindCDETableRuntime : MonoBehaviour
    {
        [LabelText("关联的CDE表的guid")]
        [SerializeField]
#if UNITY_EDITOR
        [ShowInInspector]
#endif

        [PropertyOrder(-99)]
        [ReadOnly]
        public string LinkGuid;

        [SerializeField] private EUICodeType m_UICodeType;

        [LabelText("组件类型")]
        [ShowInInspector]
        [ReadOnly]
        public EUICodeType UICodeType => m_UICodeType;


        [LabelText("UI包名")] [ReadOnly] public string PkgName;

        [LabelText("UI资源名")] [ReadOnly] public string ResName;


        /// <summary>
        /// 设置类型
        /// </summary>
        /// <param name="type"></param>
        public void SetUICodeType(EUICodeType type)
        {
            m_UICodeType = type;
        }

        /// <summary>
        /// 设置包名和资源名
        /// </summary>
        /// <param name="pkgName"></param>
        /// <param name="resName"></param>
        public void SetPackageInfo(string pkgName, string resName)
        {
            PkgName = pkgName;
            ResName = resName;
        }

        internal void AddUIBase(string uiName, UIBase uiBase)
        {
            if (m_AllChildUIBase.ContainsKey(uiName))
            {
                Debug.LogError($"{name} 已存在 {uiName} 请检查为何重复添加 是否存在同名组件");
                return;
            }

            m_AllChildUIBase.Add(uiName, uiBase);
        }
    }
}