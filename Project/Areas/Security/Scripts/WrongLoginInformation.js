var WrongLogin = function () {

    var eventInitializer = function () {
        var identityCode = $('#IdentityCode').val();
        GetAllExportType("ExportType", identityCode, false);
        GetUsers("UserName", identityCode, true);
        $('#BtnClear').click(function() {
            $('input[type=text]').val('');
            $('select').each(function () {
                (this).selectedIndex = 0;
            });
        });
        var appClientId = identityCode.substring(0, 4);
        $('#BtnSearch').click(previewReport);
        $('#BtnExport').click(exportReport);
    };
    var previewReport = function () {

        var url = '/SecurityReport/WrongLogInReport';
        var identityCode = $('#IdentityCode').val();
        var userName = $('#UserName').val();
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var isWrongLogin = $('input[type="radio"][name="IsWrongLogin"]:checked').val();
        
        var extendedUrl = '?identityCode=' + identityCode + '&userName=' + userName + '&fromDate=' + fromDate + '&toDate=' + toDate + '&isWrongLogin=' + isWrongLogin;
        window.open(url + extendedUrl, '_blank');
    };
    var exportReport = function () {

        var url = '/SecurityReport/ExportWrongLogInReport';
        var identityCode = $('#IdentityCode').val();
        var userName = $('#UserName').val();
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var isWrongLogin = $('input[type="radio"][name="IsWrongLogin"]:checked').val();

        var extendedUrl = '?identityCode=' + identityCode + '&userName=' + userName + '&fromDate=' + fromDate + '&toDate=' + toDate + '&isWrongLogin=' + isWrongLogin;
        window.open(url + extendedUrl, '_blank');
    };
    return {
        init: function () {
            eventInitializer();
        }
    };
}();