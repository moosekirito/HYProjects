using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using ExcelDataReader;
namespace FileReaderTrans
{
    public class FileReaderTrans
    {
        public static DataSet ReaderToDataSet(string fileDir, string fileName, out string Message)
        {
            Message = "";
            DataSet ds = new DataSet();
            if (!Directory.Exists(fileDir))
            {
                Message = $"資料夾不存在:{fileDir}";
                return ds;
            }
            string fullPath = Path.Combine(fileDir, fileName);

            if (!File.Exists(fullPath))
            {
                Message = $"檔案打不開:{fullPath}";
                return ds;
            }
            string ext = Path.GetExtension(fullPath).ToLower();
            using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                IExcelDataReader reader = null;

                if (ext == ".xls")
                {
                    reader = ExcelReaderFactory.CreateBinaryReader(stream,
                        new ExcelReaderConfiguration
                        {
                            FallbackEncoding = Encoding.GetEncoding("big5")
                        });
                }
                else if (ext == ".xlsx")
                {
                    reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                }
                else if (ext == ".csv") {
                    reader = ExcelReaderFactory.CreateCsvReader(stream,
                        new ExcelReaderConfiguration
                        {
                            FallbackEncoding = Encoding.GetEncoding("big5")
                        });
                }
                else if (ext == ".txt")
                {
                    reader = ExcelReaderFactory.CreateCsvReader(stream,
                        new ExcelReaderConfiguration
                        {
                            FallbackEncoding = Encoding.GetEncoding("big5"),
                            AutodetectSeparators = new char[] { '\t' }
                        });
                }
                else
                {
                    Message = $"不支援的副檔名：{ext}";
                    return ds;
                }
                using (reader)
                {
                    ds = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        UseColumnDataType = false,
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = false
                        }
                    });
                }
                return ds;

            }
        }
    }
}
