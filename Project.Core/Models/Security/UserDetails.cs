using System;
using System.Data;

namespace Project.Core.Models.Security
{
    public class UserDetails
    {
        public string UserId { get; set; }

        public DateTime? LastLogInDate { get; set; }

        public DateTime? LastPasswordChangedDate { get; set; }

        public DateTime? LastLockOutDate { get; set; }

        public bool? IsLoggedIn { get; set; }

        public int? FailedPasswordAttemptCount { get; set; }

        public DateTime? FailedPasswordAttemptWindowStart { get; set; }

        public int? FailedPasswordAnswerAttemptCount { get; set; }

        public DateTime? FailedPasswordAswerAttemptWindowStart { get; set; }

        public string EmailAddress { get; set; }

        public string CurrentTheme { get; set; }
        



        public static UserDetails ConvertToModel(DataRow row)
        {
            var userDetails = new UserDetails();

            userDetails.UserId = Convert.ToString(row["UserId"]);

            if (!string.IsNullOrEmpty(Convert.ToString(row["LastLogInDate"])))
            {
                userDetails.LastLogInDate = (DateTime)row["LastLogInDate"];
            }
            if (!string.IsNullOrEmpty(Convert.ToString(row["LastPasswordChangedDate"])))
            {
                userDetails.LastPasswordChangedDate = (DateTime)row["LastPasswordChangedDate"];
            }
            if (!string.IsNullOrEmpty(Convert.ToString(row["EmailAddress"])))
            {
                userDetails.EmailAddress = row["EmailAddress"].ToString();
            }
            if (!string.IsNullOrEmpty(Convert.ToString(row["IsLoggedIn"])))
            {
                userDetails.IsLoggedIn = Convert.ToBoolean(row["IsLoggedIn"]);
            }
            return userDetails;

        }

    }
}
