
var UserProfile = function () {
    var frmName = "frmUserProfile";
    var UserPermission = '';

    var eventInitializer = function () {

        $("#imageBrowes").change(function () {
            var File = this.files;

            if (File && File[0]) {
                ReadImage(File[0]);
            }
        });

        $('#BtnChangePicture').click(SubmitEmployeePicture);
        $('#BtnChangeDesk').click(changeDesk);
        $('#BtnChangeMobileNo').click(changeMobileNo);
        $('#BtnChangePresentAddress').click(changePresentAddress);
        $('#BtnChangePermanentAddress').click(changePermanentAddress);

        $('#BtnUpdateDesk').click(updateDesk);
        $('#BtnUpdateMobileNo').click(updateMobileNo);
        $('#BtnUpdatePresentAddress').click(updatePresentAddress);
        $('#BtnUpdatePermanentAddress').click(updatePermanentAddress);

        $('#BtnAddNewEmergencyContact').click(function () {
            $('#divUpdateEmergencyContact').show();
        });
        $('#DistrictIdThana').change(function () {
            var val = $(this).val();
            if (val != '') {
                loadData();
            }
        });

        $('#EmployeeSearch').click(function () {
            SearchEmployee($("#CompanyID").val(), "EmployeeID", "UserProfile.ValidateEmployee");
        });

        $('#EmployeeID').change(function () {
            validateEmployee();
        });

        $('#ChangePicture').click(changePicture);

        //Nominee
        $('#BtnSave_NS').click(saveForNominee);
        $('#BtnReset_NS').click(resetForNominee);
        $('#BtnGetNewNomineeId').click(getNewIdForNominee);
        $('#DateOfBirth_NS').change(getAgeStatus);
        $('#NomineeTypeID_NS').change(loadDataForNominee);
        $('#BtnSubmit_NS').click(submitNomineeInformation);
        $('#BtnAddNewNominee').click(function () {
            $('#divUpdateNominee').show();
        });

        //Emergency Contact
        $('#BtnSubmit_EECI').click(submitEmergencyContactInformation);
        $('#BtnReset_EECI').click(resetForEmergencyContact);
        $('#BtnSave_EECI').click(saveForEmergencyContact);
    };

    var changeDesk = function () {
        document.getElementById('DeskID').disabled = false;
        $('#divChangeDesk').hide();
        $('#divUpdateDesk').show();
    };

    var changeMobileNo = function () {
        document.getElementById('MobileNo').readOnly = false;
        $('#divChangeMobileNo').hide();
        $('#divUpdateMobileNo').show();
    };

    var changePresentAddress = function () {
        document.getElementById('PresentAddress').readOnly = false;
        $('#divChangePresentAddress').hide();
        $('#divUpdatePresentAddress').show();
    }

    var changePermanentAddress = function () {
        document.getElementById('PermanentAddress').readOnly = false;
        $('#divChangePermanentAddress').hide();
        $('#divUpdatePermanentAddress').show();
    }

    var updateDesk = function () {
        var CompanyID = $('#CompanyID').val();
        var EmployeeID = $('#EmployeeID').val();
        var NewInformation = $('#DeskID').val();

        var data = {
            CompanyID: CompanyID,
            InformationCategoryID: '0002',
            EmployeeID: EmployeeID,
            NewInformation: NewInformation
        }

        AjaxRequest('/UserProfile/SubmitEmployeeSelfServiceInfo', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                CheckCurrentStatus();
            }
        });
    }

    var updateMobileNo = function () {
        var CompanyID = $('#CompanyID').val();
        var EmployeeID = $('#EmployeeID').val();
        var NewInformation = $('#MobileNo').val();

        var data = {
            CompanyID: CompanyID,
            InformationCategoryID: '0003',
            EmployeeID: EmployeeID,
            NewInformation: NewInformation
        }

        AjaxRequest('/UserProfile/SubmitEmployeeSelfServiceInfo', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                CheckCurrentStatus();
            }
        });
    }

    var updatePresentAddress = function () {
        var CompanyID = $('#CompanyID').val();
        var EmployeeID = $('#EmployeeID').val();
        var NewInformation = $('#PresentAddress').val();

        var data = {
            CompanyID: CompanyID,
            InformationCategoryID: '0004',
            EmployeeID: EmployeeID,
            NewInformation: NewInformation
        }

        AjaxRequest('/UserProfile/SubmitEmployeeSelfServiceInfo', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                CheckCurrentStatus();
            }
        });
    }

    var updatePermanentAddress = function () {
        var CompanyID = $('#CompanyID').val();
        var EmployeeID = $('#EmployeeID').val();
        var NewInformation = $('#PermanentAddress').val();

        var data = {
            CompanyID: CompanyID,
            InformationCategoryID: '0005',
            EmployeeID: EmployeeID,
            NewInformation: NewInformation
        }

        AjaxRequest('/UserProfile/SubmitEmployeeSelfServiceInfo', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                CheckCurrentStatus();
            }
        });
    }

    var validateEmployee = function () {
        reset();
        var empid = $('#EmployeeID').val();
        var companyId = $('#CompanyID').val();
        if (companyId != "" && empid != "") {
            var employee = GetFormatedIdWithEmployee(companyId, empid);
            if (employee != null) {
                $('#EmployeeID').val(employee.EmployeeID);
                loadAllEmployeeData();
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
                ThanaName: {
                    group: '.validation',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
                        }
                    }
                },
                DistrictID: {
                    group: '.validation',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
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
        var thanaName = $('#ThanaName').val();
        if (!thanaName) {
            ShowNotification(2, 'Thana Name is required.');
            $('#ThanaName').focus();
            return;
        }
        var data = GetFormData('form-element');
        data.DistrictID = $('#DistrictIdThana').val();
        AjaxRequest('/ThanaSetup/Save', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                reset();
                loadData();
            }
        });
    };

    var onEdit = function (companyId, thanaId) {
        var data = {
            companyId: companyId,
            thanaId: thanaId
        };
        AjaxRequest('/ThanaSetup/Get', 'get', data, false, false, function (res) {
            reset();
            SetFormData(res, null);
            $('#DistrictIdThana').val(res.DistrictID);
        });
    };

    var onDelete = function (companyId, thanaId) {

        bootbox.confirm("Do you want to delete this record ?", function (result) {
            if (result) {
                var data = {
                    companyId: companyId,
                    thanaId: thanaId
                };
                AjaxRequest('/ThanaSetup/Delete', 'post', data, false, false, function (res) {
                    window.ShowNotification(res.MessageType, res.CurrentMessage);
                    if (res.MessageType == 1) {
                        loadData();
                    }
                });
            }
        });
    };


    var loadData = function () {
        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: $('#EmployeeID').val(),
        };
        AjaxRequest('/UserProfile/Get', 'get', data, false, false, function (res) {

            //$("#imgPreview").append('<img src="/EmployeeSetup/DisplayingImage?companyId=' + res.CompanyID + '&employeeId=' + res.EmployeeID + ' "class=img-responsive  thimbnail" id="ImgLoaded" height="160" width="140"/>');
            document.getElementById('EmployeeImage').src = 'data:image;base64,' + res.EmployeeImage;
            document.getElementById('EmployeeHeader').innerHTML = 'Profile: ' + res.EmployeeName + ', ID: ' + res.EmployeeID;
            document.getElementById('Designation').innerHTML = res.Designation;
            document.getElementById('PlaceOfPosting').innerHTML = res.PlaceOfPosting;
            document.getElementById('JobLevel').innerHTML = res.JobLevel;
            document.getElementById('JoiningDate').innerHTML = res.JoiningDate;
            document.getElementById('DateOfConfirmation').innerHTML = res.DateOfConfirmation;
            document.getElementById('EmploymentType').innerHTML = res.EmploymentType;
            document.getElementById('LatestEducation').innerHTML = res.LatestEducation;
            document.getElementById('LastPromotionDate').innerHTML = res.LastPromotionDate;
            document.getElementById('LastTransferDate').innerHTML = res.LastTransferDate;
            document.getElementById('Religion').innerHTML = res.Religion;
            document.getElementById('EmployeeSex').innerHTML = res.EmployeeSex;
            document.getElementById('EmployeeNID').innerHTML = res.EmployeeNID;
            document.getElementById('FathersName').innerHTML = res.FathersName;
            document.getElementById('MothersName').innerHTML = res.MothersName;
            document.getElementById('MaritalStatus').innerHTML = res.MaritalStatus;
            document.getElementById('SpouseName').innerHTML = res.SpouseName;
            document.getElementById('TIN').innerHTML = res.TIN;
            document.getElementById('PFAccountNo').innerHTML = res.PFAccountNo;
            document.getElementById('BloodGroup').innerHTML = res.BloodGroup;
            document.getElementById('ServiceInThisGrade').innerHTML = res.ServiceInThisGrade;
            document.getElementById('YearsInBank').innerHTML = res.YearsInBank;
            document.getElementById('LengthInCurrentPosting').innerHTML = res.LengthInCurrentPosting;
            document.getElementById('PersonalEmail').innerHTML = res.PersonalEmail;
            document.getElementById('DateOfBirth').innerHTML = res.DateOfBirth;
            document.getElementById('Age').innerHTML = res.Age;
            document.getElementById('RemainingPeriodOfService').innerHTML = res.RemainingPeriodOfService;
            document.getElementById('HomeDistrict').innerHTML = res.HomeDistrict;

            $('#PresentAddress').val(res.PresentAddress);
            $('#PermanentAddress').val(res.PermanenetAddress);
            $('#MobileNo').val(res.MobileNo);
            $('#DeskID').val(res.DeskID);
        });
    };

    var loadNomineeData = function () {
        var employeeId = $('#EmployeeID').val();

        if (!employeeId) {
            return;
        }

        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: employeeId,
            nomineeTypeId: '%'
        };
        AjaxRequest('/EmployeeNominee/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateConNominee").html(), { Model: res });
            $("#div-list-nominee").empty().html(templateWithData);
        });
    };

    var loadTrainingData = function () {
        var employeeId = $('#EmployeeID').val();

        if (!employeeId) {
            return;
        }

        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: employeeId
        };
        AjaxRequest('/EmployeeTraining/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateConTraining").html(), { ModelTraining: res });
            $("#div-list-training").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
        });
    };

    var loadPromotionData = function () {
        var employeeId = $('#EmployeeID').val();

        if (!employeeId) {
            return;
        }

        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: employeeId
        };
        AjaxRequest('/EmployeePromotion/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateConPromotion").html(), { Model: res });
            $("#div-list-promotion").empty().html(templateWithData);
        });
    };

    var loadTransferData = function () {
        var employeeId = $('#EmployeeID').val();

        if (!employeeId) {
            return;
        }

        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: employeeId
        };
        AjaxRequest('/EmployeeTransfer/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateConTransfer").html(), { Model: res });
            $("#div-list-transfer").empty().html(templateWithData);
        });
    };

    var loadEducationData = function () {
        var employeeId = $('#EmployeeID').val();

        if (!employeeId) {
            return;
        }

        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: employeeId
        };
        AjaxRequest('/EmployeeEducationInformationSetup/GetAllByEmployee', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateEmployeeEducation").html(), { EmployeeEducation: res });
            $("#div-list-education").empty().html(templateWithData);
        });
    };

    var loadProfessionalCertificateData = function () {
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();

        if (!employeeId) {
            return;
        }

        $.ajax({
            url: '/EmployeeProfessionalCertificate/GetAllByEmployee',
            type: 'get',
            async: false,
            data: {
                companyId: companyId,
                employeeId: employeeId,
            },
            success: function (res) {
                if (res == null) {
                    res = [];
                }

                var templateWithData = Mustache.to_html($("#templateEmployeeCertificate").html(), { EmployeeCertificate: res });
                $("#div-Certificate-Information").empty().html(templateWithData);
                var columnsToBeExported = [1, 2, 3, 4, 5, 6, 7, 8, 9];
                MakePaginationWithExport('EmployeeCertificateDataTable', columnsToBeExported, "EmployeeCertificate", "", "landscape", "EmployeeCertificateDetails");
            },
            error: function () {

            }
        });
    };

    var loadJDData = function () {
        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: $('#EmployeeID').val()
        };
        AjaxRequest('/EmployeeJobDescriptionEntry/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateConJD").html(), { ModelJD: res });
            $("#div-list-JD").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
            MakePaginationWithExport('ConTableJD', columnsToBeExported, "Employee Job Description ", "", "portrait", "EmployeeJobDescriptionEntry");
        });
    };
    var LoadEmergencyContactInformation = function () {
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();
        $.ajax({
            url: '/EmployeeEmergencyContactInformationSetup/GetAllByEmployee',
            type: 'get',
            async: false,
            data: {
                companyId: companyId,
                employeeID: employeeId
            },
            success: function (res) {
                if (res == null) {
                    res = [];
                }
                var templateWithData = Mustache.to_html($("#templateEmployeeEmergencyContact").html(), { EmployeeEmergencyContact: res });
                $("#div-EmergencyContact-Information").empty().html(templateWithData);
            },
            error: function () {

            }
        });
    }

    var CheckCurrentStatus = function () {
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();
        $.ajax({
            url: '/UserProfile/CheckCurrentStatus',
            type: 'get',
            async: false,
            data: {
                companyId: companyId,
                employeeID: employeeId
            },
            success: function (res) {
                if (res) {
                    if (res.IsPendingPicture) {
                        $('#ChangePicture').hide();
                        $('#ChangePictureRS').show();
                    } else {
                        $('#ChangePictureRS').hide();
                        $('#ChangePicture').show();
                    }
                    if (res.IsPendingDesk) {
                        document.getElementById('DeskID').disabled = true;
                        $('#divChangeDesk').hide();
                        $('#divUpdateDesk').hide();
                        $('#divSubmittedDesk').show();
                    } else {
                        document.getElementById('DeskID').disabled = true;
                        $('#divChangeDesk').show();
                        $('#divUpdateDesk').hide();
                        $('#divSubmittedDesk').hide();
                    }
                    if (res.IsPendingContactNo) {
                        document.getElementById('MobileNo').readonly = true;
                        $('#divChangeMobileNo').hide();
                        $('#divUpdateMobileNo').hide();
                        $('#divSubmittedMobileNo').show();
                    } else {
                        document.getElementById('MobileNo').readonly = true;
                        $('#divChangeMobileNo').show();
                        $('#divUpdateMobileNo').hide();
                        $('#divSubmittedMobileNo').hide();
                    }
                    if (res.IsPendingPresentAddress) {
                        document.getElementById('PresentAddress').readonly = true;
                        $('#divChangePresentAddress').hide();
                        $('#divUpdatePresentAddress').hide();
                        $('#divSubmittedPresentAddress').show();
                    } else {
                        document.getElementById('PresentAddress').readonly = true;
                        $('#divChangePresentAddress').show();
                        $('#divUpdatePresentAddress').hide();
                        $('#divSubmittedPresentAddress').hide();
                    }
                    if (res.IsPendingPermanentAddress) {
                        document.getElementById('PermanentAddress').readonly = true;
                        $('#divChangePermanentAddress').hide();
                        $('#divUpdatePermanentAddress').hide();
                        $('#divSubmittedPermanentAddress').show();
                    } else {
                        document.getElementById('PermanentAddress').readonly = true;
                        $('#divChangePermanentAddress').show();
                        $('#divUpdatePermanentAddress').hide();
                        $('#divSubmittedPermanentAddress').hide();
                    }
                    if (res.IsPendingNominee) {
                        $('#btnNomineeLabel').hide();
                        $('#btnNomineeSubmittedLabel').show();
                    } else {
                        $('#btnNomineeLabel').show();
                        $('#btnNomineeSubmittedLabel').hide();
                    }
                    if (res.IsPendingEmergencyContact) {
                        $('#btnEmergencyContactLabel').hide();
                        $('#btnEmergencyContactSubmittedLabel').show();
                    } else {
                        $('#btnEmergencyContactLabel').show();
                        $('#btnEmergencyContactSubmittedLabel').hide();
                    }
                }
            },
            error: function () {

            }
        });
    }

    var loadAllEmployeeData = function () {
        CheckCurrentStatus();
        loadData();
        loadNomineeData();
        loadTrainingData();
        loadPromotionData();
        loadTransferData();
        loadEducationData();
        LoadEmergencyContactInformation();
        loadProfessionalCertificateData();
        loadJDData();
    };

    var reset = function () {
        $("#div-list-nominee").empty();
        $("#div-list-training").empty();
        $("#div-list-promotion").empty();
        $("#div-list-transfer").empty();
        $("#div-list-education").empty();
        $("#div-EmergencyContact-Information").empty();
        $('#DeskID')[0].selectedIndex = 0;
    };

    var loadCombo = function () {
        var companyId = $('#CompanyID').val();
        GetDesk('DeskID', companyId, true);
    }

    var changePicture = function () {
        $('#PictureModal').modal('show');
    }

    var ReadImage = function (file) {

        var reader = new FileReader;
        var image = new Image;

        reader.readAsDataURL(file);
        reader.onload = function (_file) {

            image.src = _file.target.result;
            image.onload = function () {

                var height = this.height;
                var width = this.width;
                var type = file.type;
                var size = ~~(file.size / 1024);
                if (size > 512) {
                    ShowNotification(2, "Image size can not be greater than 512 KB.");
                    $('#ImgLoaded').remove();
                    $('#targetImg').attr('src', '');
                    $('#imageBrowes').val('');
                    return false;
                }
                $('#ImgLoaded').attr('src', '');

                $("#targetImg").attr('src', _file.target.result);
                $("#description").text("Size:" + size + ", " + height + "X " + width + ", " + type + "");
            }
        }
    }

    var SubmitEmployeePicture = function () {
        var url = '/UserProfile/SubmitEmployeePicture';
        var companyId = $('#CompanyID').val();

        var formData = new FormData();
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();
        var totalFiles = document.getElementById("imageBrowes").files.length;
        var browsedFile = document.getElementById("imageBrowes").files[0];
            
        if (totalFiles != 0) {
            if (browsedFile.type.match('image.*')) {
                formData.append("fileUpload", browsedFile);
            }
        }
        formData.append("companyId", companyId);
        formData.append("employeeId", employeeId);

        $.ajax({
            url: url,
            method: 'post',
            data: formData,
            contentType: false,
            processData: false,
            success: function (message) {
                var vmMsg = message;
                if (vmMsg.MessageType == 1) {
                    $('#ImgLoaded').remove();
                    $('#targetImg').attr('src', '');
                    $('#imageBrowes').val('');
                    $('#PictureModal').modal('hide');
                    $('#ChangePicture').hide();
                    $('#ChangePictureRS').show();
                }
                ShowNotification(vmMsg.MessageType, vmMsg.CurrentMessage);
            },
            error: function () {

            }
        });
    }

    //Employee Nominee Section Start

    var updateNominee = function () {
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();

        var data = {
            companyId: companyId,
            employeeId: employeeId
        };
        AjaxRequest('/UserProfile/InsertEmployeeNominee', 'post', data, false, false, function (res) {
            $('#NomineeModal').modal('show');
            resetForNominee();
            loadComboForNominee();
            loadDataForNominee();
        });
    }

    var saveForNominee = function () {
        var CompanyID = $('#CompanyID').val();
        var EmployeeID = $('#EmployeeID').val();
        var NomineeID = $('#NomineeID_NS').val();
        var NomineeTypeID = $('#NomineeTypeID_NS').val();
        var NomineeName = $('#NomineeName_NS').val();
        var NomineeShare = $('#NomineeShare_NS').val();
        var Address = $('#Address_NS').val();
        var PhoneNo = $('#PhoneNo_NS').val();
        var EmailID = $('#EmailID_NS').val();
        var Relationship = $('#Relationship_NS').val();
        var NID = $('#NID_NS').val();
        var NomineeProfession = $('#NomineeProfession_NS').val();
        var DateOfBirth = $('#DateOfBirth_NS').val();
        var GuardianName = $('#GuardianName_NS').val();
        var GuardiansNID = $('#GuardianNID_NS').val();
        var GuardiansAddress = $('#GuardiansAddress_NS').val();
        var GuardiansContactNo = $('#GuardiansContactNo_NS').val();

        var data = {
            CompanyID: CompanyID,
            EmployeeID: EmployeeID,
            NomineeID: NomineeID,
            NomineeTypeID: NomineeTypeID,
            NomineeName: NomineeName,
            NomineeShare: NomineeShare,
            Address: Address,
            PhoneNo: PhoneNo,
            EmailID: EmailID,
            Relationship: Relationship,
            NID: NID,
            NomineeProfession: NomineeProfession,
            DateOfBirth: DateOfBirth,
            GuardianName: GuardianName,
            GuardiansNID: GuardiansNID,
            GuardiansAddress: GuardiansAddress,
            GuardiansContactNo: GuardiansContactNo,
        };

        AjaxRequest('/UserProfile/SaveEmployeeNominee', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                reset();
                loadDataForNominee();
            }
        });
    };

    var onEditForNominee = function (companyId, nomineeId) {
        var data = {
            companyId: companyId,
            nomineeId: nomineeId
        };

        AjaxRequest('/UserProfile/GetEmployeeNominee', 'get', data, false, false, function (res) {

            resetForNominee();
            if (res) {
                $('#divUpdateNominee').show();
                $('#NomineeID_NS').val(res.NomineeID);
                $('#NomineeTypeID_NS').val(res.NomineeTypeID);
                $('#NomineeName_NS').val(res.NomineeName);
                $('#NomineeShare_NS').val(res.NomineeShare);
                $('#Address_NS').val(res.Address);
                $('#PhoneNo_NS').val(res.PhoneNo);
                $('#EmailID_NS').val(res.EmailID);
                $('#Relationship_NS').val(res.Relationship);
                $('#NID_NS').val(res.NID);
                $('#NomineeProfession_NS').val(res.NomineeProfession);
                $('#DateOfBirth_NS').val(res.DateOfBirth);
                $('#GuardianName_NS').val(res.GuardianName);
                $('#GuardianNID_NS').val(res.GuardiansNID);
                $('#GuardiansAddress_NS').val(res.GuardiansAddress);
                $('#GuardiansContactNo_NS').val(res.GuardiansContactNo);
                loadDataForNominee();
                getAgeStatus();
            }
        });
    };

    var onDeleteForNominee = function (companyId, nomineeId) {

        bootbox.confirm("Do you want to delete this record ?", function (result) {
            if (result) {
                var data = {
                    companyId: companyId,
                    nomineeId: nomineeId
                };
                AjaxRequest('/UserProfile/DeleteEmployeeNominee', 'post', data, false, false, function (res) {
                    window.ShowNotification(res.MessageType, res.CurrentMessage);
                    if (res.MessageType == 1) {
                        loadDataForNominee();
                        resetForNominee();
                    }
                });
            }
        });
    };

    var submitNomineeInformation = function () {
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();
        var nomineeTypeId = $('#NomineeTypeID_NS').val();
        bootbox.confirm("Do you want to submit this information ?", function (result) {
            if (result) {
                var data = {
                    companyId: companyId,
                    employeeId: employeeId,
                    nomineeTypeId: nomineeTypeId
                };
                AjaxRequest('/UserProfile/SubmitEmployeeNominee', 'post', data, false, false, function (res) {
                    window.ShowNotification(res.MessageType, res.CurrentMessage);
                    if (res.MessageType == 1) {
                        resetForNominee();
                        $('#NomineeModal').modal('hide');
                        CheckCurrentStatus();
                    }
                });
            }
        });
    };

    var resetForNominee = function () {
        $('#NomineeID_NS').val('');
        $('#NomineeID_NS').val('');
        $('#NomineeTypeID_NS')[0].selectedIndex = 0;
        $('#NomineeName_NS').val('');
        $('#NomineeShare_NS').val('');
        $('#Address_NS').val('');
        $('#PhoneNo_NS').val('');
        $('#EmailID_NS').val('');
        $('#Relationship_NS')[0].selectedIndex = 0
        $('#NID_NS').val('');
        $('#NomineeProfession_NS').val('');
        $('#DateOfBirth_NS').val('');
        $('#GuardianName_NS').val('');
        $('#GuardianNID_NS').val('');
        $('#GuardiansAddress_NS').val('');
        $('#GuardiansContactNo_NS').val('');
        //resetValidation();
        $('#NomineeID_NS').focus();
        $('#divUpdateNominee').hide();

    };

    var loadDataForNominee = function () {
        var employeeId = $('#EmployeeID').val();
        var nomineeTypeId = $('#NomineeTypeID_NS').val();

        if (!employeeId) {
            return;
        }

        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: employeeId,
            nomineeTypeId: nomineeTypeId
        };
        AjaxRequest('/UserProfile/GetAllEmployeeNominee', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateConNomineeModal").html(), { Model: res });
            $("#div-list-nominee-modal").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
            MakeTable('ConTableNomineeModal', columnsToBeExported, "Employee Nominee ", "", "portrait", "EmployeeNominee");
        });
    };

    var getAgeStatus = function () {
        $('#divGuardian').hide();
        var dob = $('#DateOfBirth_NS').val();

        if (!dob) {
            return;
        }

        var data = {
            dob: dob
        };
        AjaxRequest('/EmployeeNominee/GetAgeStatus', 'get', data, false, false, function (res) {
            if (res == 'Minor') {
                $('#divGuardian').show();
            } else {
                $('#divGuardian').hide();
            }
        });
    };

    var LoadRelationshipForFamilyDetails = function () {
        var companyId = $('#CompanyID').val();

        $.ajax({
            url: '/EmployeeFamilyDetailsSetup/GetRelationship',
            type: 'get',
            async: false,
            data: {
                companyId: companyId
            },
            success: function (res) {
                var data = res;

                $("#Relationship_NS").empty();
                $("#Relationship_NS").get(0).options.length = 0;
                $("#Relationship_NS").get(0).options[0] = new Option("---- Select -----", "");
                if (data != null) {
                    $.each(data, function (index, item) {
                        $("#Relationship_NS").get(0).options[$("#Relationship_NS").get(0).options.length] = new Option(item.Text, item.Value);
                    });
                }
            },
            error: function () {
            }
        });
    }


    var loadComboForNominee = function () {
        var companyId = $('#CompanyID').val();
        GetNomineeTypes('NomineeTypeID_NS', companyId, true);
        LoadRelationshipForFamilyDetails();
        //GetNomineeTypes('NomineeTypeID_NS', companyId, true);
    };
    var getNewIdForNominee = function () {

        var companyId = $('#CompanyID').val();
        var data = {
            companyId: companyId
        };
        AjaxRequest('/EmployeeNominee/GetNewID', 'get', data, false, false, function (res) {
            if (res) {
                $('#NomineeID_NS').val(res);
            }
        });
    };

    // Nominee Section End

    //Emergency Contact Section Start

    var updateEmergencyContact = function () {
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();

        var data = {
            companyId: companyId,
            employeeId: employeeId
        };
        AjaxRequest('/UserProfile/InsertEmployeeEmergencyContact', 'post', data, false, false, function (res) {
            $('#EmergencyContactModal').modal('show');
            resetForEmergencyContact();
            loadComboForEmergencyContact();
            loadDataForEmergencyContact();
        });
    }

    var saveForEmergencyContact = function () {
        var CompanyID = $('#CompanyID').val();
        var EmployeeID = $('#EmployeeID').val();
        var SLNo = $('#SLNo_EECI').val();
        var Name = $('#Name_EECI').val();
        var Address = $('#Address_EECI').val();
        var Relationship = $('#Relationship_EECI').val();
        var Gender = $('#Gender_EECI').val();
        var ContactNo = $('#ContactNo_EECI').val();
        var PhoneNo = $('#PhoneNo_EECI').val();
        var Email = $('#Email_EECI').val();

        if (Name == "") {
            ShowNotification(2, "Please enter name.");
            return false;
        };

        if (ContactNo == "") {
            ShowNotification(2, "Please enter a valid contact no.");
            return false;
        };

        var data = {
            CompanyID: CompanyID,
            EmployeeID: EmployeeID,
            SLNo: SLNo,
            Name: Name,
            Address: Address,
            Relationship: Relationship,
            Gender: Gender,
            ContactNo: ContactNo,
            PhoneNo: PhoneNo,
            Email: Email
        };

        AjaxRequest('/UserProfile/SaveEmployeeEmergencyContact', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                reset();
                loadDataForEmergencyContact();
            }
        });
    };

    var onEditForEmergencyContact = function (companyId, employeeId, slNo) {
        var data = {
            companyId: companyId,
            employeeId: employeeId,
            slNo: slNo
        };

        AjaxRequest('/UserProfile/GetEmployeeEmergencyContact', 'get', data, false, false, function (res) {

            resetForEmergencyContact();
            if (res) {
                $('#CompanyID').val(obj.CompanyID);
                $('#EmployeeID').val(obj.EmployeeID);
                $('#SLNo_EECI').val(obj.SLNo);
                $('#Name_EECI').val(obj.Name);
                $('#Address_EECI').val(obj.Address);
                $('#Relationship_EECI').val(obj.RelationshipID);
                $('#Gender_EECI').val(obj.Gender);
                $('#ContactNo_EECI').val(obj.ContactNo);
                $('#PhoneNo_EECI').val(obj.PhoneNo);
                $('#Email_EECI').val(obj.Email);
            }
        });
    };

    var onDeleteForEmergencyContact = function (companyId, employeeId, slNo) {

        bootbox.confirm("Do you want to delete this record ?", function (result) {
            if (result) {
                var data = {
                    companyId: companyId,
                    employeeId: employeeId,
                    slNo: slNo
                };
                AjaxRequest('/UserProfile/DeleteEmployeeEmergencyContact', 'post', data, false, false, function (res) {
                    window.ShowNotification(res.MessageType, res.CurrentMessage);
                    if (res.MessageType == 1) {
                        loadDataForEmergencyContact();
                        resetForEmergencyContact();
                    }
                });
            }
        });
    };

    var submitEmergencyContactInformation = function () {
        var companyId = $('#CompanyID').val();
        var employeeId = $('#EmployeeID').val();
        bootbox.confirm("Do you want to submit this information ?", function (result) {
            if (result) {
                var data = {
                    companyId: companyId,
                    employeeId: employeeId
                };
                AjaxRequest('/UserProfile/SubmitEmployeeEmergencyContact', 'post', data, false, false, function (res) {
                    window.ShowNotification(res.MessageType, res.CurrentMessage);
                    if (res.MessageType == 1) {
                        resetForEmergencyContact();
                        $('#EmergencyContactModal').modal('hide');
                        CheckCurrentStatus();
                    }
                });
            }
        });
    };

    var resetForEmergencyContact = function () {
        $('#SLNo_EECI').val('');
        $('#Name_EECI').val('');
        $('#Address_EECI').val('');
        $('#ContactNo_EECI').val('');
        $('#PhoneNo_EECI').val('');
        $('#Address_EECI').val('');
        $('#Email_EECI').val('');
        $('#divUpdateEmergencyContact').hide();
    };

    var loadDataForEmergencyContact = function () {
        var employeeId = $('#EmployeeID').val();

        if (!employeeId) {
            return;
        }

        var data = {
            companyId: $('#CompanyID').val(),
            employeeId: employeeId
        };
        AjaxRequest('/UserProfile/GetAllEmployeeEmergencyContact', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateEmployeeEmergencyContactModal").html(), { Model: res });
            $("#div-EmergencyContact-Information-modal").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
            MakeTable('EmployeeEmergencyContactDataTableModal', columnsToBeExported, "Employee Emergency Contact ", "", "portrait", "EmployeeEmergencyContact");
        });
    };

    var LoadRelationshipForEmergencyContact = function () {
        var companyId = $('#CompanyID').val();

        $.ajax({
            url: '/EmployeeFamilyDetailsSetup/GetRelationship',
            type: 'get',
            async: false,
            data: {
                companyId: companyId
            },
            success: function (res) {
                var data = res;

                $("#Relationship_EECI").empty();
                $("#Relationship_EECI").get(0).options.length = 0;
                $("#Relationship_EECI").get(0).options[0] = new Option("---- Select -----", "");
                if (data != null) {
                    $.each(data, function (index, item) {
                        $("#Relationship_EECI").get(0).options[$("#Relationship_EECI").get(0).options.length] = new Option(item.Text, item.Value);
                    });
                }
            },
            error: function () {
            }
        });
    }


    var loadComboForEmergencyContact = function () {
        var companyId = $('#CompanyID').val();
        GetGenders('Gender_EECI', companyId, true);
        LoadRelationshipForEmergencyContact();
    };

    return {
        init: function () {
            eventInitializer();
            loadCombo();
            loadAllEmployeeData();
        },
        ValidateEmployee: validateEmployee,
        UpdateNominee: updateNominee,
        UpdateEmergencyContact: updateEmergencyContact,
        OnEditForNominee: onEditForNominee,
        OnDeleteForNominee: onDeleteForNominee,
        OnEditForEmergencyContact: onEditForEmergencyContact,
        OnDeleteForEmergencyContact: onDeleteForEmergencyContact
    };
}();