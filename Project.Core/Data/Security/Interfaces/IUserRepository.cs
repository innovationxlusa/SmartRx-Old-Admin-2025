using System;
using System.Collections.Generic;
using Project.Core.Models.Common;
using Project.Core.Models.Security;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IUserRepository
    {
        IEnumerable<User> GetByUserAccessLevel(string logedinUserAccessLevel);
        IEnumerable<User> GetAll(bool isActiveOnly);
        IEnumerable<LoggedInUserInformation> GetAllLoggedInUser(string appClientId);
        User Get(string userId);
        User GetByUserName(string userName);
        IEnumerable<User> GetAll(string companyId);
        IEnumerable<User> GetAll(int roleId, bool isActiveOnly);
        bool IsDuplicateUserName(string userName);
        User IsDuplicateEmployeeId(string companyId, string employeeId);
        void CreateNewUser(User user, AppSession session, string appClientId = "0000");
        void UpdateUser(User user, AppSession session);
        void ChangePassword(string userName, string password,bool isPasswordChanged = false);
        bool IsEmailExists(string appClientId, string emailAddress);
        bool IsEmailExists(string appClientId, string emailAddress, string userId);
        void LockOrUnLockUser(string userId, AppSession session);
        void ActiveOrInActiveUser(string userId, AppSession session);
        void ResetPassword(string userId, string password, AppSession session);

        int InsertLoginInformation(UserLoginInformation info);
        int UpdateLoginInformation(UserLoginInformation info);
        int UpdateCurrentlyLoggedinInformation(UserLoginInformation info);
        Int64 GetNewLoginSl();
        int InsertWrongLoginInformation(WrongLoginInformation info);
        int PerformAudit(string userId);
        int GetTotalUserCoutByAppClientId(string appClientId);
        int GetCurrentlyLoggedInUser(string appclientId);
        int CurrentLogInHistory(UserLoginInformation info);
        User GetEmailID(string userName);
        void UserActivityTime(AppSession session);
        void ResetPasswordWithUserName(string userName, string password, AppSession session);
        void SetVerificationCode(string userName, string verificationCode);
        bool IsValidVerificationCode(string userName, string verificationCode);
        void InsertPasswordChangeHistory(string userName, string verificationCode);
        IEnumerable<User> GetAllByRole(string companyId, int roleId);
    }
}
