/*
 * @Author: sunweihang
 * @Description: CDETableCreate
 * @Date: 2025年9月17日
 */

using System.Text;

namespace SunixUIFramework.Editor
{
    public static class CDETableCreator
    {
        public static string GetCDETable(UIBindCDETable cdeTable)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("            return new UIBindCDETableRuntime();");
            return sb.ToString();
        }
    }
}