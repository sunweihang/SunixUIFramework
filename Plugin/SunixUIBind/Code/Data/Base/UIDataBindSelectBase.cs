/*
 * @Author: sunweihang
 * @Description: UIDataBindSelectBase
 * @Date: 2025年11月4日 星期二
 */

using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace SunixUIBind
{
    /// <summary>
    /// 数据绑定基类
    /// </summary>
    public abstract partial class UIDataBindSelectBase : UIDataBind
    {
        /// <summary>
        /// 数据绑定字典
        /// </summary>
#if UNITY_EDITOR
        [LabelText("所有已绑定数据")]
        [ShowInInspector]
        [DictionaryDrawerSettings(KeyLabel = "数据名称", ValueLabel = "数据内容", IsReadOnly = true,
            DisplayMode = DictionaryDisplayOptions.ExpandedFoldout)]
        [ReadOnly]
        [EnableIf("@SunixUIFramework.UIOperationHelper.CommonShowIf()")]
#endif
        private Dictionary<string, UIDataSelect> m_DataSelectDic = new Dictionary<string, UIDataSelect>();

        /// <summary>
        /// 对外开放的数据绑定字典
        /// </summary>
        public IReadOnlyDictionary<string, UIDataSelect> DataSelectDic => m_DataSelectDic;

        /// <summary>
        /// 已选择的数据的key
        /// </summary>
        [ShowInInspector] [SerializeField] [ReadOnly]
        private List<string> mDataSelectDicKeys = new List<string>();

        public List<string> DataSelectDicKeys => mDataSelectDicKeys;


        #region 快捷获取 方便子类操作

        protected T GetFirstValue<T>(T defaultValue = default)
        {
            if (DataSelectDic.Count <= 0) return default;

            var data = DataSelectDic?.First().Value?.Data;
            return data == null ? default : data.GetValue<T>(defaultValue);
        }

        protected void SetFirstValue<T>(T value, bool force = false)
        {
            if (DataSelectDic.Count <= 0) return;

            DataSelectDic?.First().Value?.Data?.Set<T>(value, force);
        }

        #endregion


        protected override void OnRefreshDataTable()
        {
            m_DataSelectDic.Clear();
            foreach (var iter in mDataSelectDicKeys)
            {
                //设置一个空的，等待后面被赋值
                UIDataSelect select = null;
#if GAME_RUNTIME
                select = CdeTable.FindDataSelect(iter);
                //CdeTable.SetDataSelect(iter, select);
#endif
                //其实只是要名字，数据无所谓
                m_DataSelectDic.Add(iter, select);
            }
        }


        private void UnbindData(string dataName)
        {
            if (m_DataSelectDic.TryGetValue(dataName, out var value))
            {
                UnbindData(value);
            }
        }

        private void UnbindData(UIDataSelect value)
        {
            var data = value?.Data;
            if (data == null)
            {
                // Debug.LogError($"{name}空数据 请检查为什么 当前是否不在预制件编辑器中使用了");
                return;
            }

            data.RemoveValueChangeAction(OnValueChanged);
#if UNITY_EDITOR
            data.OnDataChangAction -= OnNameChanged;
            data.RemoveBind(this);
#endif
        }

        //解除所有绑定
        protected override void UnBindData()
        {
            foreach (var dic in m_DataSelectDic)
            {
                UnbindData(dic.Value);
            }
        }

        protected override void BindData()
        {
            foreach (var dataSelect in m_DataSelectDic)
            {
                var dataName = dataSelect.Key;

                if (string.IsNullOrEmpty(dataName))
                {
                    continue;
                }

                var data = FindData(dataName);
                if (data == null)
                {
                    continue;
                }

                data.AddValueChangeAction(OnValueChanged);
#if UNITY_EDITOR
                data.OnDataChangAction += OnNameChanged;
                data.AddBind(this);
#endif
                dataSelect.Value?.RefreshData(data);
            }

            OnValueChanged();
        }
    }
}