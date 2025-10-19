
namespace Project.Core.Models.Security
{
    public class ApplicationClientWiseScreen
    {
        public int AppScreenId { get; set; }
        public string AppClientId { get; set; }
        public string ScreenCode { get; set; }
        public System.DateTime SetDate { get; set; }
        public string UserName { get; set; }
        public virtual Screen Screen { get; set; }
    }
}
