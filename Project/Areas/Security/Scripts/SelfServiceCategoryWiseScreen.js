var SelfServiceCategoryWiseScreen = function () {
    var frmName = "SelfServiceCategory";
    var eventInitializer = function () {
        var identityCode = $('#IdentityCode').val();
        var appClientId = identityCode.substring(0, 4);

        $('#BtnSave').click(save);
        $('#BtnReset').click(reset);
        $('#ScreenCode').change(setScreenCategories);
    };
    var save = function () {
        var categoryIdArray = [];
        var categories = '';
        categoryIdArray = $('#CategoryId').val();
        $.each(categoryIdArray, function (index) {
            categories = categories + categoryIdArray[index] + ',';
        });
        if (IsValidForm(frmName)) {
            var data = {
                ScreenCode: $('#ScreenCode').val(),
                CategoryId: categories.substring(0, categories.length - 1)
            };
            AjaxRequest('/CategoryWiseSelfService/Save', 'post', data, false, false, function (res) {
                window.ShowNotification(res.MessageType, res.CurrentMessage);
                if (res.MessageType == 1) {
                    reset();
                    loadData();
                }
            });

        }
    };

    var setScreenCategories = function () {
        $('#CategoryId').select2("val", -1);
        var data =
        {
            screenCode: $('#ScreenCode').val()
        };
        AjaxRequest('/CategoryWiseSelfService/GetCategoriesByScreenCode', 'post', data, false, false, function (res) {
            if (res != null) {
                var loadedCategories = [];
                loadedCategories.push("High");
                $.each(res, function (index) {
                    loadedCategories.push(res[index].CategoryId);
                });
                $('#CategoryId').select2('val', loadedCategories);
            }
        });
    };

    var validationInit = function () {

        $('#' + frmName).bootstrapValidator({
            message: 'This value is not valid',
            feedbackIcons: {
                invalid: 'glyphicon glyphicon-remove',
                validating: 'glyphicon glyphicon-refresh'
            },
            fields: {
                ScreenCode: {
                    group: '.validation',
                    validators: {
                        notEmpty: {
                            message: "This field can't be empty"
                        }
                    }
                },
                CategoryId: {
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

    var loadData = function () {
        var data = {
            appClientId: $('#IdentityCode').val().substring(0, 4)
        };
        AjaxRequest('/CategoryWiseSelfService/GetAll', 'get', data, false, false, function (res) {
            if (res == null) {
                res = [];
            }
            var templateWithData = Mustache.to_html($("#templateSelfServiceScreenCategory").html(), { SelfServiceScreenCategory: res });
            $("#div-screen-list").empty().html(templateWithData);
            var columnsToBeExported = [0, 1, 2];
            MakePaginationWithExport('SelfServiceScreenCategory', columnsToBeExported, "Category Wise Self-Service", "", "portrait", "Category Wise Self-Service");
        });
    };


    var onDelete = function (screenCode, categoryId) {
        var data = {
            screenCode: screenCode,
            categoryId: categoryId
        };
        AjaxRequest('/CategoryWiseSelfService/DeleteByScreenCodeAndCategory', 'post', data, false, false, function (res) {
            ShowNotification(res.MessageType, res.CurrentMessage);
            loadData();
        });
    };
    var reset = function () {
        $('input[type=text]').val('');
        $('input[type=hidden]').val('');
        $('#CategoryId').select2("val", "");
        resetValidation();

    };
    return {
        init: function () {
            $('#CategoryId').select2({
                width: 'resolve',
            });
            eventInitializer();
            validationInit();
            reset();
            GetSelfServiceScreens('ScreenCode', true);
            GetSelfServiceCategories("CategoryId", $('#IdentityCode').val().substring(0, 4), false);
            loadData();
        },
        OnDelete: onDelete
    };
}();