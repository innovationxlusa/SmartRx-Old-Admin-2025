var applicationList = [];
var FAQSetup = function () {
    var frmName = "frmFAQSetup";

    var eventInitializer = function () {
        $('#BtnSave').click(save);
        $('#BtnReset').click(reset);
        $('input[type=radio][name=select]').change(function () {
            loadList();
        });
        $('#Filter').change(function () {
            loadList();
        });
    };


    var save = function () {
        GetDataFromDataTable();
        var questionType = $('input[name="select"]:checked').val();
        var selectedId = "";
        if (questionType == 'Lab') {
            selectedId = $('#TestID').val();
        } else {
            selectedId = $('#GenericID').val();
        }

        if (!selectedId) {
            ShowNotification(2, 'Please select generic/test.');
            return;
        }

        var url = 'FAQSetup/Create';
        applicationList = JSON.stringify({ 'model': applicationList, 'questionType': questionType, 'selectedId': selectedId });
        bootbox.confirm("Do you want to save?", function (result) {
            if (result) {
                $.ajax({
                    url: url,
                    contentType: 'application/json;charset=utf-8',
                    method: 'post',
                    dataType: 'json',
                    data: applicationList,
                    success: function (data) {
                        var vmMsg = data;
                        window.ShowNotification(vmMsg.MessageType, vmMsg.CurrentMessage);
                        loadList();
                        $('#FAQModal').modal('hide');
                    },
                });
            }
        });
    };

    var GetDataFromDataTable = function () {

        applicationList = [];


        $('#ConTable tr').each(function (i) {
            if (i > 0) {

                var SL = $(this).find('td').eq(1).text().trim();
                var applicationListObj = new Object();
                applicationListObj.QuestionType = $(this).find('td').eq(0).text().trim();
                applicationListObj.SL = SL;
                applicationListObj.Question = $(this).find('td').eq(2).text().trim();
                applicationListObj.Answer = $("#txt_" + SL).val();
                applicationList.push(applicationListObj);

            }

        });

    }

    var reset = function () {
        $('input[type=text]').val('');
        $('input[type=hidden]').val('');
        $('#Remarks').val('');
        resetValidation();
    };

    var loadData = function (id) {
        $('#FAQModal').modal('show');
        var questionType = $('input[name="select"]:checked').val();
        if (questionType == 'Lab') {
            $('#TestID').val(id);
        } else {
            $('#GenericID').val(id);
        }
        var data = {
            questionType: questionType,
            selectedId: id
        };
        AjaxRequest('/FAQSetup/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateCon").html(), { Model: res });
            $("#div-list").empty().html(templateWithData);
            var columnsToBeExported = [1, 2];
            MakeWithoutPagination('ConTable', columnsToBeExported, "Chember Setup Setup ", "", "portrait", "ChemberSetup");
        });
    };

    var loadList = function () {
        var type = $('input[name="select"]:checked').val();
        var filter = $('#Filter').val();

        var data = {
            type: type,
            filter: filter
        };
        AjaxRequest('/FAQSetup/GetList', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            if (type == 'Lab') {
                var templateWithData = Mustache.to_html($("#templateConLab").html(), { Model2: res });
                $("#div-list2").empty().html(templateWithData);
                var columnsToBeExported = [1, 2];
                MakePaginationWithExport('ConTableLab', columnsToBeExported, "Chember Setup Setup ", "", "portrait", "ChemberSetup");
            } else {
                var templateWithData = Mustache.to_html($("#templateConGeneric").html(), { Model: res });
                $("#div-list2").empty().html(templateWithData);
                var columnsToBeExported = [1, 2];
                MakePaginationWithExport('ConTableGeneric', columnsToBeExported, "Chember Setup Setup ", "", "portrait", "ChemberSetup");
            }
            
        });
    };

    var loadSelect2 = function () {
        $('#TestID').select2({
            width: 'resolve',
            placeholder: "Select Test",
            allowClear: true
        });
        $('#GenericID').select2({
            width: 'resolve',
            placeholder: "Select Generic",
            allowClear: true
        });
    };

    var loadCombo = function () {
        GetGenerics('GenericID', '0101', true);
        GetAllLabInvestigation('TestID', '0101', true);
    };

    return {
        init: function () {
            eventInitializer();
            //loadSelect2();
            loadCombo();
            loadList();
            
        },
        LoadData: loadData
    };
}();