using System.Collections.Generic;
using Project.Core.Models.Common;
using Project.Core.Models.Security;
using Utility.Models;


namespace Project.Core.BLL.Security.Interfaces
{
    public interface IUserManager
    {
        IEnumerable<User> GetByUserAccessLevel(string logedinUserAccessLevel);
        IEnumerable<User> GetAll(bool isActiveOnly);
        Message DoLogin(Login login, ref User user);
        User Get(string userId);
        IEnumerable<User> GetAllUsers(string companyId);
        User GetByUserName(string userName);
        IEnumerable<User> GetAll(int roleId, bool isActiveOnly);
        bool IsDuplicateUserName(string userName);
        Message CreateNewUser(User user, AppSession session, string appClientId = "0000");
        Message UpdateUser(User user, AppSession session, string appClientId = "0000");
        Message ChangePassword(string userName, string currentPassword, string newPassword, string confirmNewPassword, AppSession session);
        Message ForgotPassword(string userName, string newPassword, string confirmNewPassword);
        Message LockOrUnLockUser(string userId, AppSession session);
        Message ActiveOrInActiveUser(string userId, AppSession session);
        Message ResetPassword(string userId, AppSession session);
        Message LockUser(string userId, AppSession session);
        Message ResetPasswordWithRandom(string userName, string verificationCode, string password);
        UserLoginInformation InsertLoginInformation(UserLoginInformation info);
        UserLoginInformation UpdateLoginInformation(UserLoginInformation info);
        UserLoginInformation UpdateAllCurrentlyLoggedinInformation(UserLoginInformation info);
        int CurrentLogInHistory(UserLoginInformation info);
        WrongLoginInformation InsertWrongLoginInformation(WrongLoginInformation info);
        UserDetails GetUserDetails(string userId);

        int CheckLoginStatus(string userId);
        int UpdateUserDetails(UserDetails userDetails, AppSession appSession);
        int UpdateUserDetailsForChangePassword(UserDetails userDetails);
        int UpdateUserDetailsForLogout(UserDetails userDetails);
        int UpdateUserDetailsForLogin(UserDetails userDetails);
        User GetEmailID(string userName);
        IEnumerable<User> GetAll(string companyId);

        int GetCurrentlyLoggedInUserCount(string appClientId);
        IEnumerable<LoggedInUserInformation> GetAllLoggedInUser(string appclientId);
        void UpdateUserActivityTimeWhenIdle();
        Message SetVerificationCode(string userName, string verificationCode);
        IEnumerable<User> GetAllUsersByRole(string companyId, int roleId);
    }
}
