var Inventory = function () {


    var ajaxGetAsync = function (url, data, callBack) {
        ajaxCall(url, data, 'GET', true, callBack, function () {
        });
    };

    var ajaxPostAsync = function (url, data, callBack) {
        ajaxCall(url, data, 'POST', true, callBack, function () {
        });
    };

    var ajaxGet = function (url, data, callBack) {
        ajaxCall(url, data, 'GET', false, callBack, function () {
        });
    };

    var ajaxPost = function (url, data, callBack) {
        ajaxCall(url, data, 'POST', false, callBack, function () {
        });
    };
    var bindSelect = function (items, controlId) {
        controlId = controlId.trim()[0] == '#' ? controlId : '#' + controlId;
        var options = '';
        if (items != null && items.length > 0) {
            for (var i = 0; i < items.length; i++) {
                options += '<option value="' + items[i].Value + '">' + items[i].Text + '</option>';
            }
        }
        $(controlId).empty().append(options);
    };

    var bindSelectWithDefault = function (items, controlId, value, text) {
        var options = '<option value="' + value + '">' + text + '</option>';
        controlId = controlId.trim()[0] == '#' ? controlId : '#' + controlId;
        var options = '';
        if (items != null && items.length > 0) {
            for (var i = 0; i < items.length; i++) {
                options += '<option value="' + items[i].Value + '">' + items[i].Text + '</option>';
            }
        }
        $(controlId).empty().append(options);
    };

    var ajaxCall = function (url, data, type, async, successCallBack, errorCallBack) {

        $.ajax({
            url: url,
            type: type,
            data: data,
            success: successCallBack,
            error: errorCallBack
        });

    };

    var alert = function (message) {
        ShowMessage(message.MessageType, message.CurrentMessage, message.MessageList, message.RedirectUrl);
    };

    return {
        ajaxGetAsync: ajaxGetAsync,
        ajaxPostAsync: ajaxPostAsync,
        ajaxGet: ajaxGet,
        ajaxPost: ajaxPost,
        bindSelect: bindSelect,
        bindSelectWithDefault: bindSelectWithDefault,
        alert: alert
    };

}();