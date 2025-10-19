using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Project.Core.Data.Utilities.Others.Interfaces;
using Project.Core.Models.Utilities.Others;
using Utility.Models;

namespace Project.Core.Data.Utilities.Others.Repositories
{
    public class NoticeRepository : DataCommon, INoticeRepository
    {
        public NoticeRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(Notice notice, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append(" INSERT INTO Configuration.Notice(companyId,Sl,Title,NoticeBody,AttachedFileUrl,IsPublished,PublishedDate,SetDate,UserId) ");
            query.Append(" VALUES( @CompanyID,@Sl,@Title,@NoticeBody,@AttachedFileUrl,@IsPublished,@PublishedDate,GetDate(),@UserId )");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = notice.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@Sl", Type = DbType.Int32, Value = notice.Sl });
            _inputParameters.Add(new Parameter { Name = "@Title", Type = DbType.String, Value = notice.Title });
            _inputParameters.Add(new Parameter { Name = "@NoticeBody", Type = DbType.String, Value = string.IsNullOrEmpty(notice.NoticeBody) ? (object)DBNull.Value:notice.NoticeBody });
            _inputParameters.Add(new Parameter { Name = "@AttachedFileUrl", Type = DbType.String, Value = string.IsNullOrEmpty(notice.AttachedFileUrl) ? (object)DBNull.Value:notice.AttachedFileUrl });
            _inputParameters.Add(new Parameter { Name = "@IsPublished", Type = DbType.Boolean, Value = notice.IsPublished });
            _inputParameters.Add(new Parameter { Name = "@PublishedDate", Type = DbType.Date, Value = string.IsNullOrEmpty(Convert.ToString(notice.PublishedDate)) ? (object)DBNull.Value:notice.PublishedDate });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(Notice notice, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append(" UPDATE Configuration.Notice SET Title =@Title,NoticeBody =@NoticeBody,AttachedFileUrl=@AttachedFileUrl");
            query.Append(" ,IsPublished =@IsPublished,PublishedDate =@PublishedDate,SetDate=GetDate(),UserId=@UserId");
            query.Append(" WHERE CompanyID = @CompanyID  AND Sl=@Sl");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = notice.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@Sl", Type = DbType.Int32, Value = notice.Sl });
            _inputParameters.Add(new Parameter { Name = "@Title", Type = DbType.String, Value = notice.Title });
            _inputParameters.Add(new Parameter { Name = "@NoticeBody", Type = DbType.String, Value = string.IsNullOrEmpty(notice.NoticeBody) ? (object)DBNull.Value : notice.NoticeBody });
            _inputParameters.Add(new Parameter { Name = "@AttachedFileUrl", Type = DbType.String, Value = string.IsNullOrEmpty(notice.AttachedFileUrl) ? (object)DBNull.Value : notice.AttachedFileUrl });
            _inputParameters.Add(new Parameter { Name = "@IsPublished", Type = DbType.Boolean, Value = notice.IsPublished });
            _inputParameters.Add(new Parameter { Name = "@PublishedDate", Type = DbType.Date, Value = string.IsNullOrEmpty(Convert.ToString(notice.PublishedDate)) ? (object)DBNull.Value : notice.PublishedDate });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Delete(string companyId, int sl)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@Sl", Type = DbType.Int32, Value = sl });
            return _dbContext.ExecuteQuery("DELETE FROM Configuration.Notice WHERE CompanyID = @CompanyID  AND Sl=@Sl", _inputParameters);
        }

        public int GetNewSl(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var value = _dbContext.GetSingleString("SELECT MAX(Sl) + 1  FROM Configuration.Notice Where CompanyID =@CompanyID", _inputParameters);
            return !string.IsNullOrEmpty(value) ? Convert.ToInt32(value) : 1;
        }

        public Notice Get(string companyId, int sl)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@Sl", Type = DbType.Int32, Value = sl });
            var dt = _dbContext.GetDataTable("Select * FROM Configuration.Notice WHERE CompanyID = @CompanyID  AND Sl=@Sl", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Notice.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public IEnumerable<Notice> GetAll(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable(" Select * FROM Configuration.Notice WHERE CompanyID = @CompanyID ", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Notice.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Notice> GetAll(string companyId, string fromPublishedDate, string toPublisheDate)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@FromDate", Type = DbType.Date, Value = fromPublishedDate });
            _inputParameters.Add(new Parameter { Name = "@ToDate", Type = DbType.Date, Value = toPublisheDate });

            var dt = _dbContext.GetDataTable(" Select * FROM Configuration.Notice with (nolock) WHERE CompanyID = @CompanyID  AND CAST(CAST(PublishedDate AS Varchar(11)) AS smalldatetime) BETWEEN @FromDate AND @ToDate AND IsPublished = 1 ORDER BY PublishedDate DESC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Notice.ConvertToModel(row));
            return null;
        }
    }
}
