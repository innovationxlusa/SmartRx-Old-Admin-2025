using System;
using System.Data;

namespace Project.Core.Models.Utilities.Email
{
    public class EmailKeyword
    {
        public string Keyword { get; set; }
        public string KeywordDescription { get; set; }
        public int KeywordFor { get; set; }
       
        public static EmailKeyword ConvertToModel(DataRow row)
        {
            var template = new EmailKeyword();
            template.Keyword = Convert.ToString(row["Keyword"]);
            template.KeywordDescription = Convert.ToString(row["KeywordDescription"]);
            template.KeywordFor = Convert.ToInt32(row["KeywordFor"]);
            return template;

        }
    }
}
