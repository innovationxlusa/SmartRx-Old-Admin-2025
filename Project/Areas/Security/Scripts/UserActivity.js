var RptUserActivity = function () {

    var eventInitializer = function () {
        loadSelect2();
        var companyId = $('#CompanyID').val();
        //GetAllExportType("ExportType", companyId, false);
        var appClientId = companyId.substring(0, 4);
        $('#BtnClear').click(function () {
            $('input[type=text]').val('');
            $('select').each(function() {
                (this).selectedIndex = 0;
            });
            $('#UserName').select2('val', '');
            $('#ScreenCode').select2('val', '');
        });
        $('#BtnSearch').click(previewReport);
        $('#BtnExport').click(exportReport);
        GetModules("ModuleId", companyId, true);
        GetOperations("Operation", companyId, true);
        GetUsers("UserName", companyId, true);
    };

    var loadSelect2 = function () {
        $('#UserName').select2({
            width: 'resolve'
        });

        $('#ScreenCode').select2({
            width: 'resolve'
        });
    };

    var previewReport = function () {

        var url = '/SecurityReport/UserActivityDetailsReport';
        var companyId = $('#CompanyID').val();
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var userName = $('#UserName').val();
        var moduleId = $('#ModuleId').val();
        var subModuleId = $('#SubModuleId').val();
        var screenCode = $('#ScreenCode').val();
        var operation = $('#Operation').val();
        if (moduleId == "*") {
            moduleId = "%";
        }
        if (subModuleId == "*") {
            subModuleId = "%";
        } else {
            subModuleId = subModuleId.substring(4, 2);
        }
        var extendedUrl = '?companyId=' + companyId + '&fromDate=' + fromDate + '&toDate=' + toDate + '&userName=' + userName + '&moduleId=' + moduleId + '&subModuleId=' + subModuleId + '&screenCode=' + screenCode + '&operation=' + operation;
        window.open(url + extendedUrl, '_blank');
    };

    var exportReport = function () {

        var url = '/SecurityReport/ExportUserActivityDetailsReport';
        var companyId = $('#CompanyID').val();
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var userName = $('#UserName').val();
        var moduleId = $('#ModuleId').val();
        var subModuleId = $('#SubModuleId').val();
        var screenCode = $('#ScreenCode').val();
        var operation = $('#Operation').val();
        var exportType = $('#ExportType').val();
        if (moduleId == "*") {
            moduleId = "%";
        }
        if (subModuleId == "*") {
            subModuleId = "%";
        } else {
            subModuleId = subModuleId.substring(4, 2);
        }
        var extendedUrl = '?companyId=' + companyId + '&fromDate=' + fromDate + '&toDate=' + toDate + '&userName=' + userName + '&moduleId=' + moduleId + '&subModuleId=' + subModuleId + '&screenCode=' + screenCode + '&operation=' + operation + '&exportTypeId=' + exportType;
        window.open(url + extendedUrl, '_blank');
    };
    $('#ModuleId').change(function () {
        var moduleId = $(this).val();
        GetSubModuleByModuleId("SubModuleId", moduleId, false);
        $('#ScreenCode').empty();
        $("#ScreenCode").get(0).options[0] = new Option("All", "%");
    });

    $('#SubModuleId').change(function () {
        var moduleId = $('#ModuleId').val();
        var subModuleId = $(this).val();
        if (subModuleId) {
            subModuleId = subModuleId.substring(4, 2);
        }
        GetScreenBySubmoduleId("ScreenCode", moduleId, subModuleId, false);
    });


    return {
        init: function () {
            eventInitializer();
        }
    };
}();