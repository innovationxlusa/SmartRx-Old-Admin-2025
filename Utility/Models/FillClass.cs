using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utility.Models
{
    public class FillClass<T> where T : class,new()
    {
        public IEnumerable<T> GetFilledData(int count)
        {
            var lst = new List<T>();
            var s = string.Empty;

            var type = typeof(T);
            var properties = type.GetProperties();

            for (int i = 0; i < count; i++)
            {
                T x = new T();
                object value = null;
                foreach (var v in properties)
                {
                    var t = x.GetType();
                    var property = t.GetProperty(v.Name);
                    var propertyType = property.PropertyType;

                    if (propertyType == typeof(Nullable<Int32>) || propertyType == typeof(Int32))
                    {
                        value = RandomInt();
                    }
                    else if (propertyType == typeof(string))
                    {
                        value = RandomString();
                    }
                    else if (propertyType == typeof(Nullable<bool>) || propertyType == typeof(bool))
                    {
                        value = RandomBool();
                    }

                    property.SetValue(x, value, null);

                }
                lst.Add(x);
            }

            return lst;
        }

        private static Random random = new Random((int)DateTime.Now.Ticks);//thanks to McAden
        private string RandomString(int maxLength = 8)
        {
            StringBuilder builder = new StringBuilder();
            char ch;
            for (int i = 0; i < maxLength; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }

            return builder.ToString();
        }
        private int RandomInt(int minLength = 1, int maxLength = 100)
        {
            var rnd = new Random();
            return rnd.Next(minLength, maxLength);
        }
        private bool RandomBool()
        {
            var time = new DateTime().Second;

            return time % 2 == 0;
        }
    }
}
