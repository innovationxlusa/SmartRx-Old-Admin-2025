//Security Combo 

function EmailTemplateType(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/EmailTemplateTypeInfo';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAllTemplateType(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetTemplateType';
    var data = {
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetTemplateKeyword(controlId, isDefaultRecordRequired) {
    var url = '/Common/GetTemplateKeyword';
    var data = {
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetModules(controlId, appClientId, isDefaultRecordRequired) {
    var url = '/Common/GetModules';
    var data = {
        appClientId: appClientId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetSubModuleByModuleId(controlId, moduleId, isDefaultRecordRequired) {
    var url = '/Common/GetSubModules';
    var data = {
        moduleId: moduleId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetScreenBySubmoduleId(controlId, moduleId, subModuleId, isDefaultRecordRequired) {
    var url = '/Common/GetScreenCodes';
    var data = {
        moduleId: moduleId,
        subModuleId: subModuleId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetOperations(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetOperations';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetUsers(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/UserList';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetUserRoles(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetUserRoles';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}


//Security Combo


//Employee Combo

function GetDistrict(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllDistrict';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetThana(controlId, companyId, districtId, isDefaultRecordRequired) {
    var url = '/Common/GetAllThana';
    var data = {
        companyId: companyId,
        districtId: districtId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

//Functions

function GetAllUploadPurpose(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAllUploadPurpose';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function Select2DropDownWithJsonData(controlId, parameter, url, isMultiselect) {
    var placeholder = "";
    if (isMultiselect) {
        placeholder = "Please Select";
    } else {
        placeholder = "Select Multiple Item";
    }
    var array = [];
    $.ajax({
        url: url,
        type: 'get',
        async: false,
        data:parameter,
        success: function (res) {
            for (var i = 0; i < res.length; i++) {
                array.push({ id: "" + res[i].Value, text: "" + res[i].Text });
            }
            $('#' + controlId).select2({
                width: 'resolve',
                multiple:isMultiselect,
                initSelection: function (element, callback) {
                    var selection = _.find(array, function (metric) {
                        return metric.id === element.val();
                    });
                    callback(selection);
                },
                query: function (options) {
                    var pageSize = 100;
                    var startIndex = (options.page - 1) * pageSize;
                    var filteredData = array;

                    if (options.term && options.term.length > 0) {
                        if (!options.context) {
                            var term = options.term.toLowerCase();
                            options.context = array.filter(function (metric) {
                                return (metric.text.toLowerCase().indexOf(term) !== -1);
                            });
                        }
                        filteredData = options.context;
                    }

                    options.callback({
                        context: filteredData,
                        results: filteredData.slice(startIndex, startIndex + pageSize),
                        more: (startIndex + pageSize) < filteredData.length
                    });
                },
                
                placeholder: placeholder
            });

        },
        error: function () {
        }
    });
}

function LoadCombo(controlId, url, parameter, isDefaultRecordRequired) {
    $.ajax({
        url: url,
        type: 'get',
        async: false,
        data: parameter,
        success: function (res) {
            var data = res;

            $("#" + controlId).empty();
            $("#" + controlId).get(0).options.length = 0;
            if (isDefaultRecordRequired) {
                $("#" + controlId).get(0).options[0] = new Option("---- Select -----", "");
            }
            if (data != null) {
                $.each(data, function (index, item) {
                    $("#" + controlId).get(0).options[$("#" + controlId).get(0).options.length] = new Option(item.Text, item.Value);
                });
            }
        },
        error: function () {
        }
    });
}

function GetProjectWiseBudgetLine(controlId, companyId, projectCodeId, isDefaultRecordRequired) {
    var url = '/Common/GetProjectWiseBudgetLine';
    var data = {
        companyId: companyId,
        projectCodeId: projectCodeId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}

function GetAttendanceStatus(controlId, companyId, isDefaultRecordRequired) {
    var url = '/Common/GetAttendanceStatus';
    var data = {
        companyId: companyId
    };
    LoadCombo(controlId, url, data, isDefaultRecordRequired);
}