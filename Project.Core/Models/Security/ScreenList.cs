namespace Project.Core.Models.Security
{
    public enum ScreenList
    {
        #region 01 : Security Module


        Security = 0101000,
        SecurityPolicySetup = 0101001,
        UserRoleSetup = 0101002,
        RoleWiseScreenPermission = 0101003,
        UserSetup = 0101004,
        ActivateUser = 0101005,
        ChangePassword = 0101006,
        ApproverClassSetup = 0101007,
        ApproverClasswiseScreenPermission = 0101008,
        ApproverClasswiseUserMapping = 0101009,
        ApprovalRequestStatus = 0101010,
        IncomingApprovalRequest = 0101011,
        BackupDatabase = 0101012,
        BankListSetup = 0101013,
        EmailTemplateSetupForAll = 0101014,
        CategoryWiseSelfServiceScreen=0101015,
        QueryExecution = 0101016,
        PublishNotice = 0101017,
        //Reports (0101900~0101999)

        RoleWiseScreenPermissionReport = 0101901,
        UserListReport = 0101902,
        WrongLoginTryReport = 0101903,
        UserActivityDetailsReport = 0101904,


        #endregion

        #region  02 : Prescription Module
        
        SmartRX = 0201101,
        SmartRXApproval = 0201102,
        ChemberSetup = 0201103,
        DoctorSetup = 0201104,
        MedicineSetup = 0201105,
        DiagonosticTestSetup = 0201106,
        PrescriptionList = 0201107,
        Instruction = 0201108,
        PrescriptionManagement = 0201201,
        SmartRXRecommendation = 0201109,
        FAQSetup = 0201110,
        FileManagement = 0201111,
        #endregion

    }
}
