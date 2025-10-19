using System;
using System.Collections.Generic;
using System.Transactions;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.Data.Common.Repositories;
using Project.Core.Data.Security.Repositories;
using Project.Core.Data.Utilities.Email.Interfaces;
using Project.Core.Data.Utilities.Email.Repositories;
using Project.Core.Models.Security;
using Project.Core.Models.Utilities.Email;
using Utility.BLL;
using Utility.Models;
using System.Linq;
using System.Web;

namespace Project.Core.BLL.Utilities.Email.Manager
{
    public class EmailTemplateManager : BllCommon, IEmailTemplateManager
    {
        private readonly IEmailTemplateRepository _iEmailTemplateRepository;
        

        private readonly string _hostUser;

        public EmailTemplateManager()
        {
            var url=HttpContext.Current.Request.Url;
            _hostUser= string.Format("{0}://{1}:{2}",url.Scheme,url.Host,url.Port);
            _iEmailTemplateRepository = new EmailTemplateRepository(_dbContext);
         
        }

        public Message Create(EmailTemplate emailTemplate, AppSession appSession)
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

                    var permission = new UserRoleRepository(_dbContext).GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.EmailTemplateSetupForAll);
                    if (permission == null)
                    {
                        return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                    }

                    int affectedRow;

                    if (emailTemplate.TemplateID == string.Empty) { emailTemplate.TemplateID = Convert.ToString(_iEmailTemplateRepository.GetNewTemplateId(emailTemplate.CompanyID)); }

                    var info = _iEmailTemplateRepository.Get(emailTemplate.CompanyID, emailTemplate.TemplateID);

                    if (info != null)
                    {
                        if (info.IsSystemRequired)
                        {
                            return SetMessages.SetInformationMessage("You can't update this template because this template is system required.");
                        }

                        if (permission.CanModify)
                        {
                            affectedRow = _iEmailTemplateRepository.Update(emailTemplate, appSession);
                            new UserLogRepository(_dbContext).Create((int)ScreenList.EmailTemplateSetupForAll, "Create", "Update", string.Empty, appSession);
                            message = affectedRow > 0 ? SetMessages.SetSuccessMessage("Email Template Information Updated Successfully.") : SetMessages.SetInformationMessage("Email Template Information Update Failed.");
                        }
                        else
                        {
                            return SetMessages.SetInformationMessage("You don't have modify permission on this screen.");
                        }
                    }
                    else
                    {
                        if (permission.CanAdd)
                        {
                            affectedRow = _iEmailTemplateRepository.Create(emailTemplate, appSession);
                            new UserLogRepository(_dbContext).Create((int)ScreenList.EmailTemplateSetupForAll, "Create", "Create", string.Empty, appSession);
                            message = affectedRow > 0 ? SetMessages.SetSuccessMessage("Email Template Create Successfully.") : SetMessages.SetInformationMessage("Email Template Creation Failed.");
                        }
                        else
                        {
                            return SetMessages.SetInformationMessage("You don't have add permission on this screen.");
                        }
                    }


