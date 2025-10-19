using System;
using System.ComponentModel;

namespace Utility.Models
{
    public static class EnumExtensions
    {
        public static string Description(this Enum enumValue)
        {
            var enumType = enumValue.GetType();
            var field = enumType.GetField(enumValue.ToString());
            if(field == null) return null;
            var attributes = field.GetCustomAttributes(typeof (DescriptionAttribute), false);
            return attributes.Length == 0 
                ? enumValue.ToString() 
                : ((DescriptionAttribute) attributes[0]).Description;
        }
    }
}
