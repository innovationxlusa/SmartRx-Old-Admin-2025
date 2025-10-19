
var QueryExecution = function () {
    var frmName = "frmQueryExecution";

    var eventInitializer = function () {
        $('#BtnExecute').click(executeQuery);
        $('#BtnDownload').click(DownloadData);
        $('#BtnReset').click(reset);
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
                Query: {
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

    var executeQuery = function () {
        var query = $('#Query').val();
        if (!query) {
            ShowNotification(2, 'Please enter query.');
            $('#Query').focus();
            return;
        }
        var data = {
            query: query
        }

        AjaxRequest('/QueryExecution/ExecuteQuery', 'post', data, false, false, function (res) {
            window.ShowNotification(res.MessageType, res.CurrentMessage);
            if (res.MessageType == 1) {
                reset();
            }
        });
    };

    function DownloadData() {
        var query = $('#Query').val();
        if (!query) {
            ShowNotification(2, 'Please enter query.');
            $('#Query').focus();
            return;
        }
        var url = '/QueryExecution/DownloadReport';
        var extendedUrl = '?query=' + query;
        window.open(url + extendedUrl, '_blank');
    }

    var reset = function () {
        $('#Query').val('');

    };

    return {
        init: function () {
            eventInitializer();
            reset();
        },
    };
}();