                    ts.Complete();
                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage();
                }
                finally { _dbContext.Close(); }

                return message;
            }
        }

        public Message Delete(string companyId, int templateId, AppSession appSession)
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

                    var permission = new UserRoleRepository(_dbContext).GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.EmailTemplateSetupForAll);

                    if (permission == null)
                    {
                        return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                    }
                    if (!permission.CanDelete)
                    {
                        return SetMessages.SetInformationMessage("You don't have delete permission on this screen.");
                    }

                    var info = _iEmailTemplateRepository.Get(companyId, Convert.ToString(templateId));

                    if (info != null)
                    {
                        if (info.IsSystemRequired)
                        {
                            return SetMessages.SetInformationMessage("You can't delete this template because this template is system required.");
                        }
                    }

                    var affectedRow = _iEmailTemplateRepository.Delete(companyId, templateId);

                    if (affectedRow > 0)
                    {
                        new UserLogRepository(_dbContext).Create((int)ScreenList.EmailTemplateSetupForAll, "Delete", "Delete", "Delete Email Template, Template Id:" + templateId, appSession);
                    }

                    message = affectedRow > 0
                                       ? SetMessages.SetSuccessMessage("Email Template deleted successfully")
                                       : SetMessages.SetErrorMessage("Email Template is not deleted ");


                    ts.Complete();
                }
                catch (Exception exception)
                {
                    message = SetMessages.SetErrorMessage(exception.Message.Substring(0, 50)
                        == "The DELETE statement conflicted with the REFERENCE"
                        ? "You can't delete this Email Template because it's already used."
                        : "Delete operation failed.");
                }
                finally
                {
                    _dbContext.Close();
                }
                return message;

            }
        }

        public IEnumerable<EmailTemplate> GetAll(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iEmailTemplateRepository.GetAll(companyId);
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<EmailTemplate> GetAll(string companyId, int templateType)
        {
            try
            {
                _dbContext.Open();
                return _iEmailTemplateRepository.GetAll(companyId, templateType);
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public EmailTemplate Get(string companyId, string templateId)
        {
            try
            {
                _dbContext.Open();
                return _iEmailTemplateRepository.Get(companyId, templateId);
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public string ProcessTemplateBody(string body, string companyId, string employeeId, object obj = null)
        {
            try
            {
                _dbContext.Open();
                if (!string.IsNullOrEmpty(body))
                {
                    if (!string.IsNullOrEmpty(companyId) && !string.IsNullOrEmpty(employeeId))
                    {
                        if (obj != null)
                        {
                            var type = obj.GetType();
                            var properties = type.GetProperties();
                            var pairs = from p in properties
                                        select new
                                        {
                                            Name = "{" + p.Name + "}",
                                            Value = p.GetValue(obj, null)
                                        };

                            foreach (var v in pairs)
                            {
                                if (body.Contains(v.Name))
                                {
                                    body = body.Replace(v.Name, v.Value.ToString());
                                }
                            }

                            body = body.Replace("{HostedUrl}", _hostUser);
                        }

                        //var employeeInformation = new EmployeeDetailsInformationRepository(_dbContext).Get(companyId, employeeId);
                        //if (employeeInformation != null)
                        //{
                        //    body = body.Replace("{EmployeeID}", employeeInformation.EmployeeID);
                        //    body = body.Replace("{EmployeeName}", employeeInformation.EmployeeFullName);
                        ////    body = body.Replace("{EmployeeNameWithID}", employeeInformation.EmployeeFullName + '(' + employeeInformation.EmployeeID + ')');
                        ////    body = body.Replace("{EmployeeReligion}", employeeInformation.EmployeeReligion);
                        ////    body = body.Replace("{EmployeeSex}", employeeInformation.EmployeeSex);
                        ////    body = body.Replace("{EmployeeDOB}", employeeInformation.EmployeeDOB);
                        ////    body = body.Replace("{EmployeeDOJ}", employeeInformation.EmployeeJoinDate);
                        ////    body = body.Replace("{JobStatusID}", employeeInformation.JobStatusID);
                        ////    body = body.Replace("{JobStatusDescription}", employeeInformation.JobStatusDescription);
                        ////    body = body.Replace("{JobbaseID}", employeeInformation.JobbaseID);
                        ////    body = body.Replace("{JobbaseName}", employeeInformation.JobbaseName);
                        ////    body = body.Replace("{JobLevelID}", employeeInformation.JobLevelID);
                        ////    body = body.Replace("{JobLevelName}", employeeInformation.JobLevelName);
                        ////    body = body.Replace("{DesignationID}", employeeInformation.DesignationID);
                        ////    body = body.Replace("{DesignationName}", employeeInformation.DesignationName);
                        ////    body = body.Replace("{DivisionID}", employeeInformation.DivisionID);
                        ////    body = body.Replace("{DivisionName}", employeeInformation.DivisionName);
                        ////    body = body.Replace("{AreaID}", employeeInformation.AreaID);
                        ////    body = body.Replace("{AreaName}", employeeInformation.AreaName);
                        ////    body = body.Replace("{UnitID}", employeeInformation.UnitID);
                        ////    body = body.Replace("{UnitName}", employeeInformation.UnitName);
                        ////    body = body.Replace("{ProjectID}", employeeInformation.DepartmentID);
                        ////    body = body.Replace("{ProjectName}", employeeInformation.DepartmentName);
                        ////    body = body.Replace("{FunctionalDesignationID}", employeeInformation.FunctionalDesignationID);
                        ////    body = body.Replace("{FunctionalDesignationName}", employeeInformation.FunctionalDesignationName);
                        ////    body = body.Replace("{ServiceLength}", employeeInformation.ServiceLength);
                        ////    body = body.Replace("{PresentAddress}", employeeInformation.PresentAddress);
                        ////    body = body.Replace("{PermanenetAddress}", employeeInformation.PermanenetAddress);
                        ////    body = body.Replace("{MobileNo}", employeeInformation.MobileNo);
                        ////    body = body.Replace("{PersonalEmail}", employeeInformation.PersonalEmail);
                        ////    body = body.Replace("{WorkEmail}", employeeInformation.WorkEmail);
                        ////    body = body.Replace("{HostedUrl}", _hostUser);



                        //    return body;
                        //}
                        //else
                        //{
                        //    return body;

                        //}
                        return body;
                    }
                    else
                    {
                        return body;

                    }
                }
                else
                {
                    return body;

                }
            }
            catch (Exception ex)
            {
                return body;
            }
            finally
            {
                _dbContext.Close();
            }
        }

    }
}
