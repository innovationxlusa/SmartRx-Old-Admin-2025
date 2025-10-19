using System;

namespace Project.Core.Data.Utility.Interfaces
{
   public interface IDateTimeRepository
    {
        DateTime GetServerDate();
       string GetServerDateAsString();
    }
}
