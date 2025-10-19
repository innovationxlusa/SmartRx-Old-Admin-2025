using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utility.Models
{
    /// <summary>
    /// Get mismatch propert name (comparing values)
    /// </summary>
    /// <typeparam name="TSource">Entity Source</typeparam>
    /// <typeparam name="TDistination">Entity Destination</typeparam>
    /// <typeparam name="MMedatadata">Metadata data attribute</typeparam>
    public class Match<TSource, TDistination, MMedatadata>
    {
        public static string Do(TSource source, TDistination destination)
        {
            var comparedProperties = new List<string>();
            var mismatchedProperties = new List<string>();
            var type = typeof(TSource);
            var members = type.GetMembers();
            var properties = type.GetProperties();
            var s = string.Empty;
            foreach (var v in properties)
            {
                var attribute = v.GetCustomAttributes(false);
                var columnMapping = attribute.FirstOrDefault(a => a.GetType() == typeof(MMedatadata));
                if (columnMapping != null)
                {
                    comparedProperties.Add(v.Name);
                }
            }

            foreach (var v in comparedProperties)
            {
                var sourceValue = source.GetType().GetProperty(v).GetValue(source, null);
                var destinationValue = destination.GetType().GetProperty(v).GetValue(destination, null);
                if (sourceValue != destinationValue)
                {
                    mismatchedProperties.Add(v);
                }
            }

            return string.Join(",", mismatchedProperties);
        }
    }
}
