
var FileManagement = function () {
    var frmName = "frmFileManagement";

    var eventInitializer = function () {
    };

    var downloadFile = function (companyId, filePath) {
        var url = '/FileManagement/DownloadFile';
        var extendedUrl = '?companyId=' + companyId + '&filePath=' + filePath;
        window.open(filePath);
    };

    var loadData = function () {
        var data = {
            companyId: $('#CompanyID').val(),
        };
        AjaxRequest('/FileManagement/GetAllApprovedFiles', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateCon").html(), { Model: res });
            $("#div-list").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
            MakePaginationWithExport('ConTable', columnsToBeExported, "RX List", "", "portrait", "RXList");
        });
    };

    return {
        init: function () {
            eventInitializer();
            loadData();
        },
        downloadFile: downloadFile
    };
}();