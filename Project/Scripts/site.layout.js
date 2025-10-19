$(document)
    .ajaxStart(function () { ShowLoaderGlobal(); })
    .ajaxStop(function () { HideLoaderGlobal(); });

$('.decimal').on('keyup', function (e) {
    var ex = /^[0-9]+\.?[0-9]*$/;
    if (ex.test(this.value) == false) {
        this.value = this.value.substring(0, this.value.length - 1);
    }

});

$('.number').on('keyup', function (e) {
    var ex = /^[0-9]*$/;
    if (ex.test(this.value) == false) {
        this.value = this.value.substring(0, this.value.length - 1);
    }
});

$('.datepicker-not-allow-futuredate').prop('readonly', true);

$('.datepicker-not-allow-futuredate').datepicker({
    format: 'dd-M-yyyy',
    autoclose: true,
    todayBtn: 'linked',
    todayHightlight: true,
    endDate: "current"
});

$('.datepicker-allow-futuredate').prop('readonly', true);

$('.datepicker-allow-futuredate').datepicker({
    format: 'dd-M-yyyy',
    autoclose: true,
    todayBtn: 'linked',
    todayHightlight: true
});

$('.readonly-input').prop('readonly', true);

$('.disabled-input').prop('disabled', true);

$(function () {
    $('.datepicker').prop("readonly", true);
    $('.datepicker').datepicker({
        format: 'dd-M-yyyy',
        autoclose: true,
        todayBtn: 'linked',
        todayHightlight: true
    });
    var today = new Date();
    today.setDate(today.getDate());
});

function SearchEmployee(companyId, controlId, nextCallFunction) {
    $('#SearchEmployeeModal').modal('show');
    LoadSearchEmployee(companyId, controlId, nextCallFunction);
}

function LoadSearchEmployee(companyId, controlId, nextCallFunction) {
    var url = '/Common/LoadSearchEmployee';
    $('#Div-EmployeeList').empty();
    $('#Div-EmployeeList').load(url);
    $('#companyId').val(companyId);
    $('#nextId').val(controlId);
    $('#nextMethod').val(nextCallFunction);
}

function SearchSpecificEmployee(companyId, controlId, nextCallFunction) {
    $('#SearchEmployeeWithSpecificModal').modal('show');
    LoadSpecificSearchEmployee(companyId, controlId, nextCallFunction);
}

function LoadSpecificSearchEmployee(companyId, controlId, nextCallFunction) {
    var url = '/Common/LoadSpecificSearchEmployee';
    $('#Div-EmployeeListSpecific').empty();
    $('#Div-EmployeeListSpecific').load(url);
    $('#companyId').val(companyId);
    $('#nextId').val(controlId);
    $('#nextMethod').val(nextCallFunction);
}
