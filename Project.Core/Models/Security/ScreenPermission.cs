namespace Project.Core.Models.Security
{
   public class ScreenPermission
    {
        public string ScreenCode { get; set; }
        
        public bool CanView { get; set; }

        public bool CanAdd { get; set; }

        public bool CanModify { get; set; }

        public bool CanDelete { get; set; }

        public override string ToString()
        {
            string access = CanView ? "1" : "0";
            access += CanAdd ? "1" : "0";
            access += CanModify ? "1" : "0";
            access += CanDelete ? "1" : "0";

            return access;
        }
    }
}
