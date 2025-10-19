
var UserSetup = function () {
    var frmName = "frmManageUser";

    var eventInitializer = function () {
        $('#BtnSave').click(save);
        $('#BtnReset').click(reset);

        $('#EmployeeSearch').click(function () {
            SearchEmployee($("#CompanyID").val(), "EmployeeID", "UserSetup.ValidateEmployee");
        });

        $('#EmployeeID').change(function () {
            validateEmployee();
        });
    };

    var validateEmployee = function () {
        var empid = $('#EmployeeID').val();
        var companyId = $('#CompanyID').val();
        if (companyId != "" && empid != "") {
            var employee = GetFormatedIdWithEmployee(companyId, empid);
            if (employee != null) {
                $('#EmployeeID').val(employee.EmployeeID);
                $('#EmployeeName').val(employee.EmployeeFullName);
                $('#UserFullName').val(employee.EmployeeFullName);
            }
        }

    };

    var validationInit = function () {

        $('#' + frmName).bootstrapValidator({
            message: 'This value is not valid',
            feedbackIcons: {
                //valid: 'glyphicon glyphicon-ok',
                invalid: 'glyphicon glyphicon-remove',
                validating: 'glyphicon glyphicon-refresh'
            },
            fields: {
                UserName: {
                    group: '.col-md-4',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
                        },
                        regexp: {
                            regexp: /^\S*$/,
                            message: "No white space allowed."
                        },
                        stringLength: {
                            min: 1,
                            max: 40,
                            message: 'The user name must be more than 1 and less than 40 characters long'
                        }
                    }
                },
                UserFullName: {
                    group: '.col-md-4',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
                        }
                    }
                },
                //EmployeeID: {
                //    group: '.col-md-4',
                //    validators: {
                //        notEmpty: {
                //            message: "This field can't be empty"
                //        }
                //    }
                //},
                //Email: {
                //    group: '.col-md-4',
                //    validators: {
                //        notEmpty: {
                //            message: "This field can't be empty"
                //        },
                //        emailAddress: {
                //            message: 'This is not email id format'
                //        }
                //    }
                //},
                Password: {
                    group: '.col-md-4',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
                        },
                        identical: {
                            field: 'ConfirmPassword',
                            message: 'Password and confirm password must be same'
                        }
                    }
                },
                ConfirmPassword: {
                    group: '.col-md-4',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
                        },
                        identical: {
                            field: 'Password',
                            message: 'Password and confirm password must be same'
                        }
                    }
                }
            }
        });

    };

    var resetValidation = function () {
        $('#' + frmName).data('bootstrapValidator').resetForm(true);
    };

    var save = function () {
        if (IsValidForm(frmName)) {
            var data = GetFormData('form-element');
            data.Password = $('#Password').val();
            data.ConfirmPassword = $('#ConfirmPassword').val();
            AjaxRequest('/User/SaveUser', 'post', data, false, false, function (res) {
                window.ShowNotification(res.MessageType, res.CurrentMessage);
                if (res.MessageType == 1) {
                    //reset();
                    loadData();
                }
            });
        }
    };

    var onEdit = function (userId, userName, userFullName, roleId, email, employeeId) {
        $('#UserId').val(userId);
        $('#RoleID').val(roleId);
        $('#UserName').val(userName);
        $('#UserFullName').val(userFullName);
        $('#Email').val(email);
        $('#EmployeeID').val(employeeId);
        $('#EmployeeName').val(userFullName);
        $('#Password').val('******');
        $('#ConfirmPassword').val('******');
        validateEmployee();
    };

    var resetPassword = function (userId) {
        var data = {
            userId: userId
        };
        bootbox.confirm("Do you want to reset this password ?", function (result) {
            if (result) {

                AjaxRequest('/User/ResetPassword', 'post', data, false, false, function (res) {
                    if (res) {
                        window.ShowNotification(res.MessageType, res.CurrentMessage);
                    }
                });
            }
        });
    };

    var activeOrInActiveUser = function (userId) {
        var data = {
            userId: userId
        };
        bootbox.confirm("Do you want to change status for this user ?", function (result) {
            if (result) {

                AjaxRequest('/User/ActiveOrInActiveUser', 'post', data, false, false, function (res) {
                    if (res) {
                        window.ShowNotification(res.MessageType, res.CurrentMessage);
                        loadData();
                    }
                });
            }
        });
    };

    var lockOrUnLockUser = function (userId) {
        var data = {
            userId: userId
        };
        bootbox.confirm("Do you want to change status for this user ?", function (result) {
            if (result) {

                AjaxRequest('/User/LockOrUnLockUser', 'post', data, false, false, function (res) {
                    if (res) {
                        window.ShowNotification(res.MessageType, res.CurrentMessage);
                        loadData();
                    }
                });
            }
        });
    };

    var reset = function () {
        //var employeeName = $('#EmployeeName').val();
        $('input[type=text]').val('');
        $('input[type=hidden]').val('');
        $('#RoleID')[0].selectedIndex = 0;
        $('#EmployeeID').focus();
        resetValidation();
        //$('#EmployeeName').val(employeeName);
    };

    var loadData = function () {
        var companyId = $('#CompanyID').val();
        var data = {
            companyId: companyId
        };
        AjaxRequest('/User/UserList', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateCon").html(), { Model: res });
            $("#div-users").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
            MakePaginationWithExport('ConTable', columnsToBeExported, "Employee Transfer List", "", "portrait", "TransferList");
        });
    };

    var loadRoles = function () {
        var companyId = $('#CompanyID').val();
        var options = '';

        $.ajax({
            url: '/UserRole/GetCompanyWiseRole',
            type: 'get',
            async: false,
            data: {
                companyId: companyId
            },
            success: function (res) {
                if (res.length > 0) {
                    for (var o in res) {
                        options += '<option value="' + res[o].RoleId + '">' + res[o].RoleName + '</option>';
                    }
                } else if (companyId == "00000000") {
                    options += '<option value="1">No Role</option>';
                } else {
                    window.ShowNotification('error', 'Please enter user role first for the selected company');
                }
                $('#RoleID').empty().append(options);
            },
            error: function () {
            }
        });
    }

    return {
        init: function () {
            eventInitializer();
            validationInit();
            reset();
            loadRoles();
            loadData();

        },
        OnEdit: onEdit,
        ResetPassword: resetPassword,
        ActiveOrInActiveUser: activeOrInActiveUser,
        LockOrUnLockUser: lockOrUnLockUser,
        ValidateEmployee: validateEmployee
    };
}();
