using System;
using System.Data;

namespace Project.Core.Models.Utilities.Others
{
    public class Notice
    {
        public string CompanyID { get; set; }
        public int Sl { get; set; }
        public string Title { get; set; }
        public string NoticeBody { get; set; }
        public string AttachedFileUrl { get; set; }
        public bool IsPublished { get; set; }
        public string PublishedDate { get; set; }


        public virtual bool HasFile { get; set; }

        public static Notice ConvertToModel(DataRow row)
        {
            var model = new Notice();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.Sl = Convert.ToInt32(row["Sl"]);
            model.Title = Convert.ToString(row["Title"]);
            model.NoticeBody = Convert.ToString(row["NoticeBody"]);
            model.AttachedFileUrl = Convert.ToString(row["AttachedFileUrl"]);
            model.IsPublished = Convert.ToBoolean(row["IsPublished"]);
            if (!string.IsNullOrEmpty(Convert.ToString(row["PublishedDate"])))
            {
                model.PublishedDate = Convert.ToString(row["PublishedDate"]);
                
            }
            if (!string.IsNullOrEmpty(model.AttachedFileUrl)) { model.HasFile = true; }
            return model;

        }
    }
}
