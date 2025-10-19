using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Project.Core.Data.Common.Interfaces;
using System.Data;
using Project.Core.Models.Common;
using Utility.Models;

namespace Project.Core.Data.Common.Repositories
{
    public class DashboardRepository : DataCommon, IDashboardRepository
    {
        public DashboardRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<UploadedPrescriptions> GetUploadedPrescriptions(AppSession session)
        {
            var query = new StringBuilder();
            query.Append("Declare @Number int,@LockedFiles int ");
            query.Append("Select @Number=ISNULL(NumberOfPrescriptionsForEntry,0) From [Configuration].[SystemConfiguration] ");
            query.Append("Select @LockedFiles=COUNT(*) From [Prescription].[UploadedPrescription] Where IsLocked=1 AND IsReported=0 AND IsCompleted=0 AND LockedBy=@UserID ");
            query.Append("Update p Set p.IsLocked=1,p.LockedBy=@UserID,p.LockDate=GETDATE() From [Prescription].[UploadedPrescription] p ");
            query.Append("Inner Join (Select * From [Prescription].[UploadedPrescription] Where IsLocked=1 AND IsReported=0 AND IsCompleted=0 AND LockedBy=@UserID ");
            query.Append("Union Select top (@Number-ISNULL(IIF(@Number >= @LockedFiles,@LockedFiles,0),0)) * From [Prescription].[UploadedPrescription] Where IsLocked=0 AND IsReported=0 AND IsCompleted=0 Order By CAST(PrescriptionID as int) ASC) l on l.UserID=p.UserID AND l.PrescriptionID=p.PrescriptionID AND l.UploadDate=p.UploadDate ");
            query.Append("Select *, 0 IsUpdate From [Prescription].[UploadedPrescription] Where IsLocked=1 AND IsReported=0 AND IsCompleted=0 AND LockedBy=@UserID Order By CAST(PrescriptionID as int) ASC ");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = session.UserId });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select UploadedPrescriptions.ConvertToModel(row));
            return null;
        }

        public IEnumerable<UploadedPrescriptions> GetUploadedPrescriptionsForModification(AppSession session)
        {
            var query = new StringBuilder();
            query.Append("Select *, 1 IsUpdate From [Prescription].[UploadedPrescription] p ");
            query.Append("Inner Join [Prescription].[PrescriptionMaster] m on m.PrescriptionID=p.PrescriptionID ");
            query.Append("Where p.IsCompleted=1 AND p.IsApproved=0 AND m.IsUpdated=0 AND p.EntryUserID=@UserID Order By CAST(p.PrescriptionID as int) DESC ");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = session.UserId });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select UploadedPrescriptions.ConvertToModel(row));
            return null;
        }

        public DashboardData GetDashboardData(AppSession session)
        {
            var query = new StringBuilder();
            query.Append("Select AllFiles,TotalRejected,AvailableForEntry,TotalSent,TotalApprovedAgainstEntry,TotalLocked,TotalApproved,AvailableForApproval,AvailableForRecommendation,TotalRecommended From ");
            query.Append("(Select @UserID UserID,Count(*) AllFiles From [Prescription].[UploadedPrescription] p) a ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,Count(*) AvailableForEntry From [Prescription].[UploadedPrescription] p Where p.IsLocked=0 AND p.IsCompleted=0) m on m.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,COUNT(*) TotalSent From [Prescription].[UploadedPrescription] p Where p.EntryUserID=Case When @UserID=0 Then p.UserID Else @UserID End) b on b.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,COUNT(*) TotalApprovedAgainstEntry From [Prescription].[UploadedPrescription] p Where p.EntryUserID=Case When @UserID=0 Then p.UserID Else @UserID End AND p.IsApproved=1) c on c.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,COUNT(*) TotalLocked From [Prescription].[UploadedPrescription] p Where p.LockedBy=Case When @UserID=0 Then p.LockedBy Else @UserID End AND p.IsLocked=1 AND p.IsCompleted=0) d on d.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,COUNT(*) TotalApproved From [Prescription].[UploadedPrescription] p Where p.ApproverID=Case When @UserID=0 Then p.ApproverID Else @UserID End AND p.IsApproved=1) e on e.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,COUNT(*) TotalRejected From [Prescription].[UploadedPrescription] p Where p.ApproverID=Case When @UserID=0 Then p.UserID Else @UserID End AND p.IsApproved=0) g on g.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,Count(*) AvailableForApproval From [Prescription].[UploadedPrescription] p Where p.IsCompleted=1 AND p.IsApproved=0 AND p.IsRecommended=1) f on f.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,Count(*) AvailableForRecommendation From [Prescription].[UploadedPrescription] p Where p.IsCompleted=1 AND p.IsRecommended=0 AND p.IsApproved=0 AND p.ApproverID IS NULL) ar on f.UserID=a.UserID ");
            query.Append("Left Join( ");
            query.Append("Select @UserID UserID,COUNT(*) TotalRecommended From [Prescription].[UploadedPrescription] p Where p.RecommenderID=Case When @UserID=0 Then p.UserID Else @UserID End AND p.IsRecommended=1) r on g.UserID=a.UserID ");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = session.UserId });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select DashboardData.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public IEnumerable<DashboardChart> GetDashboardChartData(string type)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_DashboardCharts] @Type");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@Type", Type = DbType.String, Value = type });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select DashboardChart.ConvertToModel(row));
            return null;
        }
    }
}
