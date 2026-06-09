using Framework.Services.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Repositories.Messages
{
    public class GetMessageRepository : IGetMessageRepository
    {
        //private string messagesXmlPath = @"wwwroot/XML/Messages.xml"; // مسیر فایل پیام‌ها       
        private string messagesXmlPath = Environment.CurrentDirectory + @"/wwwroot/XML/Messages.xml"; // مسیر فایل پیام‌ها       

        // private string logXmlPath = Environment.CurrentDirectory + "/bin/Debug/net8.0/XMLLog/MyLog.xml";
        private string logXmlPath = Environment.CurrentDirectory + "/wwwroot/XML/MyLog.xml";

        private DataSet BuildMyXMLLog(string ControllerName, string ActionName, int ID, string Exception, DateTime t)
        {
            DataSet ds = new DataSet(dataSetName: "ErrorList");
            DataTable dtb = new DataTable(tableName: "Errors");
            DataColumn dc = new DataColumn(columnName: "ControllerName", typeof(System.String));
            dtb.Columns.Add(dc);
            dc = new DataColumn(columnName: "ActionName", typeof(System.String));
            dtb.Columns.Add(dc);
            dc = new DataColumn(columnName: "ID", typeof(System.Int32));
            dtb.Columns.Add(dc);
            dc = new DataColumn(columnName: "ErrorDate", typeof(System.DateTime));
            dtb.Columns.Add(dc);
            dc = new DataColumn(columnName: "ErrorMessage", typeof(System.String));
            dtb.Columns.Add(dc);
            ds.Tables.Add(dtb);
            DataRow dataRow = ds.Tables["Errors"].NewRow();
            dataRow["ControllerName"] = ControllerName;
            dataRow["ActionName"] = ActionName;
            dataRow["ID"] = ID;
            dataRow["ErrorDate"] = t;
            dataRow["ErrorMessage"] = Exception;
            ds.Tables["Errors"].Rows.Add(dataRow);
            ds.WriteXml(logXmlPath);
            return ds;

        }

        public string GetLogError(string ControllerName, string ActionName, int ID, string mesasage)
        {
            if (!System.IO.File.Exists(logXmlPath))
            {
                DataSet ds = BuildMyXMLLog(ControllerName, ActionName, ID, mesasage, DateTime.Now);
            }
            else
            {
                DataSet ds = new DataSet();
                ds.ReadXml(logXmlPath);
                DataRow dataRow = ds.Tables["Errors"].NewRow();
                dataRow["ControllerName"] = ControllerName;
                dataRow["ActionName"] = ActionName;
                dataRow["ID"] = ID;
                dataRow["ErrorDate"] = DateTime.Now;
                dataRow["ErrorMessage"] = mesasage;
                ds.Tables["Errors"].Rows.Add(dataRow);
                ds.WriteXml(logXmlPath);
            }
            return mesasage;
        }

        public string GetMessage(int sectionID, int messageID)
        {
            DataSet ds = new DataSet();
            ds.ReadXml(messagesXmlPath);
            string errorMessage = string.Empty;

            foreach (DataRow row in ds.Tables["Message"].Rows)
            {
                if (Convert.ToInt32(row["SectionID"]) == sectionID && Convert.ToInt32(row["MessageID"]) == messageID)
                {
                    errorMessage = row["MessageText"].ToString();
                    break;
                }
            }

            return errorMessage;
        }
    }
}
