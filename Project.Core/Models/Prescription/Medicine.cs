using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class Medicine
    {
        public string CompanyID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string GenericID { get; set; }
        public string GenericName { get; set; }
        public string ManufacturerID { get; set; }
        public string ManufacturerName { get; set; }
        public string DARNo { get; set; }
        public string Remarks { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public string UnitQuantity { get; set; }
        public string PackType { get; set; }
        public string PackSize { get; set; }
        public string Strength { get; set; }
        public bool IsActive { get; set; }

        public static Medicine ConvertToModel(DataRow row)
        {
            var model = new Medicine();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.ProductID = Convert.ToString(row["ProductID"]);
            model.ProductName = Convert.ToString(row["ProductName"]);
            model.CategoryID = Convert.ToString(row["CategoryID"]);
            model.CategoryName = row.Table.Columns.Contains("CategoryName") ? Convert.ToString(row["CategoryName"]) : string.Empty;
            model.GenericID = Convert.ToString(row["GenericID"]);
            model.GenericName = row.Table.Columns.Contains("GenericName") ? Convert.ToString(row["GenericName"]) : string.Empty;
            model.ManufacturerID = Convert.ToString(row["ManufacturerID"]);
            model.ManufacturerName = row.Table.Columns.Contains("ManufacturarName") ? Convert.ToString(row["ManufacturarName"]) : string.Empty;
            model.DARNo = Convert.ToString(row["DARNo"]);
            model.Price = row.Table.Columns.Contains("Price") ? Convert.ToDecimal(row["Price"]) : 0;
            model.Remarks = Convert.ToString(row["Remarks"]);
            model.Unit = row.Table.Columns.Contains("Unit") ? Convert.ToString(row["Unit"]) : string.Empty;
            model.UnitQuantity = row.Table.Columns.Contains("UnitQuantity") ? Convert.ToString(row["UnitQuantity"]) : string.Empty;
            model.PackType = row.Table.Columns.Contains("PackType") ? Convert.ToString(row["PackType"]) : string.Empty;
            model.PackSize = row.Table.Columns.Contains("PackSize") ? Convert.ToString(row["PackSize"]) : string.Empty;
            model.Strength = row.Table.Columns.Contains("Strength") ? Convert.ToString(row["Strength"]) : string.Empty;
            model.IsActive = row.Table.Columns.Contains("IsActive") ? string.IsNullOrEmpty(Convert.ToString(row["IsActive"])) ? false : Convert.ToBoolean(row["IsActive"]) : false;
            return model;
        }

        public static Medicine ConvertToMedicine(DataRow row)
        {
            var model = new Medicine();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.ProductID = Convert.ToString(row["ProductID"]);
            model.ProductName = Convert.ToString(row["ProductName"]);
            return model;
        }
    }
}
