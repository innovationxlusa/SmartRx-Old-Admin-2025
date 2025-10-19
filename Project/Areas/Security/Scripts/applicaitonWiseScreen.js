$(document).ready(function () {

    var appClientId = $('#AppClientId').val();
    var url = 'ApplicationClient/GetPermittedScreens';
    $.get(url + '?appClientId=' + appClientId, function (res, status) {
        for (var i = 0; i < res.length; i++) {
            document.getElementById('Screen_' + res[i]).checked = true;
        }
    });
});



$('.ChkSubModule').change(function () {
    var subModuleId = this.id;
    var isChecked = document.getElementById(subModuleId).checked;

    $('.' + subModuleId + ' input[type=checkbox]').each(function () {
        document.getElementById(this.id).checked = isChecked;
    });

    var appClientId = $('#AppClientId').val();
    $.ajax({
        url: 'ApplicationClient/SaveScreenPermissionBySubModule',
        type: 'post',
        async: false,
        data: {
            appClientId: appClientId,
            subModuleId: subModuleId.split('_')[1],
            hasPermission: isChecked
        },
        success: function (res) {
        },
        error: function () {
        }
    });
});

$('.ChkScreen').change(function () {
    var screenId = this.id;
    var isChecked = document.getElementById(screenId).checked;
    screenId = screenId.split('_')[1];

    var appClientId = $('#AppClientId').val();
    $.ajax({
        url: 'ApplicationClient/SaveScreenPermissionByScreen',
        type: 'post',
        async: false,
        data: {
            appClientId: appClientId,
            screenId: screenId,
            hasPermission: isChecked
        },
        success: function (res) {
            //  window.ShowNotification(res.MessageType, res.CurrentMessage);
        },
        error: function () {
        }
    });
});

