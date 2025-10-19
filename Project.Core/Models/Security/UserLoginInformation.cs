using System;

namespace Project.Core.Models.Security
{
    public class UserLoginInformation
    {
        public Int64 SlNo { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public DateTime LoginTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public string IpAddress { get; set; }
        public string MachineName { get; set; }
    }
}
