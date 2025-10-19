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
    public class SmartRXManager: BllCommon, ISmartRXManager
    {
        private readonly ISmartRXRepository _repository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;
        private readonly IDoctorRepository _iDoctorRepository;
        private readonly IChemberRepository _iChemberRepository;

        public SmartRXManager()
        {
            _repository = new SmartRXRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
            _iDoctorRepository = new DoctorRepository(_dbContext);
            _iChemberRepository = new ChemberRepository(_dbContext);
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

                    var affectedRow = _repository.CreateMasterEntry(model, appSession);
                    if (affectedRow > 0)
                    {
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
                        var chember = _iChemberRepository.GetByName(model.CompanyID, string.IsNullOrEmpty(model.ChemberName) ? "" : model.ChemberName);

                        var chemberId = "";

                        if(chember == null && !string.IsNullOrEmpty(model.ChemberName))
                        {
                            Chember chem = new Chember();
                            chem.CompanyID = model.CompanyID;
                            chem.ChemberID = _iChemberRepository.GetNewID(model.CompanyID);
                            chem.ChemberName = model.ChemberName;
                            chem.ContactNo = model.ContactNo;
                            chem.Address1 = model.Address1;
                            chem.Address2 = model.Address2;
                            chem.PostalCode = model.PostalCode;
                            chem.District = model.District;
                            chem.VisitingHours = model.VisitingHours;
                            chem.Remarks = model.ChemberRemarks;
                            chemberId = chem.ChemberID;

                            _iChemberRepository.Create(chem, appSession);
                        }

                        var doctor = _iDoctorRepository.GetByName(model.CompanyID, string.IsNullOrEmpty(model.DoctorName) ? "" : model.DoctorName);

                        if(doctor == null && !string.IsNullOrEmpty(model.DoctorName))
                        {
                            Doctor doc = new Doctor();
                            doc.CompanyID = model.CompanyID;
                            doc.ChemberID = chemberId;
                            doc.DoctorID = _iDoctorRepository.GetNewID(model.CompanyID);
                            doc.DoctorsName = model.DoctorName;
                            doc.BMDCRegNo = model.BMDCRegistrationNo;
                            doc.Department = model.DoctorDepartment;
                            doc.Designation = model.DoctorDesignation;
                            doc.Specialization = model.DoctorSpecialization;

                            _iDoctorRepository.Create(doc, appSession);
                        }

                        message = SetMessages.SetSuccessMessage("Information Saved Successfully.");

                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Information Creation Failed.");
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

        public IEnumerable<SmartRX> GetAllChemberByText(string companyId, string text)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetAllChemberByText(companyId, text);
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

        public IEnumerable<SmartRX> GetAllDoctorsByText(string companyId, string chemberId, string text)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetAllDoctorsByText(companyId, chemberId, text);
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

        public Chember GetChemberDetails(string companyId, string chemberId)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetChemberDetails(companyId, chemberId);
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

        public Doctor GetDoctorDetails(string companyId, string doctorId)
        {
            try
            {
                _dbContext.Open();

                return _repository.GetDoctorDetails(companyId, doctorId);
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

        public int ReportPrescription(string companyId, string userId, string prescriptionId, string reportReason, string reportDetails, AppSession session)
        {
            try
            {
                _dbContext.Open();

                return _repository.ReportPrescription(companyId, userId, prescriptionId, reportReason, reportDetails, session);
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

        public Message Update(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, AppSession appSession)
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

                    var affectedRow = _repository.UpdateMasterEntry(model, appSession);
                    if (affectedRow > 0)
                    {
                        _repository.DeleteMedicineEntry(model.CompanyID, model.UserID, model.PrescriptionID);
                        _repository.DeleteLabEntry(model.CompanyID, model.UserID, model.PrescriptionID);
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
                        _repository.UpdateUploadedPrescription(model.CompanyID, model.UserID, model.PrescriptionID, appSession);
                        message = SetMessages.SetSuccessMessage("Information Saved Successfully.");

                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Information Creation Failed.");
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
