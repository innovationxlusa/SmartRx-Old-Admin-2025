using System;

namespace Project.Core.Models.Security
{
    public class WrongLoginInformation
    {
        public string UserName { get; set; }
        public DateTime LoginTime { get; set; }
        public string IpAddress { get; set; }
        public string MachineName { get; set; }
        public int WrongLoginCounter { get; set; }
    }
}
