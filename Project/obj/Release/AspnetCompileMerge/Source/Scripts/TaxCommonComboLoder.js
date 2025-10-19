var combo = function () {

    var loadCombo = function (controlId, url, parameter, isDefaultRecordRequired) {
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
    };

    var getTaxYear = function (controlId, identityCode, isDefaultRecordRequired) {
        var url = '/Tax/FiscalYear/GetAll_SLI';
        var data = {
            identityCode: identityCode
        };
        loadCombo(controlId, url, data, isDefaultRecordRequired)
    };

    var getInvestmentType = function(controlId, identityCode, isDefaultRecordRequired) {
        var url = '/Tax/InvestmentType/GetAll_SLI';
        var data = {
            identityCode: identityCode
        };
        loadCombo(controlId, url, data, isDefaultRecordRequired);
    };

    var getSex = function (controlId, isDefaultRecordRequired) {
        var url = '/Tax/Policy/GetSexType';
        var data = {};
        loadCombo(controlId, url, data, isDefaultRecordRequired);
    };

    var getPolicies = function(controlId, fiscalYearId, isDefaultRecordRequired) {
        var url = '/Tax/Policy/GetAll_SLI';
        var data = {
            fiscalYearId: fiscalYearId
        };
        loadCombo(controlId, url, data, isDefaultRecordRequired);
    };

    var getAreas = function(controlId, identityCode, isDefaultRecordRequired) {
        var url = '/Common/GetAreas';
        var data =
        {
            identityCode: identityCode
        };
        loadCombo(controlId, url, data, isDefaultRecordRequired);
    };

    var getMonths = function (controlId, isDefaultRecordRequired) {
        var url = '/Common/GetMonths';
        var data =
        { 
        };
        loadCombo(controlId, url, data, isDefaultRecordRequired);
    };

    var getFactorCodes = function (controlId, identityCode, taxYear, isDefaultRecordRequired) {
        var url = '/Tax/Factor/GetFactorCodes';
        var data =
        {
            identityCode: identityCode,
            taxYear: taxYear
        };
        loadCombo(controlId, url, data, isDefaultRecordRequired);
    };

    return {
        getTaxYear: getTaxYear,
        getInvestmentType: getInvestmentType,
        getSex: getSex,
        getPolicies: getPolicies,
        getAreas: getAreas,
        getMonths: getMonths,
        getFactorCodes: getFactorCodes
    };
}();
