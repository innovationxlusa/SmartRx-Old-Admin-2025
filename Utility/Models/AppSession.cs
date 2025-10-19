namespace Utility.Models
{
    public class AppSession
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserFullName { get; set; }
        public string GroupID { get; set; }
        public string CompanyID { get; set; }
        public int RoleId { get; set; }
        public string AccessLevel { get; set; }
        public bool ChangePassword { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public byte[] EmployeeImage { get; set; }
        public string ClientName { get; set; }
        public string CompanyName { get; set; }
        public string IpAddress { get; set; }
        public string LoginId { get; set; }        
       

        public UserAccessLevelTypes UserAccessLevelType
        {
            get
            {
                if (AccessLevel.Substring(0, 4) != "0000" && AccessLevel.Substring(4, 4) == "0000" &&
                    AccessLevel.Substring(8, 4) == "0000")
                {
                    return UserAccessLevelTypes.Application;
                }

                if (AccessLevel.Substring(0, 4) != "0000" && AccessLevel.Substring(4, 4) != "0000" &&
                   AccessLevel.Substring(8, 4) == "0000")
                {
                    return UserAccessLevelTypes.Company;
                }
                if (AccessLevel.Substring(0, 4) != "0000" && AccessLevel.Substring(4, 4) != "0000" &&
                   AccessLevel.Substring(8, 4) != "0000")
                {
                    return UserAccessLevelTypes.Branch;
                }

                return AccessLevel == "000000000000" ? UserAccessLevelTypes.Application : UserAccessLevelTypes.None;
            }
        }

        public static UserAccessLevelTypes GetUserAccesLeveType(string accessLevel)
        {
            if (accessLevel.Substring(0, 4) != "0000" && accessLevel.Substring(4, 4) == "0000" &&
                              accessLevel.Substring(8, 4) == "0000")
            {
                return UserAccessLevelTypes.Application;
            }

            if (accessLevel.Substring(0, 4) != "0000" && accessLevel.Substring(4, 4) != "0000" &&
               accessLevel.Substring(8, 4) == "0000")
            {
                return UserAccessLevelTypes.Company;
            }
            if (accessLevel.Substring(0, 4) != "0000" && accessLevel.Substring(4, 4) != "0000" &&
               accessLevel.Substring(8, 4) != "0000")
            {
                return UserAccessLevelTypes.Branch;
            }

            return accessLevel == "000000000000" ? UserAccessLevelTypes.Application : UserAccessLevelTypes.None;
        }
    }


}
