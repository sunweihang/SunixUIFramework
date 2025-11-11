/*
 * @Author: sunweihang
 * @Description: UIDataBind_LifeCycle
 * @Date: 2025年11月4日 星期二
 */


using System;
using System.Collections.Generic;
using SunixUIFramework;

namespace SunixUIBind
{
    /// <summary>
    /// 数据绑定文件的生命周期控制
    /// 注意，此处是运行时的生命周期
    /// </summary>
    public abstract partial class UIDataBind
    {
        /// <summary>
        /// 数据绑定标识
        /// 标记当前组件是否初始化完毕
        /// 未进行初始化时，则应去生成的运行时代码中获取数据
        /// </summary>
        private bool m_Binded;


        //会被上一级的UIDataTable初始化
        //也可以被自己初始化 根据顺序
        internal void Initialize(bool refresh = false)
        {
#if !GAME_RUNTIME
            if (!refresh && m_Binded) return;
            m_Binded = true;
            RefreshDataTable();
            UnBindData();
            BindData();
            OnRefreshData();
#endif
        }


        /// <summary>
        /// 销毁
        /// </summary>
        protected void OnDestroy()
        {
            UnBindData();
            m_Binded = false;
        }

        public void PowerOnValidate()
        {
            m_Binded = false;
            OnValidate();
        }

        protected void Update()
        {
            if (m_Binded)
            {
                return;
            }

            OnValidate();
        }

        /// <summary>
        /// 有效性检测
        /// 绑定操作只能在编辑器中进行
        /// </summary>
        protected void OnValidate()
        {
            if (UIOperationHelper.IsPlaying() && m_Binded)
            {
                return;
            }
#if GAME_RUNTIME
            if (m_CdeTable == null)
            {
                m_CdeTable = this.GetComponentInParentHard<UIBindCDETableRuntime>();
            }

            if (!m_CdeTable.DataInit)
            {
                return;
            }
#endif

            m_Binded = true;
            RefreshDataTable();

            UnBindData();
            BindData();
            OnRefreshData();
        }
    }
}