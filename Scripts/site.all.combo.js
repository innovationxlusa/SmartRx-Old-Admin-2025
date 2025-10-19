//Security Combo 

function EmailTemplateType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/EmailTemplateTypeInfo';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllTemplateType(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetTemplateType';
    var data = {
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTemplateKeyword(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetTemplateKeyword';
    var data = {
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetModules(controlId, appClientId, isDefaultRecordRequired) {
    var url = '/Common/GetModules';
    var data = {
        appClientId: appClientId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSubModuleByModuleId(controlId, moduleId, isDefaultRecordRequired) {
    var url = '/Common/GetSubModules';
    var data = {
        moduleId: moduleId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetScreenBySubmoduleId(controlId, moduleId, subModuleId, isDefaultRecordRequired) {
    var url = '/Common/GetScreenCodes';
    var data = {
        moduleId: moduleId,
        subModuleId: subModuleId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetOperations(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetOperations';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetUsers(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/UserList';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetUserRoles(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetUserRoles';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}


//Security Combo


//Employee Combo

function GetEmployeeReferenceType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllReferenceType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEmployeeSalutation(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetEmployeeSalutation';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetGenders(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetGenders';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetMaritalStatus(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetMaritalStatus';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDesk(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDesk';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
} 

function GetAssessmentPoint(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAssessmentPoint';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAssessmentWeight(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAssessmentWeight';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetProductCategory(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetProductCategory';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllIssues(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllIssues';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllIncomeType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllIncomeType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllWithdrawalType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllWithdrawalType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllExpenseType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllExpenseType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllInvestmentCategory(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllInvestmentCategory';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllInvestmentType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllInvestmentType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllInvestmentInstitute(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllInvestmentInstitute';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllRatings(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllRatings';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllDiscliplinaryActionType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllDiscliplinaryActionType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEmployeeCategories(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetEmployeeCategories';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}


function GetBloodGroups(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetBloodGroups';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDistrict(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDistrict';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetCountry(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetCountry';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetDivision(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDivision';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEducationInstitute(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetEducationInstitute';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllAwards(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllAwards';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllActions(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllActions';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEducationBoard(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetEducationBoard';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetJobLevels(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetJobLevels';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
} 

function GetJobGrades(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetJobGrades';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetReligions(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetReligions';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAreas(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAreas';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetCostCenter(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetCostCenter';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllDisciplinaryAction(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetAllDisciplinaryAction';
    var data = {
        companyId: companyId,
        employeeId: employeeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAreasForHead(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetAreasForHead';
    var data = {
        companyId: companyId,
        employeeId: employeeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetUnitsForHead(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetUnitsForHead';
    var data = {
        companyId: companyId,
        employeeId: employeeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetCompanyDivisionsForHead(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetCompanyDivisionsForHead';
    var data = {
        companyId: companyId,
        employeeId: employeeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDepartmentsForHead(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetDepartmentsForHead';
    var data = {
        companyId: companyId,
        employeeId: employeeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSectionsForHead(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetSectionsForHead';
    var data = {
        companyId: companyId,
        employeeId: employeeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetRegions(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetRegions';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDesignations(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDesignations';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetJobStatus(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetJobStatus';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetJobBases(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetJobBases';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetCompanyDivisions(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetCompanyDivisions';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAreaWiseCompanyDivisions(controlId, companyId, areaId, isDefaultRecordRequired) {
    var url = '/Common/GetAreaWiseCompanyDivisions';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSpecificCompanyDivisionsForReport(controlId, companyId, areaId, isDefaultRecordRequired) {
    var url = '/Common/GetSpecificCompanyDivisionsForReport';
    var data = {
        companyId: companyId,
        areaId: areaId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetUnits(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetUnits';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSpecificUnitsForReport(controlId, companyId, departmentId, isDefaultRecordRequired) {
    var url = '/Common/GetSpecificUnitsForReport';
    var data = {
        companyId: companyId,
        departmentId: departmentId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDepartments(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDepartments';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSections(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetSections';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSpecificDepartmentsForReport(controlId, companyId, divisionId, isDefaultRecordRequired) {
    var url = '/Common/GetSpecificDepartmentsForReport';
    var data = {
        companyId: companyId,
        divisionId: divisionId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetFunctionalDesignations(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetFunctionalDesignations';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetFileCategory(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetFileCategory';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetGradeType(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetGradeType';
    var data = {
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetOperationName(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetProcessWiseConditionType';
    var data = {
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetProcessWiseEmployeeFiltering(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetProcessWiseEmployeeFiltering';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetResignationStatus(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllResignationStatus';
    LoadCombo(controlId, url, '', isDefaultRecordRequired);
}

function GetTalentType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllTalentType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetLanguages(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllLanguage';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetLanguageProficiencies(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllLanguageProficiency';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEducationLevel(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetEducationLevel';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEducationExam(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetEducationExam';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEducationExamByLevel(controlId, companyId, levelId, isDefaultRecordRequired) {
    var url = '/Common/GetEducationExamByLevel';
    var data = {
        companyId: companyId,
        levelId: levelId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllResultType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllResultType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllResultByType(controlId, companyId, typeId, isDefaultRecordRequired) {
    var url = '/Common/GetAllResultByType';
    var data = {
        companyId: companyId,
        typeId: typeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEducationMajor(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetEducationMajor';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

//Employee Combo

function GetWorkingType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetWorkingType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetWorkingDayList(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetWorkingDayList';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

//Payroll Combo

function GetAllProjectCode(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetProjectCode';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetProjectCodeByDonor(controlId, companyId, donorId, isDefaultRecordRequired) {
    var url = '/Common/GetProjectCodeByDonor';
    var data = {
        companyId: companyId,
        donorId: donorId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllDisbursementPurpose(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllDisbursementPurpose';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetLoanType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetLoanType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDonors(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDonors';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function LoadSalaryBaseBreakUp(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetSalaryBaseBreakup';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSalaryBreakup(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetSalaryBreakup';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllTaxableBreakup(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllTaxableBreakup';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetPolicy(controlId, companyId, taxYear, isDefaultRecordRequired) {
    var url = '/Common/GetPolicy';
    var data = {
        companyId: companyId,
        taxYear: taxYear
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllGLAccounts(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllGLAccounts';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSalaryGroups(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetSalaryGroups';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetStringMonths(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetStringMonths';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetBonusTypes(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetBonusTypes';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetYearlyBonus(controlId, companyId, bonusYear, isDefaultRecordRequired) {
    var url = '/Common/GetAllYearlyBonus';
    var data = {
        companyId: companyId,
        bonusYear: bonusYear
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetPurposeList(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetPurposeList';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetHeldupTypes(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetHeldupTypes';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetBankList(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetBankList';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDeductionBy(controlId, companyId, operationType, isDefaultRecordRequired) {
    var url = '/Common/GetDeductionBy';
    LoadCombo(controlId, url, companyId, operationType, isDefaultRecordRequired);
}

function GetDeductionTypes(controlId, companyId, operationType, isDefaultRecordRequired) {
    var url = '/Common/GetDeductionTypes';
    var data = {
        companyId: companyId,
        operationType: operationType
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDeductionPurpose(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDeductionBreakup';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

//Payroll Combo

//Common Report

function GetAllExportType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllExportType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllReportGroupBy(controlId, companyId, operationType, isDefaultRecordRequired) {
    var url = '/Common/GetAllReportGroupBy';
    var data = {
        companyId: companyId,
        operationType: operationType
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetBaseLoanType(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetBaseLoanType';
    var data = {
    };
    LoadCombo(controlId, url,data, isDefaultRecordRequired);
}

//Loan Combo

function GetLoanType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetLoanType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetLoanTypeByBaseLoan(controlId, companyId,baseLoanType, isDefaultRecordRequired) {
    var url = '/Common/GetLoanTypeByBaseLoanType';
    var data = {
        companyId: companyId,
        baseLoanType: baseLoanType
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetInstallmentType(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetInstallmentType';
    var data = {
    };
    LoadCombo(controlId, url,data, isDefaultRecordRequired);
}

function GetInterestType(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetInterestType';
    var data = {
    };
    LoadCombo(controlId, url,data, isDefaultRecordRequired);
}

function GetLoanStatus(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetLoanStatus';
    var data = {
    };
    LoadCombo(controlId, url,data, isDefaultRecordRequired);
}

//Attendance Combo

function GetAttendancePolicy(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAttendancePolicy';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
} 

function GetAttendanceReconciliationReasons(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAttendanceReconciliationReasons';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAttandanceFlag(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAttandanceFlag';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllShift(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetShift';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}


//Leave Combo

function GetAllApplicationStatus(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetApplicationStatusType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetLeaveGroup(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetLeaveGroups';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllLeaveTypes(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllLeaveTypes';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetApplicationTypes(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetApplicationTypes';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetNomineeTypes(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetNomineeTypes';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetDirectors(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetDirectors';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEmployeeLeaveTypeList(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetEmployeeLeaveTypeList';
    var data = {
        companyId: companyId,
        employeeId: employeeId 
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetEmployeeLeaveTypeListForAdmin(controlId, companyId, employeeId, isDefaultRecordRequired) {
    var url = '/Common/GetEmployeeLeaveTypeListForAdmin';
    var data = {
        companyId: companyId,
        employeeId: employeeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllAllowedApplicationTypesToApprove(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllApplicationTypesByAppClientId';
    var data = {
        appClientId: companyId.substring(0, 4)
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllPFYears(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllPFYears';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

//Training Combo

function GetMaterialCategory(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetMaterialCategory';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetMaterialSubCategory(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetMaterialSubCategory';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetMaterialSubCategoryByCategory(controlId, companyId, categoryId, isDefaultRecordRequired) {
    var url = '/Common/GetMaterialSubCategoryByCategory';
    var data = {
        companyId: companyId,
        categoryId: categoryId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetTrainingConfiguration(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingConfiguration';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetTrainingType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
} 
function GetAllEmployeeTraining(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllEmployeeTraining';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetTrainingListForBranch(controlId, companyId, areaId, divisionId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingListForBranch';
    var data = {
        companyId: companyId,
        areaId: areaId,
        divisionId: divisionId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetFileType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetFileType';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetBatches(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetBatches';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAssignment(controlId, trainingId, batchId, isDefaultRecordRequired) {
    var url = '/Common/GetAssignment';
    var data = {
        trainingId: trainingId,
        batchId: batchId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetTrainingCostBase(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingCostBase';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTrainingExam(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingExam';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTrainingExamByBatch(controlId, companyId, batchId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingExamByBatch';
    var data = {
        companyId: companyId,
        batchId: batchId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTrainingMaterial(controlId, companyId, trainingId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingMaterial';
    var data = {
        companyId: companyId,
        trainingId: trainingId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTraining(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTraining';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTypeWiseTraining(controlId, companyId, trainingTypeId, isDefaultRecordRequired) {
    var url = '/Common/GetTypeWiseTraining';
    var data = {
        companyId: companyId,
        trainingTypeId: trainingTypeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetBatchWiseTraining(controlId, companyId, batchId, isDefaultRecordRequired) {
    var url = '/Common/GetBatchWiseTraining';
    var data = {
        companyId: companyId,
        batchId: batchId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTrainingWiseBatch(controlId, companyId, trainingId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingWiseBatch';
    var data = {
        companyId: companyId,
        trainingId: trainingId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTrainingWiseExam(controlId, companyId, trainingId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingWiseExam';
    var data = {
        companyId: companyId,
        trainingId: trainingId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTrainingCategory(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingCategory';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetTrainingVenue(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainingVenue';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}
function GetTrainers(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetTrainers';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}


//Functions

function GetAllUploadPurpose(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllUploadPurpose';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function Select2DropDownWithJsonData(controlId, parameter, url, isMultiselect) {
    var placeholder = "";
    if (isMultiselect) {
        placeholder = "Please Select";
    } else {
        placeholder = "Select Multiple Item";
    }
    var array = [];
    $.ajax({
        url: url,
        type: 'get',
        async: false,
        data:parameter,
        success: function (res) {
            for (var i = 0; i < res.length; i++) {
                array.push({ id: "" + res[i].Value, text: "" + res[i].Text });
            }
            $('#' + controlId).select2({
                width: 'resolve',
                multiple:isMultiselect,
                initSelection: function (element, callback) {
                    var selection = _.find(array, function (metric) {
                        return metric.id === element.val();
                    });
                    callback(selection);
                },
                query: function (options) {
                    var pageSize = 100;
                    var startIndex = (options.page - 1) * pageSize;
                    var filteredData = array;

                    if (options.term && options.term.length > 0) {
                        if (!options.context) {
                            var term = options.term.toLowerCase();
                            options.context = array.filter(function (metric) {
                                return (metric.text.toLowerCase().indexOf(term) !== -1);
                            });
                        }
                        filteredData = options.context;
                    }

                    options.callback({
                        context: filteredData,
                        results: filteredData.slice(startIndex, startIndex + pageSize),
                        more: (startIndex + pageSize) < filteredData.length
                    });
                },
                
                placeholder: placeholder
            });

        },
        error: function () {
        }
    });
}

function LoadCombo(controlId, url, parameter, isDefaultRecordRequired) {
    $.ajax({
        url: url,
        type: 'get',
        async: false,
        data: parameter,
        success: function (res) {
            var data = res;

            $("#" + controlId).empty();
            $("#" + controlId).get(0).options.length = 0;
            if (isDefaultRecordRequired) {
                $("#" + controlId).get(0).options[0] = new Option("---- Select -----", "");
            }
            if (data != null) {
                $.each(data, function (index, item) {
                    $("#" + controlId).get(0).options[$("#" + controlId).get(0).options.length] = new Option(item.Text, item.Value);
                });
            }
        },
        error: function () {
        }
    });
}

function GetProjectWiseBudgetLine(controlId, companyId, projectCodeId, isDefaultRecordRequired) {
    var url = '/Common/GetProjectWiseBudgetLine';
    var data = {
        companyId: companyId,
        projectCodeId: projectCodeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAttendanceStatus(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAttendanceStatus';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}