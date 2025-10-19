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
    public class MedicineRepository: DataCommon, IMedicineRepository
    {
        public MedicineRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(Medicine model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[MedicineProductInfo] (CompanyID,ProductID,ProductName,CategoryID,GenericID,ManufacturerID,Unit,UnitQuantity,PackType,PackSize,DARNo,Remarks,SetDate,UserID)");
            query.Append("VALUES (@CompanyID,@ProductID,@ProductName,@CategoryID,@GenericID,@ManufacturerID,@Unit,@UnitQuantity,@PackType,@PackSize,@DARNo,@Remarks,GETDATE(),@UserID)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ProductID) ? (object)DBNull.Value : model.ProductID });
            _inputParameters.Add(new Parameter { Name = "@ProductName", Type = DbType.String, Value = model.ProductName });
            _inputParameters.Add(new Parameter { Name = "@CategoryID", Type = DbType.String, Value = string.IsNullOrEmpty(model.CategoryID) ? (object)DBNull.Value : model.CategoryID });
            _inputParameters.Add(new Parameter { Name = "@GenericID", Type = DbType.String, Value = string.IsNullOrEmpty(model.GenericID) ? (object)DBNull.Value : model.GenericID });
            _inputParameters.Add(new Parameter { Name = "@ManufacturerID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ManufacturerID) ? (object)DBNull.Value : model.ManufacturerID });
            _inputParameters.Add(new Parameter { Name = "@Unit", Type = DbType.String, Value = string.IsNullOrEmpty(model.Unit) ? (object)DBNull.Value : model.Unit });
            _inputParameters.Add(new Parameter { Name = "@UnitQuantity", Type = DbType.String, Value = string.IsNullOrEmpty(model.UnitQuantity) ? (object)DBNull.Value : model.UnitQuantity });
            _inputParameters.Add(new Parameter { Name = "@PackType", Type = DbType.String, Value = string.IsNullOrEmpty(model.PackType) ? (object)DBNull.Value : model.PackType });
            _inputParameters.Add(new Parameter { Name = "@PackSize", Type = DbType.String, Value = string.IsNullOrEmpty(model.PackSize) ? (object)DBNull.Value : model.PackSize });
            _inputParameters.Add(new Parameter { Name = "@DARNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.DARNo) ? (object)DBNull.Value : model.DARNo });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(Medicine model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("UPDATE [Prescription].[MedicineProductInfo] SET ProductName=@ProductName,CategoryID=@CategoryID,GenericID=@GenericID,ManufacturerID=@ManufacturerID,Unit=@Unit,UnitQuantity=@UnitQuantity,PackType=@PackType,PackSize=@PackSize,DARNo=@DARNo,Remarks=@Remarks,SetDate=GETDATE(),UserID=@UserID ");
            query.Append("Where CompanyID=@CompanyID AND ProductID=@ProductID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ProductID) ? (object)DBNull.Value : model.ProductID });
            _inputParameters.Add(new Parameter { Name = "@ProductName", Type = DbType.String, Value = model.ProductName });
            _inputParameters.Add(new Parameter { Name = "@CategoryID", Type = DbType.String, Value = string.IsNullOrEmpty(model.CategoryID) ? (object)DBNull.Value : model.CategoryID });
            _inputParameters.Add(new Parameter { Name = "@GenericID", Type = DbType.String, Value = string.IsNullOrEmpty(model.GenericID) ? (object)DBNull.Value : model.GenericID });
            _inputParameters.Add(new Parameter { Name = "@ManufacturerID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ManufacturerID) ? (object)DBNull.Value : model.ManufacturerID });
            _inputParameters.Add(new Parameter { Name = "@Unit", Type = DbType.String, Value = string.IsNullOrEmpty(model.Unit) ? (object)DBNull.Value : model.Unit });
            _inputParameters.Add(new Parameter { Name = "@UnitQuantity", Type = DbType.String, Value = string.IsNullOrEmpty(model.UnitQuantity) ? (object)DBNull.Value : model.UnitQuantity });
            _inputParameters.Add(new Parameter { Name = "@PackType", Type = DbType.String, Value = string.IsNullOrEmpty(model.PackType) ? (object)DBNull.Value : model.PackType });
            _inputParameters.Add(new Parameter { Name = "@PackSize", Type = DbType.String, Value = string.IsNullOrEmpty(model.PackSize) ? (object)DBNull.Value : model.PackSize });
            _inputParameters.Add(new Parameter { Name = "@DARNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.DARNo) ? (object)DBNull.Value : model.DARNo });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public Medicine Get(string companyId, string productId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = productId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[MedicineProductInfo] WHERE CompanyID=@CompanyID And ProductID=@ProductID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Medicine.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public IEnumerable<Medicine> GetAll(string companyId, string categoryId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@CategoryID", Type = DbType.String, Value = string.IsNullOrEmpty(categoryId) ? "%" : categoryId });
            var dt = _dbContext.GetDataTable("SELECT d.CompanyID,d.ProductID,d.ProductName,d.CategoryID,d.GenericID,d.ManufacturerID,m.ManufacturarName,d.DARNo,d.Remarks,d.Price FROM [Prescription].[MedicineProductInfo] d Left Join [Prescription].[ManufacturerInfo] m on m.CompanyID=d.CompanyID AND m.ManufacturerID=d.ManufacturerID  WHERE d.CompanyID=@CompanyID AND d.CategoryID=@CategoryID AND d.Price > 0 Order By d.ProductName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Medicine.ConvertToModel(row));
            return null;
        }

        public string GetNewID(string companyId)
        {
            _query = "SELECT MAX(ProductID) +1 ProductID FROM [Prescription].[MedicineProductInfo] Where CompanyID=@CompanyID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var value = _dbContext.GetSingleString(_query, _inputParameters);
            if (!string.IsNullOrEmpty(value))
                return string.Format("{0:D8}", Convert.ToInt32(value));
            return "00000001";
        }

        public DataTable GetAllForExport(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            return _dbContext.GetDataTable("SELECT d.ProductName BrandName,c.CategoryName Category,g.GenericName Generic,m.ManufacturarName,d.Strength,d.DARNo,d.Price,d.Remarks FROM [Prescription].[MedicineProductInfo] d Left Join [Prescription].[MedicineCategory] c on c.CompanyID=d.CompanyID AND c.CategoryID=d.CategoryID Left Join [Prescription].[MedicineGeneric] g on g.CompanyID=d.CompanyID AND g.GenericID=d.GenericID Left Join [Prescription].[ManufacturerInfo] m on m.CompanyID=d.CompanyID AND m.ManufacturerID=d.ManufacturerID  WHERE d.CompanyID=@CompanyID Order By d.ProductName ASC", _inputParameters);
        }

        public int Delete(string companyId, string productId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = productId });
            return _dbContext.ExecuteQuery("DELETE FROM [Prescription].[MedicineProductInfo] Where CompanyID=@CompanyID AND ProductID=@ProductID", _inputParameters);
        }

        public int DeleteAll(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            return _dbContext.ExecuteQuery("DELETE FROM [Prescription].[MedicineProductInfo] Where CompanyID=@CompanyID", _inputParameters);
        }

        public IEnumerable<MedicineCategory> GetAllCategory(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("Select * From Prescription.MedicineCategory WHERE CompanyID=@CompanyID Order By CategoryName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select MedicineCategory.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Generic> GetAllGeneric(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("Select * From Prescription.MedicineGeneric WHERE CompanyID=@CompanyID Order By GenericName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Generic.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Manufacturar> GetAllManufacturar(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("Select * From Prescription.ManufacturerInfo WHERE CompanyID=@CompanyID Order By ManufacturarName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Manufacturar.ConvertToModel(row));
            return null;
        }

        public int Upload(string manufacturer, string brand, string generic, string strength, string dosageDescription, string price, string dar, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_UploadMedicine] @Manufacturer,@Brand,@Generic,@Strength,@DosageDescription,@Price,@DAR,@UserID ");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@Manufacturer", Type = DbType.String, Value = string.IsNullOrEmpty(manufacturer) ? (object)DBNull.Value : manufacturer });
            _inputParameters.Add(new Parameter { Name = "@Brand", Type = DbType.String, Value = string.IsNullOrEmpty(brand) ? (object)DBNull.Value : brand });
            _inputParameters.Add(new Parameter { Name = "@Generic", Type = DbType.String, Value = string.IsNullOrEmpty(generic) ? (object)DBNull.Value : generic });
            _inputParameters.Add(new Parameter { Name = "@Strength", Type = DbType.String, Value = string.IsNullOrEmpty(strength) ? (object)DBNull.Value : strength });
            _inputParameters.Add(new Parameter { Name = "@DosageDescription", Type = DbType.String, Value = string.IsNullOrEmpty(dosageDescription) ? (object)DBNull.Value : dosageDescription });
            _inputParameters.Add(new Parameter { Name = "@Price", Type = DbType.String, Value = string.IsNullOrEmpty(price) ? (object)DBNull.Value : price });
            _inputParameters.Add(new Parameter { Name = "@DAR", Type = DbType.String, Value = string.IsNullOrEmpty(dar) ? (object)DBNull.Value : dar });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return Convert.ToInt32(_dbContext.GetSingleString(query.ToString(), _inputParameters));
        }
    }
}
