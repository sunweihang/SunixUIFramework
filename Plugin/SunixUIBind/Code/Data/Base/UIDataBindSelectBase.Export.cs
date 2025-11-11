/*
 * @Author: sunweihang
 * @Description: UIDataBindSelectBase_Export
 * @Date: 2025年11月4日 星期二
 */

namespace SunixUIBind
{
    /// <summary>
    /// 需要子类进行覆写的方法
    /// </summary>
    public abstract partial class UIDataBindSelectBase : UIDataBind
    {
        /// <summary>
        /// 数据改变时
        /// </summary>
        protected abstract void OnValueChanged();


        //没有特别需要处理的 但是为了结构一致 所以继承的都要调用
        //要调用base.OnRefreshData(); 以免多重基础后的错误问题
        protected override void OnRefreshData()
        {
            OnValueChanged();
        }

        /// <summary>
        /// 可选择类型 用掩码
        /// </summary>
        /// <returns></returns>
        protected abstract int Mask();

        /// <summary>
        /// 可选择最大数量 默认最大
        /// </summary>
        /// <returns></returns>
        protected virtual int SelectMax()
        {
            return int.MaxValue;
        }
    }
}