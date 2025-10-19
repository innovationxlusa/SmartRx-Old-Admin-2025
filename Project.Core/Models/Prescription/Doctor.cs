using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class Doctor
    {
        public string CompanyID { get; set; }
        public string ChemberID { get; set; }
        public string DoctorID { get; set; }
        public string DoctorsName { get; set; }
        public string Specialization { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string BMDCRegNo { get; set; }
        public string ContactNo { get; set; }
        public string Remarks { get; set; }
        public string ReferencePrescriptionID { get; set; }
        public bool IsActive { get; set; }
        public string DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string ScetionID { get; set; }
        public string ScetionName { get; set; }

        public static Doctor ConvertToModel(DataRow row)
        {
            var model = new Doctor();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.ChemberID = Convert.ToString(row["ChemberID"]);
            model.DoctorID = Convert.ToString(row["DoctorID"]);
            model.DoctorsName = Convert.ToString(row["DoctorsName"]);
            model.Specialization = Convert.ToString(row["Specialization"]);
            model.Designation = Convert.ToString(row["Designation"]);
            model.Department = Convert.ToString(row["Department"]);
            model.BMDCRegNo = Convert.ToString(row["BMDCRegNo"]);
            model.ContactNo = Convert.ToString(row["ContactNo"]);
            model.IsActive = string.IsNullOrEmpty(Convert.ToString(row["IsActive"])) ? false : Convert.ToBoolean(row["IsActive"]);
            model.Remarks = Convert.ToString(row["Remarks"]);
            return model;
        }

        public static Doctor ConvertToDepartment(DataRow row)
        {
            var model = new Doctor();
            model.DepartmentID = Convert.ToString(row["DepartmentID"]);
            model.DepartmentName = Convert.ToString(row["DepartmentName"]);
            return model;
        }

        public static Doctor ConvertToSection(DataRow row)
        {
            var model = new Doctor();
            model.ScetionID = Convert.ToString(row["ScetionID"]);
            model.ScetionName = Convert.ToString(row["ScetionName"]);
            return model;
        }
    }
}
