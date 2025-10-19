using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utility.Models
{
    public class NullOrEmpty<T> where T : class
    {
        public static bool IsNullOrEmpty(IEnumerable<T> entries)
        {
            if (entries == null)
            {
                return true;
            }
            else
            {
                if (!entries.Any())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
