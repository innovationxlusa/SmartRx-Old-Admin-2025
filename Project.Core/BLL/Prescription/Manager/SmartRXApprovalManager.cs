using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.Data.Prescription.Interfaces;
using Project.Core.Data.Prescription.Repositories;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Prescription;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utility.BLL;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Manager
{
    public class SmartRXApprovalManager: BllCommon, ISmartRXApprovalManager
    {
        private readonly ISmartRXApprovalRepository _repository;
        public readonly IMongoDBRepository _iMongoDBRepository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;

        public SmartRXApprovalManager()
        {
            _repository = new SmartRXApprovalRepository(_dbContext);
            _iMongoDBRepository = new MongoDBRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
        }

        public Message Create(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, IEnumerable<Vitals> vitals, AppSession appSession)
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

                    //var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.SmartRXApproval);

                    //if (permission == null)
                    //{
                    //    return SetMessages.SetNoPermissionMessage();
                    //}

                    var affectedRow = _repository.CreateMasterEntry(model, appSession);
                    if (affectedRow > 0)
                    {
                        _repository.DeleteMedicineEntry(model.CompanyID, model.UserID, model.PrescriptionID);
                        _repository.DeleteLabEntry(model.CompanyID, model.UserID, model.PrescriptionID);
                        _repository.DeleteVitals(model.CompanyID, model.UserID, model.PrescriptionID);
                        if (details != null)
                        {
                            foreach (var applicationListObj in details)
                            {
                                applicationListObj.CompanyID = model.CompanyID;
                                applicationListObj.UserID = model.UserID;
                                applicationListObj.PrescriptionID = model.PrescriptionID;
                                _repository.CreateMedicineEntry(applicationListObj, appSession);
                            }
                        }

                        if (lab != null)
                        {
                            foreach (var applicationListObj in lab)
                            {
                                applicationListObj.CompanyID = model.CompanyID;
                                applicationListObj.UserID = model.UserID;
                                applicationListObj.PrescriptionID = model.PrescriptionID;
                                _repository.CreateLabEntry(applicationListObj, appSession);
                            }
                        }

                        if (vitals != null)
                        {
                            foreach (var applicationListObj in vitals)
                            {
                                applicationListObj.CompanyID = model.CompanyID;
                                applicationListObj.UserID = model.UserID;
                                applicationListObj.PrescriptionID = model.PrescriptionID;
                                _repository.CreateVitalEntry(applicationListObj, appSession);
                            }
                        }
                        _repository.UpdateUploadedPrescription(model.CompanyID, model.UserID, model.PrescriptionID, appSession);
                        message = SetMessages.SetSuccessMessage("Information Saved Successfully.");

                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Information Creation Failed.");
                    }


                    ts.Complete();
                    if(affectedRow > 0)
                    {
                        _iMongoDBRepository.MongoDBCommection(model, details, lab, appSession);
                    }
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

        //public async void MongoDBOperation(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, AppSession appSession)
        //{
        //    _iMongoDBRepository.MongoDBCommection(model, details, lab, appSession);
        //}

        public IEnumerable<SmartRX> GetAllMedicineByText(string companyId, string text)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetAllMedicineByText(companyId, text);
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

        public IEnumerable<SmartRX> GetAllLabInvestigationByText(string companyId, string text)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetAllLabInvestigationByText(companyId, text);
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

        public IEnumerable<SmartRX> GetAllAdviceByText(string companyId, string text)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetAllAdviceByText(companyId, text);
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

        public IEnumerable<SmartRX> GetAllPendingRX(string companyId, AppSession session)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetAllPendingRX(companyId, session);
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

        public IEnumerable<SmartRX> GetAllProcessedRX(string companyId, AppSession session)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetAllProcessedRX(companyId, session);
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

        public SmartRX Get(string companyId, string userId, string prescriptionId)
        {
            try
            {
                _dbContext.Open();

                return _repository.Get(companyId, userId, prescriptionId);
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

        public IEnumerable<SmartRXMedicines> GetMedicines(string companyId, string userId, string prescriptionId)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetMedicines(companyId, userId, prescriptionId);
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

        public IEnumerable<SmartRXLab> GetLab(string companyId, string userId, string prescriptionId)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetLab(companyId, userId, prescriptionId);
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

        public IEnumerable<Vitals> GetVitals(string companyId, string userId, string prescriptionId)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetVitals(companyId, userId, prescriptionId);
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

        public Vitals GetVitalDetails(string companyId, string vital)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetVitalDetails(companyId, vital);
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
    }
}
