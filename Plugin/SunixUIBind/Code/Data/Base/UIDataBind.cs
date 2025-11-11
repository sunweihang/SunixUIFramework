/*
 * @Author: sunweihang
 * @Description: UIDataBind
 * @Date: 2025年11月4日 星期二
 */

using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SunixUIBind
{
    /// <summary>
    /// 此处将复杂数据的序列化简化为基础序列化
    /// </summary>
    [ExecuteInEditMode]
    [HideLabel]
    [HideReferenceObjectPicker]
    [Serializable]
    public abstract partial class UIDataBind : MonoBehaviour
    {
        internal UIData FindData(string dataName)
        {
            if (string.IsNullOrEmpty(dataName))
            {
                Debug.LogWarning($"{name} 不能找一个空变量 请检查配置");
                return null;
            }

            UIData data = null;
#if GAME_RUNTIME
            data = m_CdeTable?.FindData(dataName);
#else
            data = m_DataTable?.FindData(dataName);
#endif
            if (data == null)
            {
                if (m_CdeTable == null)
                {
                    Debug.LogError($"{name} 未设置变量表 所以无法找到变量 {dataName} 请检查配置");
                    return null;
                }

                Debug.LogError($"{name} 没有找到这个变量 {dataName} 请检查配置");
                return null;
            }

            return data;
        }
    }
}