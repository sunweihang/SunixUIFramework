/*
 * @Author: sunweihang
 * @Description: UIBindCDETableRuntime_Data
 * @Date: 2025年11月9日 星期日
 */

using System.Collections.Generic;
using SunixUIBind;

namespace SunixUIFramework
{
    public partial class UIBindCDETableRuntime
    {
        /// <summary>
        /// 数据绑定字典
        /// </summary>
        private Dictionary<string, UIDataSelect> m_DataSelectDic = new Dictionary<string, UIDataSelect>();

        /// <summary>
        /// 数据表初始化完成标记
        /// </summary>
        private bool m_DataInit = false;

        public bool DataInit => m_DataInit;

        /// <summary>
        /// 存储数据
        /// </summary>
        /// <param name="data"></param>
        public void SetData(UIData data)
        {
            m_DataSelectDic.Add(data.Name, new UIDataSelect(data));
        }

        public void SetDataInit()
        {
            m_DataInit = true;
        }

        /// <summary>
        /// 实际上，这个代码在运行时不起任何作用
        /// </summary>
        /// <param name="dataName"></param>
        /// <returns></returns>
        public UIData FindData(string dataName)
        {
            if (m_DataSelectDic.TryGetValue(dataName, out var dataSelect))
            {
                return dataSelect.Data;
            }

            return null;
        }

        /// <summary>
        /// 获取指定的数据选择
        /// </summary>
        /// <param name="dataName"></param>
        /// <returns></returns>
        public UIDataSelect FindDataSelect(string dataName)
        {
            if (m_DataSelectDic.TryGetValue(dataName, out var dataSelect))
            {
                return dataSelect;
            }

            return null;
        }
    }
}