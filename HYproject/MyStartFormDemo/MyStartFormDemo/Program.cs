using System;
using System.Windows.Forms;
using CheckOne.CFTools;
using CheckOne.ClientLib;
using CheckOne.CFControllers;

namespace MyStartFormDemo
{
    internal static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try {
                var pubConfig = new ConfigSets(AppDomain.CurrentDomain.BaseDirectory + "\\config\\pubSet.config");

                CheckOneClient co = new CheckOneClient
                {
                    ServerUri = pubConfig["RemotingUri"],
                    ImageServerUri = pubConfig["ImageRemotingUri"]
                };

                string loginMsg = co.SystemLogin("9999","9999","9999");
                if (!string.IsNullOrEmpty(loginMsg))
                {
                    MessageBox.Show("登入失敗" + loginMsg);
                    return;
                }
                SCControlInfo ctrlInfo = new SCControlInfo()
                {
                    LoginUser = new SCUserInfo
                    {
                        DeptID = "D001",
                        UserID = "U001",
                        UserName = "測試人員",
                        DeptName = "測試部門"
                    }
                };
                Application.Run(new StartForm1("DemoModule", co, ctrlInfo));

            }
            catch (Exception ex)
            {
                MessageBox.Show("程式啟動失敗：" + ex.Message);
            }
        }
    }
}
