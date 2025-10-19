using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class FAQ
    {
        public string QuestionType { get; set; }
        public int SL { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string SelectedID { get; set; }
        public string GenericID { get; set; }
        public string GenericName { get; set; }
        public string TestID { get; set; }
        public string TestName { get; set; }
        public bool IsUpdated { get; set; }

        public static FAQ ConvertToModel(DataRow row)
        {
            var model = new FAQ();
            model.QuestionType = Convert.ToString(row["QuestionType"]);
            model.SL = Convert.ToInt32(row["SL"]);
            model.Question = Convert.ToString(row["Question"]);
            model.Answer = row.Table.Columns.Contains("Answer") ? Convert.ToString(row["Answer"]) : string.Empty;
            return model;
        }

        public static FAQ ConvertToList(DataRow row)
        {
            var model = new FAQ();
            model.GenericID = row.Table.Columns.Contains("GenericID") ? Convert.ToString(row["GenericID"]) : string.Empty;
            model.GenericName = row.Table.Columns.Contains("GenericName") ? Convert.ToString(row["GenericName"]) : string.Empty;
            model.TestID = row.Table.Columns.Contains("TestID") ? Convert.ToString(row["TestID"]) : string.Empty;
            model.TestName = row.Table.Columns.Contains("TestName") ? Convert.ToString(row["TestName"]) : string.Empty;
            model.IsUpdated = row.Table.Columns.Contains("IsUpdated") ? string.IsNullOrEmpty(Convert.ToString(row["IsUpdated"]))? false : Convert.ToBoolean(row["IsUpdated"]) : false;
            return model;
        }
    }
}
