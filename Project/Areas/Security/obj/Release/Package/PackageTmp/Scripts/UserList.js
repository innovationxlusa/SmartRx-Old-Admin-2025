var UserList = function () {

    var eventInitializer = function () {
        var companyId = $('#CompanyID').val();
        GetAllExportType("ExportType", companyId, false);
        $('#BtnClear').click(function() {
            $('#UserRole option').selectedIndex = 0;
        });
        GetUserRoles('UserRole', companyId, true);
        $('#BtnSearch').click(previewReport);
        $('#BtnExport').click(exportReport);
    };
    var previewReport = function () {

        var url = '/SecurityReport/UserList';
        var companyId = $('#CompanyID').val();
        var roleId = $('#UserRole').val();
        if (!roleId) {
            roleId = 0;
        }
        var extendedUrl = '?companyId=' + companyId + '&roleId=' + roleId;
        window.open(url + extendedUrl, '_blank');
    };
    var exportReport = function () {

        var url = '/SecurityReport/ExportUserList';
        var companyId = $('#CompanyID').val();
        var roleId = $('#UserRole').val();
        var exportType = $('#ExportType').val();
        if (roleId == null || roleId == '') {
            roleId = 0;
        }
        var extendedUrl = '?companyId=' + companyId + '&roleId=' + roleId + '&exportTypeId=' + exportType;
        window.open(url + extendedUrl, '_blank');
    };
    return {
        init: function () {
            eventInitializer();
        }
    };
}();