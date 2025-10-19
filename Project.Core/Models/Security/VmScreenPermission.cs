
namespace Project.Core.Models.Security
{
    public class VmScreenPermission
    {
        public int RoleId { get; set; }
        public string CompanyID { get; set; }
        public string ScreenId { get; set; }
        public bool Create { get; set; }
        public bool Read { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }


        public bool IsSaved { get; set; }
    }
}
