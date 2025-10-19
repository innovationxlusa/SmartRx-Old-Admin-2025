using System;
using System.Collections.Generic;
using System.IO;
using System.Transactions;
using System.Web;
using Project.Core.BLL.Utilities.Others.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Data.Utilities.Others.Interfaces;
using Project.Core.Data.Utilities.Others.Repositories;
using Project.Core.Models.Security;
using Project.Core.Models.Utilities.Others;
using Utility.BLL;
using Utility.Data.Repositories;
using Utility.Models;

namespace Project.Core.BLL.Utilities.Others.Manager
{
    public class NoticeManager : BllCommon, INoticeManager
    {

        #region Private Variable

        private readonly INoticeRepository _iNoticeRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;
        private readonly IUserLogRepository _iUserLogRepository;

        #endregion

        #region Constructor

        public NoticeManager()
        {
            _iNoticeRepository = new NoticeRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
        }

        #endregion

        #region Public Method

        public Message Create(Notice notice, HttpPostedFileBase file, AppSession appSession)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();

                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.PublishNotice);

                    if (permission == null)
                    {
                        return SetMessages.SetNoPermissionMessage();
                    }

                    var info = _iNoticeRepository.Get(notice.CompanyID, notice.Sl);


                   int sl = info != null ? info.Sl : _iNoticeRepository.GetNewSl(notice.CompanyID);
                    var path = string.Empty;

                    #region File Management

                    if (file != null && file.ContentLength > 0)
                    {
                        if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/UploadedFile/")))
                        {
                            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/UploadedFile/"));
                        }
                        if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/UploadedFile/Notice")))
                        {
                            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/UploadedFile/Notice"));
                        }
                        
                        string extention = Path.GetExtension(file.FileName);
                        path = Path.Combine(HttpContext.Current.Server.MapPath("~/UploadedFile/Notice"), sl + extention);
                        if (File.Exists(path))
                        {
                            File.Delete(path);
                        }
                        file.SaveAs(path);
                    }
                    notice.AttachedFileUrl = path;

                    if (notice.IsPublished)
                    {
                        notice.PublishedDate = new DateTimeRepository(_dbContext).GetServerDate().ToString();
                    }

                    #endregion


                    if (info != null)
                    {
                        if (permission.CanModify)
                        {
                            //if (info.IsPublished)
                            //{
                            //    return SetMessages.SetInformationMessage("You can't update this information because this notice is already published.");
                            //}
                            if (string.IsNullOrEmpty(notice.AttachedFileUrl))
                            {
                                notice.AttachedFileUrl = info.AttachedFileUrl;
                            }
                           
                            var affectedRow = _iNoticeRepository.Update(notice, appSession);

                            message = affectedRow > 0 
                                ? SetMessages.SetSuccessMessage("Notice Information Updated Successfully.")
                                : SetMessages.SetInformationMessage("Notice Information Update Failed.");

                           _iUserLogRepository.Create((int)ScreenList.PublishNotice, "Update", "Create", "Update Notice Information, Sl :" + notice.Sl, appSession);

                        }
                        else
                        { return SetMessages.SetNoModifyPermissionMessage(); }
                    }
                    else
                    {
                        if (permission.CanAdd)
                        {
                            notice.Sl = sl;
                            var affectedRow = _iNoticeRepository.Create(notice, appSession);
                            message = affectedRow > 0 ? SetMessages.SetSuccessMessage("Notice Information Created Successfully.") : SetMessages.SetSuccessMessage("Notice Information Create Failed.");
                           _iUserLogRepository.Create((int)ScreenList.PublishNotice, "Create", "Create", "Create Notice, Sl :" + notice.Sl, appSession);
                        }
                        else
                        {
                            return SetMessages.SetNoAddPermissionMessage();
                        }
                    }

                   

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message Delete(string companyId, int sl)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();

                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(CurrentSession.GetCurrentSession().RoleId, "0" + (int)ScreenList.PublishNotice);
                    if (permission == null)
                    {
                        return SetMessages.SetNoPermissionMessage();
                    }
                    if (!permission.CanDelete)
                    {
                        return SetMessages.SetNoDeletePermissionMessage();
                    }

                    var info = _iNoticeRepository.Get(companyId, sl);
                    //if (info.IsPublished)
                    //{
                    //    return SetMessages.SetInformationMessage("You can't delete this information because this notice is already published.");
                    //}

                    var affectedRow = _iNoticeRepository.Delete(companyId, sl);

                    message = affectedRow > 0
                                       ? SetMessages.SetSuccessMessage("Notice deleted successfully.")
                                       : SetMessages.SetErrorMessage("Delete operation failed.");

                   _iUserLogRepository.Create((int)ScreenList.PublishNotice, "Delete", "Delete", "DeleteNotice Information, Sl :" + sl, CurrentSession.GetCurrentSession());

                    ts.Complete();
                }
                catch (Exception exception)
                {
                    message = SetMessages.SetErrorMessage(exception.Message.Substring(0, 50)
                        == "The DELETE statement conflicted with the REFERENCE"
                        ? "You can't delete this information because it's already used."
                        : "Delete operation failed.");
                }
                finally
                {
                    _dbContext.Close();
                }
                return message;

            }
        }

        public Notice Get(string companyId, int sl)
        {
            try
            {
                _dbContext.Open();
                return _iNoticeRepository.Get(companyId, sl);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<Notice> GetAll(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iNoticeRepository.GetAll(companyId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<Notice> GetAll(string companyId, string fromPublishedDate, string toPublisheDate)
        {
            try
            {
                _dbContext.Open();
                return _iNoticeRepository.GetAll(companyId, fromPublishedDate,toPublisheDate);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }
        #endregion

    }
}
