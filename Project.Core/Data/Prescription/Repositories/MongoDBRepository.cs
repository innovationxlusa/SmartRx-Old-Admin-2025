using MongoDB.Bson;
using MongoDB.Driver;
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
    public class MongoDBRepository: DataCommon, IMongoDBRepository
    {
        public MongoDBRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        public void MongoDBCommection(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, AppSession appSession)
        {
            var client = new MongoClient("mongodb+srv://sa:sa1234@cluster0.feztk.mongodb.net/PMS?retryWrites=true&w=majority");
            var database = client.GetDatabase("PMS");
            var collection = database.GetCollection<BsonDocument>("Prescription");
            var medicine = new BsonArray { };
            var labInvestigation = new BsonArray { };
            foreach (var item in details)
            {
                medicine.Add(new BsonArray {
                new BsonDocument { { "MedicineName", string.IsNullOrEmpty(item.MedicinName) ? "" : item.MedicinName } },
                new BsonDocument { { "Dose", string.IsNullOrEmpty(item.Dose) ? "" : item.Dose } },
                new BsonDocument { { "Frequency", string.IsNullOrEmpty(item.Frequency) ? "" : item.Frequency } },
                new BsonDocument { { "Duration", string.IsNullOrEmpty(item.Duration) ? "" : item.Duration } },
                new BsonDocument { { "Notes", string.IsNullOrEmpty(item.Notes) ? "" : item.Notes } }
                });
            }

            foreach (var item in lab)
            {
                labInvestigation.Add(new BsonArray {
                new BsonDocument { { "Investigation", string.IsNullOrEmpty(item.Investigation) ? "" : item.Investigation } },
                new BsonDocument { { "Instruction", string.IsNullOrEmpty(item.Instruction) ? "" : item.Instruction } }
                });
            }

            var document = new BsonDocument { { "UserID", model.UserID }, { "PrescriptionID", model.PrescriptionID },
                { "FilePath", string.IsNullOrEmpty(model.FilePath) ? "" : model.FilePath }, { "PrescriptionDate", model.PrescriptionDate },
                { "Chember",
                new BsonArray {
                new BsonDocument { { "Name", string.IsNullOrEmpty(model.ChemberName) ? "" : model.ChemberName } },
                new BsonDocument { { "ContactNo", string.IsNullOrEmpty(model.ContactNo) ? "" : model.ContactNo } },
                new BsonDocument { { "Address1", string.IsNullOrEmpty(model.Address1) ? "" : model.Address1 } },
                new BsonDocument { { "Address2", string.IsNullOrEmpty(model.Address2) ? "" : model.Address2 } },
                new BsonDocument { { "Area", string.IsNullOrEmpty(model.Area) ? "" : model.Area } },
                new BsonDocument { { "District", string.IsNullOrEmpty(model.District) ? "" : model.District } },
                new BsonDocument { { "PostalCode", string.IsNullOrEmpty(model.PostalCode) ? "" : model.PostalCode } },
                new BsonDocument { { "VisitingHours", string.IsNullOrEmpty(model.VisitingHours) ? "" : model.VisitingHours } },
                new BsonDocument { { "Remarks", string.IsNullOrEmpty(model.ChemberRemarks) ? "" : model.ChemberRemarks } }
                }
                },
                { "Doctor",
                new BsonArray {
                new BsonDocument { { "Name", string.IsNullOrEmpty(model.DoctorName) ? "" : model.DoctorName } },
                new BsonDocument { { "Specialization", string.IsNullOrEmpty(model.DoctorSpecialization) ? "" : model.DoctorSpecialization } },
                new BsonDocument { { "Department", string.IsNullOrEmpty(model.DoctorDepartment) ? "" : model.DoctorDepartment } },
                new BsonDocument { { "Designation", string.IsNullOrEmpty(model.DoctorDesignation) ? "" : model.DoctorDesignation } },
                new BsonDocument { { "BMDCRegistrationNo", string.IsNullOrEmpty(model.BMDCRegistrationNo) ? "" : model.BMDCRegistrationNo } },
                new BsonDocument { { "Remarks", string.IsNullOrEmpty(model.DoctorRemarks) ? "" : model.DoctorRemarks } },
                }
                },
                { "PatientInformation",
                new BsonArray {
                new BsonDocument { { "PatientName", string.IsNullOrEmpty(model.PatientName) ? "" : model.PatientName } },
                new BsonDocument { { "Age", string.IsNullOrEmpty(model.Age) ? "" : model.Age } },
                new BsonDocument { { "Gender", string.IsNullOrEmpty(model.Gender) ? "" : model.Gender } },
                new BsonDocument { { "BloodGroup", string.IsNullOrEmpty(model.BloodGroup) ? "" : model.BloodGroup } },
                new BsonDocument { { "Address", string.IsNullOrEmpty(model.PatientAddress) ? "" : model.PatientAddress } },
                new BsonDocument { { "ContactNo", string.IsNullOrEmpty(model.PatientContactNo) ? "" : model.PatientContactNo } },
                }
                },
                { "PatientHistory",
                new BsonArray {
                new BsonDocument { { "Weight", string.IsNullOrEmpty(model.PatientWeight) ? "" : model.PatientWeight } },
                new BsonDocument { { "BloodPressure", string.IsNullOrEmpty(model.PatientBloodPressure) ? "" : model.PatientBloodPressure } },
                new BsonDocument { { "ChiefComplaint", string.IsNullOrEmpty(model.ChiefComplaint) ? "" : model.ChiefComplaint } },
                new BsonDocument { { "PresentIllness", string.IsNullOrEmpty(model.PresentIllness) ? "" : model.PresentIllness } },
                new BsonDocument { { "PastIllness", string.IsNullOrEmpty(model.PastIllness) ? "" : model.PastIllness } },
                new BsonDocument { { "MedicineHistory", string.IsNullOrEmpty(model.MedicineHistory) ? "" : model.MedicineHistory } },
                new BsonDocument { { "PastInvestigationRecord", string.IsNullOrEmpty(model.PastInvestigationRecord) ? "" : model.PastInvestigationRecord } },
                new BsonDocument { { "Remarks", string.IsNullOrEmpty(model.PatientHistoryRemarks) ? "" : model.PatientHistoryRemarks } },
                }
                },
                { "Diagonosis",
                new BsonArray {
                new BsonDocument { { "GeneralExamination", string.IsNullOrEmpty(model.GeneralExamination) ? "" : model.GeneralExamination } },
                new BsonDocument { { "SystemicExamination", string.IsNullOrEmpty(model.SystemicExamination) ? "" : model.SystemicExamination } },
                new BsonDocument { { "Diagonosis", string.IsNullOrEmpty(model.Diagonosis) ? "" : model.Diagonosis } },
                new BsonDocument { { "Remarks", string.IsNullOrEmpty(model.DiagonosisRemarks) ? "" : model.DiagonosisRemarks } },
                }
                },
                { "Medicine", medicine
                
                },
                { "LabInvestigation", labInvestigation

                },
                { "Restrictions", string.IsNullOrEmpty(model.Restrictions) ? "" : model.Restrictions }, { "Advice", string.IsNullOrEmpty(model.Advice) ? "" : model.Advice },
                { "NextAppointment",
                new BsonArray {
                new BsonDocument { { "Date", string.IsNullOrEmpty(model.NextAppointmentDate) ? "" : model.NextAppointmentDate } },
                new BsonDocument { { "Time", string.IsNullOrEmpty(model.NextAppointmentTime) ? "" : model.NextAppointmentTime } },
                }
                },
                { "ReferredInformation",
                new BsonArray {
                new BsonDocument { { "Name", string.IsNullOrEmpty(model.ReferredConsultentName) ? "" : model.ReferredConsultentName } },
                new BsonDocument { { "Specialization", string.IsNullOrEmpty(model.ReferredConsultentSpecialization) ? "" : model.ReferredConsultentSpecialization } },
                new BsonDocument { { "ChemberAddress", string.IsNullOrEmpty(model.ReferredConsultentChember) ? "" : model.ReferredConsultentChember } },
                new BsonDocument { { "Notes", string.IsNullOrEmpty(model.ReferredConsultentNotes) ? "" : model.ReferredConsultentNotes } },
                }
                },
                { "Discount",
                new BsonArray {
                new BsonDocument { { "Medicine", string.IsNullOrEmpty(model.DiscountMedicine) ? "" : model.DiscountMedicine } },
                new BsonDocument { { "Lab", string.IsNullOrEmpty(model.DiscountLab) ? "" : model.DiscountLab } },
                }
                }, { "Remarks", string.IsNullOrEmpty(model.Remarks) ? "" : model.Remarks }
        };
            
            
            try
            {
                collection.InsertOneAsync(document);
            }
            catch (MongoServerException e) {
                Console.WriteLine(e.Message);
            }
        }
    }
}
