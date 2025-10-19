using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Data.Security.Interfaces
{
    public  interface IApplicationClientWiseProcessRepository
    {
        IEnumerable<ApplicationClientWiseProcess> GetAllByAppClientId(string appClientId);
    }
}
