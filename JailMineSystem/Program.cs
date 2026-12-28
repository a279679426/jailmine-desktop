using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using JailMineSystem.Views;

namespace JailMineSystem
{
    internal static class Program
    {
        /// <summary>
        /// 当前登录用户的ID
        /// </summary>
        public static int CurrentUserId { get; set; }

        /// <summary>
        ///  应用程序的主入口点
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Console.WriteLine("Hello staffs");
            // 启动登录窗体
            Application.Run(new LoginForm());
        }
    }
}
