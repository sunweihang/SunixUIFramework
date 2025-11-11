/*
 * @Author: sunweihang
 * @Description: UIDataBind_Export
 * @Date: 2025年11月4日 星期二
 */

using System.Collections.Generic;
using UnityEngine;


namespace SunixUIBind
{
    /// <summary>
    /// 以下代码仅有子类在编辑下实现
    ///
    /// 所有的配置文件存储在组件所对应的Odin序列化文件中
    /// </summary>
    public abstract partial class UIDataBind : MonoBehaviour
    {
        /// <summary>
        /// 绑定
        /// 数据绑定在当前组件所对应的Odin序列化文件上
        /// 此处代码应该分成两个部分的实现：
        /// A、运行时的绑定
        /// B、编辑器的绑定
        /// </summary>
        protected abstract void BindData();

        /// <summary>
        /// 解绑
        /// 此处代码应该分成两个部分的实现：
        /// A、运行时的解绑
        /// B、编辑器的解绑
        /// </summary>
        protected abstract void UnBindData();

        /// <summary>
        /// 刷新
        /// 所有绑定 解绑过后刷新
        /// 相当于初始化 所以之类非必要不要自己写Awake Start之类的
        /// 记得一定要调用base.OnRefreshData(); 以免多重基础后的错误问题
        /// </summary>
        protected virtual void OnRefreshData()
        {
        }
    }
}