using ExcelDataReader;
using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.Data.Prescription.Interfaces;
using Project.Core.Data.Prescription.Repositories;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Prescription;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using Utility.BLL;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Manager
{
    public class MedicineManager: BllCommon, IMedicineManager
    {
        private readonly IMedicineRepository _repository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;

        public MedicineManager()
        {
            _repository = new MedicineRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
        }

        public Message Create(Medicine model, AppSession appSession)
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

                    if (string.IsNullOrEmpty(model.ProductID))
                    {
                        model.ProductID = _repository.GetNewID(model.CompanyID);
                    }

                    var affectedRow = 0;

                    object info = null;
                    info = _repository.Get(model.CompanyID, model.ProductID);

                    if (info != null)
                    {
                        affectedRow = _repository.Update(model, appSession);
                        if (affectedRow > 0)
                        {
                            message = SetMessages.SetSuccessMessage("Information Updated Successfully.");
                            _iUserLogRepository.Create((int)ScreenList.MedicineSetup, "Update", "Create", "Update Medicine Information, Medicine Id :" + model.ProductID, CurrentSession.GetCurrentSession());
                        }
                        else
                        {
                            message = SetMessages.SetErrorMessage("Process Failed.");
                        }
                    }
                    else
                    {
                        affectedRow = _repository.Create(model, appSession);
                        if (affectedRow > 0)
                        {
                            message = SetMessages.SetSuccessMessage("Information Saved Successfully.");
                            _iUserLogRepository.Create((int)ScreenList.MedicineSetup, "Create", "Create", "Create Medicine Information, Chember Id :" + model.ProductID, CurrentSession.GetCurrentSession());
                        }
                        else
                        {
                            message = SetMessages.SetErrorMessage("Process Failed.");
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

        public Message Delete(string companyId, string productId)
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

                    var affectedRow = _repository.Delete(companyId, productId);
                    if (affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage("Information deleted successfully.");
                        _iUserLogRepository.Create((int)ScreenList.MedicineSetup, "Delete", "Delete", "Delete Medicine Information, Doctor Id :" + productId, CurrentSession.GetCurrentSession());
                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Delete operation failed.");
                    }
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

        public IEnumerable<Medicine> GetAll(string companyId, string catrgoryId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAll(companyId, catrgoryId);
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

        public DataTable GetAllForExport(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAllForExport(companyId);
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

        public Medicine Get(string companyId, string productId)
        {
            try
            {
                _dbContext.Open();
                return _repository.Get(companyId, productId);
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

        public IEnumerable<MedicineCategory> GetAllCategory(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAllCategory(companyId);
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

        public IEnumerable<Generic> GetAllGeneric(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAllGeneric(companyId);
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

        public IEnumerable<Manufacturar> GetAllManufacturar(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAllManufacturar(companyId);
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

        public Message MedicineUpload(string companyId, HttpPostedFileBase browsedFile, AppSession appSession)
        {
            if (browsedFile == null) return SetMessages.SetInformationMessage("Please select file.");
            Message message;
            try
            {
                _dbContext.Open();

                var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.MedicineSetup);

                if (permission == null)
                {
                    return SetMessages.SetNoPermissionMessage();
                }

                if (permission.CanAdd)
                {
                    var path = string.Empty;
                    int affectedRow = 0;
                    if (browsedFile != null && browsedFile.ContentLength > 0)
                    {
                        if (!Directory.Exists(HttpContext.Current.Server.MapPath("~/UploadedFile")))
                        {
                            Directory.CreateDirectory(HttpContext.Current.Server.MapPath("~/UploadedFile"));
                        }
                        path = Path.Combine(HttpContext.Current.Server.MapPath("~/UploadedFile"), browsedFile.FileName);
                        if (File.Exists(path))
                        {
                            File.Delete(path);
                        }
                        browsedFile.SaveAs(path);

                        if (!string.IsNullOrEmpty(path))
                        {
                            //_repository.DeleteAll(companyId);

                            FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read);
                            IExcelDataReader excelReader;

                            if (Path.GetExtension(path).ToUpper() == ".XLS")
                            {
                                excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
                            }
                            else
                            {
                                excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            }

                            var conf = new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                                {
                                    UseHeaderRow = true
                                }
                            };

                            DataSet result = excelReader.AsDataSet(conf);
                            
                            excelReader.Close();

                            foreach (DataTable table in result.Tables)
                            {
                                foreach (DataRow dr in table.Rows)
                                {
                                    _repository.Upload(Convert.ToString(dr["Name of the Manufacturer"]), Convert.ToString(dr["Brand Name"]), Convert.ToString(dr["Generic Name"]), Convert.ToString(dr["Strength"]), Convert.ToString(dr["Dosage Description"]), Convert.ToString(dr["Price"]), Convert.ToString(dr["DAR"]), appSession);
                                    affectedRow = affectedRow + 1;
                                }
                            }
                        }

                    }

                    message = affectedRow > 0
                       ? SetMessages.SetSuccessMessage("Medicine Information Uploaded Successfully For " +
                                                       affectedRow + " Products.")
                       : SetMessages.SetInformationMessage("No Updated Data Found.");

                }
                else
                {
                    return SetMessages.SetNoAddPermissionMessage();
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
}
