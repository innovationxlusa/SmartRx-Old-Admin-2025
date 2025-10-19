
var Medicine = function () {
    var frmName = "frmMedicineSetup";

    var eventInitializer = function () {
        $('#BtnSave').click(save);
        $('#BtnReset').click(reset);
        $('#BtnGetNewId').click(getNewId);
        $('#BtnAddNew').click(showAddDiv);
        $('#BtnDownloadData').click(exportReport);
        $('#CategoryID_MS_Filter').change(loadData);
        $('#BtnUploadData').click(showUploadData);
        $('#BtnUpload').click(uploadData);
    };

    var showUploadData = function () {
        hideAddDiv();
        $('#divOperation').hide();
        $('#divFileUpload').show();
    };

    var hideUploadData = function () {
        $('#divFileUpload').hide();
        $('#divOperation').show();
    };

    var showAddDiv = function () {
        hideUploadData();
        $('#divOperation').hide();
        $('#divMedicineSetup').show();
    };

    var hideAddDiv = function () {
        $('#divMedicineSetup').hide();
        $('#divOperation').show();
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

    var uploadData = function () {
        var formData = new FormData();
        var companyId = $('#CompanyID').val();
        var browsedFile = document.getElementById("AttachedFile").files[0];

        if (!browsedFile) {
            ShowNotification(2, 'Please select an excel file');
            return;
        };

        formData.append("companyId", companyId);
        formData.append("browsedFile", browsedFile);

        $.ajax({
            url: '/Medicine/MedicineUpload',
            method: 'post',
            data: formData,
            contentType: false,
            processData: false,
            success: function (res) {
                window.ShowNotification(res.MessageType, res.CurrentMessage);
                $('#AttachedFile').val('');
                hideAddDiv();
                hideUploadData();
            },
            error: function () {
            }
        });
    };

    var save = function () {
        var CompanyID = $('#CompanyID').val();
        var ProductID = $('#ProductID').val();
        var ProductName = $('#ProductName').val();
        var Strength = $('#Strength').val();
        var CategoryID = $('#CategoryID').select2('val');
        var GenericID = $('#GenericID').select2('val');
        var ManufacturerID = $('#ManufacturerID').select2('val');
        var Price = $('#Price').val();
        var Unit = $('#Unit').val();
        var UnitQuantity = $('#UnitQuantity').val();
        var PackType = $('#PackType').val();
        var PackSize = $('#PackSize').val();
        var DARNo = $('#DARNo').val();
        var Remarks = $('#Remarks').val();
        var IsActive = document.getElementById('IsActive').checked;

        if (!ProductName) {
            ShowNotification(2, 'Please Enter Brand Name');
            $('#ProductName').focus();
            return;
        }

        var data = {
            CompanyID: CompanyID,
            ProductID: ProductID,
            ProductName: ProductName,
            Strength: Strength,
            CategoryID: CategoryID,
            GenericID: GenericID,
            ManufacturerID: ManufacturerID,
            Price: Price,
            Unit: Unit,
            UnitQuantity: UnitQuantity,
            PackType: PackType,
            PackSize: PackSize,
            DARNo: DARNo,
            Remarks: Remarks,
            IsActive: IsActive
        }

        AjaxRequest('/Medicine/Save', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                reset();
                loadData();
                hideAddDiv();
                hideUploadData();
            }
        });
    };

    var onEdit = function (companyId, productId) {
        var data = {
            companyId: companyId,
            productId: productId
        };

        AjaxRequest('/Medicine/Get', 'get', data, false, false, function (res) {

            reset();
            showAddDiv();
            SetFormData(res, null);
            $('#GenericID').select2('val', res.GenericID);
            $('#CategoryID').select2('val', res.CategoryID);
            $('#ManufacturerID').select2('val', res.ManufacturerID);
        });
    };

    var onDelete = function (companyId, productId) {

        bootbox.confirm("Do you want to delete this record ?", function (result) {
            if (result) {
                var data = {
                    companyId: companyId,
                    productId: productId
                };
                AjaxRequest('/Medicine/Delete', 'post', data, false, false, function (res) {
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
        $('#CategoryID').select2('val','');
        $('#GenericID').select2('val','');
        $('#ManufacturerID').select2('val','');
        $('#Remarks').val('');
        hideAddDiv();
        hideUploadData();
    };

    var loadData = function () {
        var categoryId = $('#CategoryID_MS_Filter').val();
        $.ajax({
            url: '/Medicine/GetAll',
            type: 'get',
            async: false,
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            timeout: (10 * 1000),
            data: {
                companyId: $('#CompanyID').val(),
                catrgoryId: categoryId
            },
            success: function (res) {
                if (res == null) {
                    res = [];
                }
                var templateWithData = Mustache.to_html($("#templateCon").html(), { Model: res });
                $("#div-list").empty().html(templateWithData);
                var columnsToBeExported = [1, 2];
                MakePaginationWithExport('ConTable', columnsToBeExported, "Chember Setup Setup ", "", "portrait", "ChemberSetup");
            },
            error: function () {

            }
        });
    };

    var exportReport = function () {
        var url = '/Medicine/DownloadData';

        var companyId = $('#CompanyID').val();

        var extendedUrl = '?CompanyID=' + companyId;
        window.open(url + extendedUrl, '_blank');

    };

    var getNewId = function () {

        var companyId = $('#CompanyID').val();
        var data = {
            companyId: companyId
        };
        AjaxRequest('/Medicine/GetNewID', 'get', data, false, false, function (res) {
            if (res) {
                $('#ChemberID').val(res);
            }
        });
    };

    var loadSelect2 = function () {
        $('#CategoryID').select2({
            width: 'resolve'
        });

        $('#GenericID').select2({
            width: 'resolve'
        });

        $('#ManufacturerID').select2({
            width: 'resolve'
        });
    };

    var loadCombo = function () {
        var companyId = $('#CompanyID').val();
        GetCategories('CategoryID_MS_Filter', companyId, false);
        GetCategories('CategoryID', companyId, true);
        GetGenerics('GenericID', companyId, true);
        GetManufacturars('ManufacturerID', companyId, true);
    };

    return {
        init: function () {
            eventInitializer();
            //validationInit();
            //reset();
            loadData();
            loadSelect2();
            loadCombo();
        },
        OnEdit: onEdit,
        OnDelete: onDelete
    };
}();