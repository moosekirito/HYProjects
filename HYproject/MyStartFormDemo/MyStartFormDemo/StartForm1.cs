using CheckOne.CFControllers;
using CheckOne.CFTools;
using CheckOne.ClientLib;
using ExcelDataReader;
using JZRZ;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MyStartFormDemo
{
    public partial class StartForm1 : Form
    {
        private CheckOneClient _coClient;
        private SCControlInfo _ctrlInfo;
        private UniDBClient _dbSourve;
        private UniDBClient _dbTarget;
        private InfoFilter infoFilter;
        private DataTable dtExcel;
        private string _moduleName = "DemoModule";
        public StartForm1(string moduleName,CheckOneClient coClient,SCControlInfo ctrlInfo)
        {
            InitializeComponent();
            _moduleName = moduleName;
            _coClient = coClient;
            _ctrlInfo= ctrlInfo;
            infoFilter = new InfoFilter(_moduleName);
            infoFilter.GetInfo(LogWriteLevel.Info, $"==={moduleName} 啟動===", null);
        }
        private void StartForm1_load(object sender, EventArgs e) {
            try {
                LoadBasicConfigure();
                MessageBox.Show("初始化成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("初始化失敗：" + ex.Message);
            }
        }
        private void LoadBasicConfigure() {
            try
            {
                string conn1 = _coClient.CreateRemotingDBConnectString("LoginConnect");
                _dbSourve = UniDBOper.GetDBConnectionObject(UniDBType.CheckOneRemoting, conn1);
                infoFilter.GetInfo(LogWriteLevel.Info, "[DB] DemoSourceDB 連線成功", null);
                string conn2 = _coClient.CreateRemotingDBConnectString("資料處理連線");
                _dbTarget = UniDBOper.GetDBConnectionObject(UniDBType.CheckOneRemoting, conn2);
                infoFilter.GetInfo(LogWriteLevel.Info, "[DB] DemoTargetDB  連線成功", null);
            }
            catch (Exception ex){
                infoFilter.GetInfo(LogWriteLevel.Error, "建立資料庫失敗", ex);
                throw;
            }
        }

      
   
        private void btnLoadExcel_Click(object sender, EventArgs e)
        {
            infoFilter.GetInfo(LogWriteLevel.Info, "[按鈕]匯入excel", null);
            try { 
                OpenFileDialog op = new OpenFileDialog();
                op.Filter = "Excel Files|*.xlsx;*.xls";
                op.Title = "選擇excel檔";
                op.RestoreDirectory = true;

                if (op.ShowDialog() == DialogResult.OK)
                {
                    string filePath = Path.GetDirectoryName(op.FileName);
                    string fileName = Path.GetFileName(op.FileName);

                    string msg = "";
                    DataSet ds = FileReaderTrans.FileReaderTrans.ReaderToDataSet(filePath + "\\", fileName, out msg);
                    if (msg != "")
                    {
                        MessageBox.Show(msg);
                        return;
                    }
                    dtExcel = ds.Tables[0];

                    gvExcel.DataSource = dtExcel;
                    gvExcel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    cmbColKey.Items.Clear();
                    cmbColCheck.Items.Clear();

                    foreach (DataColumn col in dtExcel.Columns)
                    {
                        cmbColKey.Items.Add(col.ColumnName);
                        cmbColCheck.Items.Add(col.ColumnName);
                    }

                    infoFilter.GetInfo(LogWriteLevel.Info, "[成功] Excel 讀取完成", null);
                }
            }
            catch (Exception ex)
            {
                infoFilter.GetInfo(LogWriteLevel.Error, "[錯誤] 匯入 Excel 失敗", ex);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMatch_Click(object sender, EventArgs e)
        {
            if (dtExcel == null)
            {
                MessageBox.Show("請先匯入 Excel！");
                return;
            }

            if (cmbColKey.Text == "" || cmbColCheck.Text == "")
            {
                MessageBox.Show("請選擇要比對的欄位");
                return;
            }

            string uid = Guid.NewGuid().ToString();

            try
            {
                int count = 0;

                for (int i = 0; i < dtExcel.Rows.Count; i++)
                {
                    string col1 = dtExcel.Rows[i][cmbColKey.Text].ToString();
                    string col2 = dtExcel.Rows[i][cmbColCheck.Text].ToString();
                    string col3 = (dtExcel.Columns.Count > 2) ? dtExcel.Rows[i][2].ToString() : "";
                    string col4 = (dtExcel.Columns.Count > 3) ? dtExcel.Rows[i][3].ToString() : "";

                    List<DbParameter> parms = new List<DbParameter>();
                    parms.Add(new SqlParameter("@UID", uid));
                    parms.Add(new SqlParameter("@Num", (i + 1)));
                    parms.Add(new SqlParameter("@Col1", col1));
                    parms.Add(new SqlParameter("@Col2", col2));
                    parms.Add(new SqlParameter("@Col3", col3));
                    parms.Add(new SqlParameter("@Col4", col4));
                    parms.Add(new SqlParameter("@DeptID", _ctrlInfo.LoginUser.DeptID));
                    parms.Add(new SqlParameter("@UserID", _ctrlInfo.LoginUser.UserID));
                    parms.Add(new SqlParameter("@CreateTime", DateTime.Now.ToString("yyyyMMddHHmmss")));

                    string SQL = @"INSERT INTO DemoMatch
                           (UID, Num, Col1, Col2, Col3, Col4, DeptID, UserID, CreateTime)
                           VALUES (@UID, @Num, @Col1, @Col2, @Col3, @Col4, @DeptID, @UserID, @CreateTime)";

                    _dbTarget.ExecuteSQL(SQL, parms.ToArray());
                    count++;
                }

                infoFilter.GetInfo(LogWriteLevel.Info, $"[比對] 已寫入 {count} 筆資料", null);

                string sqlGet = "EXEC USP_DemoMatchGet @UID";
                DataTable dtResult = _dbTarget.GetDataTable(sqlGet, new SqlParameter("@UID", uid));

                gvExcel.DataSource = dtResult;
                gvExcel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                MessageBox.Show("比對完成！");

            }
            catch (Exception ex)
            {
                infoFilter.GetInfo(LogWriteLevel.Error, "[比對錯誤]", ex);
                MessageBox.Show("比對失敗：" + ex.Message);
            }
        }

      
    }
}
