
var PrescriptionManagement = function () {
    var frmName = "frmPrescriptionManagement";

    var eventInitializer = function () {
        $('#BtnSave').click(save);
        $('#BtnReset').click(reset);
        $('#BtnGetNewId').click(getNewId);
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
                ChemberID: {
                    group: '.validation',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
                        }
                    }
                },
                ChemberName: {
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
        if (IsValidForm(frmName)) {
            var data = GetFormData('form-element');
            AjaxRequest('/Chember/Save', 'post', data, false, false, function (res) {
                window.ShowNotification(res.MessageType, res.CurrentMessage);
                if (res.MessageType == 1) {
                    reset();
                    loadData();
                }
            });

        }
    };

    var onEdit = function (companyId, directorId) {
        var data = {
            companyId: companyId,
            directorId: directorId
        };

        AjaxRequest('/Chember/Get', 'get', data, false, false, function (res) {

            reset();
            SetFormData(res, null);
        });
    };

    var onDelete = function (companyId, directorId) {

        bootbox.confirm("Do you want to delete this record ?", function (result) {
            if (result) {
                var data = {
                    companyId: companyId,
                    directorId: directorId
                };
                AjaxRequest('/Chember/Delete', 'post', data, false, false, function (res) {
                    window.ShowNotification(res.MessageType, res.CurrentMessage);
                    if (res.MessageType == 1) {
                        loadData();
                    }
                });
            }
        });
    };

    var reset = function () {
        $('input[type=text]').val('');
        $('input[type=hidden]').val('');
        $('#Remarks').val('');
        resetValidation();
    };

    var loadData = function () {
        var data = {
            companyId: $('#CompanyID').val(),
        };
        AjaxRequest('/Chember/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateCon").html(), { Model: res });
            $("#div-list").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
            MakePaginationWithExport('ConTable', columnsToBeExported, "Chember Setup Setup ", "", "portrait", "ChemberSetup");
        });
    };
    var getNewId = function () {

        var companyId = $('#CompanyID').val();
        var data = {
            companyId: companyId
        };
        AjaxRequest('/Chember/GetNewID', 'get', data, false, false, function (res) {
            if (res) {
                $('#ChemberID').val(res);
            }
        });
    };

    var loadCombo = function () {
        var companyId = $('#CompanyID').val();
        alert(companyId);
        GetUsersByRole('EntryUserID', companyId, 2, true);
        GetUsersByRole('ApproverID', companyId, 3, true);
        GetDoctors('DoctorID', companyId, true);
        GetChembers('ChemberID', companyId, true);
    };

    var loadSelect2 = function () {
        $('#ChemberID').select2({
            width: 'resolve'
        });
        $('#DoctorID').select2({
            width: 'resolve'
        });
        $('#EntryUserID').select2({
            width: 'resolve'
        });
        $('#ApproverID').select2({
            width: 'resolve'
        });
    };

    return {
        init: function () {
            //eventInitializer();
            //validationInit();
            //reset();
            //loadData();
            loadSelect2();
            loadCombo();
        },
        OnEdit: onEdit,
        OnDelete: onDelete
    };
}();