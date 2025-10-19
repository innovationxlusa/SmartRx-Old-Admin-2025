using Project.Core.Data.Prescription.Interfaces;
using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Repositories
{
    public class FAQSetupRepository: DataCommon, IFAQSetupRepository
    {
        public FAQSetupRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(FAQ model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[FAQQuestions] (QuestionType,SL,Question,Answer,SetDate,EntryUserID)");
            query.Append("VALUES (@QuestionType,@SL,@Question,@Answer,GETDATE(),@UserID)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@QuestionType", Type = DbType.String, Value = model.QuestionType });
            _inputParameters.Add(new Parameter { Name = "@SL", Type = DbType.String, Value = model.SL });
            _inputParameters.Add(new Parameter { Name = "@Question", Type = DbType.String, Value = model.Question });
            _inputParameters.Add(new Parameter { Name = "@Answer", Type = DbType.String, Value = string.IsNullOrEmpty(model.Answer) ? (object)DBNull.Value : model.Answer });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(FAQ model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_CreateFAQ] @QuestionType,@SelectedID,@SL,@Question,@Answer,@UserID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@QuestionType", Type = DbType.String, Value = model.QuestionType });
            _inputParameters.Add(new Parameter { Name = "@SelectedID", Type = DbType.String, Value = model.SelectedID });
            _inputParameters.Add(new Parameter { Name = "@SL", Type = DbType.String, Value = model.SL });
            _inputParameters.Add(new Parameter { Name = "@Question", Type = DbType.String, Value = model.Question });
            _inputParameters.Add(new Parameter { Name = "@Answer", Type = DbType.String, Value = string.IsNullOrEmpty(model.Answer) ? (object)DBNull.Value : model.Answer });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public IEnumerable<FAQ> GetAll(string questionType, string selectedId)
        {
            var query = new StringBuilder();
            if (string.IsNullOrEmpty(selectedId))
            {
                query.Append("SELECT * From [Prescription].[FAQQuestions] Where QuestionType=@QuestionType Order By SL ASC");
            }
            else
            {
                if (questionType == "Lab")
                {
                    query.Append("SELECT q.QuestionType,q.SL,q.Question,t.Answer From [Prescription].[FAQQuestions] q Left Join (Select * From [Prescription].[LabFAQ] Where TestID=@SelectedID) t on t.Question=q.Question  Where q.QuestionType=@QuestionType Order By q.SL ASC");
                }
                else
                {
                    query.Append("SELECT q.QuestionType,q.SL,q.Question,t.Answer From [Prescription].[FAQQuestions] q Left Join (Select * From [Prescription].[MedicineFAQ] Where ProductID=@SelectedID) t on t.Question=q.Question  Where q.QuestionType=@QuestionType Order By q.SL ASC");
                }
            }
            
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@QuestionType", Type = DbType.String, Value = questionType });
            _inputParameters.Add(new Parameter { Name = "@SelectedID", Type = DbType.String, Value = string.IsNullOrEmpty(selectedId)? (object)DBNull.Value : selectedId });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select FAQ.ConvertToModel(row));
            return null;
        }

        public IEnumerable<FAQ> GetList(string type, string filter)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_GetSelectionListForFAQ] @Type,@Filter");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@Type", Type = DbType.String, Value = type });
            _inputParameters.Add(new Parameter { Name = "@Filter", Type = DbType.String, Value = filter });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select FAQ.ConvertToList(row));
            return null;
        }
    }
}
