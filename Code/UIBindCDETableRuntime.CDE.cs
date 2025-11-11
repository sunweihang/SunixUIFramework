/*
 * @Author: sunweihang
 * @Description: UIBindCDETableRuntime_CDE
 * @Date: 2025年11月11日
 */

using System.Collections.Generic;
using System.Text.RegularExpressions;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SunixUIFramework
{
    public partial class UIBindCDETableRuntime
    {
        [SerializeField]
        [LabelText("编辑时所有公共组件")]
        [ReadOnly]
        [PropertyOrder(1000)] //生成UI类时使用
        [ShowInInspector]
        internal List<UIBindCDETableRuntime> AllChildCdeTable = new List<UIBindCDETableRuntime>();

        private Dictionary<string, UIBase> m_AllChildUIBase = new Dictionary<string, UIBase>();


        /// <summary>
        /// 搜索CDE对象
        /// </summary>
        [Button("搜索子对象中的CDE")]
        public void SearchCDE()
        {
            AllChildCdeTable.Clear();
            AddCdeTable(ref AllChildCdeTable, transform);
            CheckAddCdeTable(ref AllChildCdeTable, this);
        }

        private static void CheckAddCdeTable(ref List<UIBindCDETableRuntime> addCdeTable,
            UIBindCDETableRuntime cdeTable)
        {
            if (cdeTable.UICodeType != EUICodeType.Panel)
                return;

            for (var i = addCdeTable.Count - 1; i >= 0; i--)
            {
                var targetTable = addCdeTable[i];
                var parent = (RectTransform)targetTable.gameObject.transform.parent;
                var parentName = parent.name;

                //这里使用的是强判断 如果使用|| 可以弱判断根据需求  如果遵守View规则是没有问题的
                if (parentName.Contains(UIStaticHelper.UIParentName) &&
                    parentName.Contains(targetTable.gameObject.name))
                {
                    addCdeTable.RemoveAt(i);
                }
            }
        }

        internal UIBase FindUIBase(string uiName)
        {
            if (!m_AllChildUIBase.ContainsKey(uiName))
            {
                Debug.LogError($"{name} 不存在 {uiName} 请检查");
                return null;
            }

            return m_AllChildUIBase[uiName];
        }

        public T FindUIBase<T>(string uiName) where T : UIBase
        {
            return (T)FindUIBase(uiName);
        }

        private static void AddCdeTable(ref List<UIBindCDETableRuntime> cdeTable, Transform transform)
        {
            var childCount = transform.childCount;
            if (childCount <= 0) return;

            for (var i = childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i);
                var childCde = child.GetComponent<UIBindCDETableRuntime>();

                if (childCde == null)
                {
                    AddCdeTable(ref cdeTable, child);
                    continue;
                }

                if (string.IsNullOrEmpty(childCde.PkgName) || string.IsNullOrEmpty(childCde.ResName)) continue;
                if (childCde.UICodeType == EUICodeType.Panel)
                {
                    Debug.LogError($"{transform.name} 公共组件嵌套了 其他面板 这是不允许的 {childCde.ResName} 已跳过忽略");
                    continue;
                }

                var newName = Regex.Replace(childCde.name, NameUtility.NameRegex, "");
                if (childCde.name != newName)
                {
                    childCde.name = newName;
                }

                cdeTable.Add(childCde);
            }
        }
    }
}