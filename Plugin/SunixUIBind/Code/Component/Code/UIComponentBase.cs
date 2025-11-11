/*
 * @Author: sunweihang
 * @Description: UIComponentBase
 * @Date: 2025年11月11日 星期二
 */

using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SunixUIBind.Code
{
    [Serializable]
    public class UIComponentBase
    {
        //组件名称
        [SerializeField] [LabelText("组件名称")] public string Name;

        [SerializeField] [LabelText("组件")] public Component Component;
    }
}