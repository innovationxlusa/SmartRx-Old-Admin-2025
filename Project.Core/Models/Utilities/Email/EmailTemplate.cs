using System;
using System.Data;

namespace Project.Core.Models.Utilities.Email
{

    public enum EmailTemplates
    {
        ApplicantDetails = 1,
        LeaveApplicationDetails = 2,
        VisitApplicationDetails = 3,
        PasswordChanged = 4,
        UserCreated=5,
        UserUpdated=6,
        ResignationApplication = 7,
        ResignationRecommend=8,
        ResignationReject=9,
        ResignationApproved=10,
        ResignationCancelled=11,
        TrainingRequisition = 12,
        TrainingRequisitionApproval = 13,
    }

    public class EmailTemplate
    {
        public string CompanyID { get; set; }
        public string TemplateID { get; set; }
        public string TemplateName { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public bool IsSystemRequired { get; set; }


        public static EmailTemplate ConvertToModel(DataRow row)
        {
            var template = new EmailTemplate();
            template.CompanyID = Convert.ToString(row["CompanyID"]);
            template.TemplateID = Convert.ToString(row["TemplateID"]);
            template.TemplateName = Convert.ToString(row["TemplateName"]);
            template.EmailBody = Convert.ToString(row["EmailBody"]);
            template.EmailSubject = Convert.ToString(row["EmailSubject"]);
            template.IsSystemRequired = Convert.ToBoolean(row["IsSystemRequired"]);

            return template;

        }

    }
}
