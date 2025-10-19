var SmartRX = function () {
    var frmName = "frmSmartRX";

    var eventInitializer = function () {
        alert();
        $('#BtnSaveRX').click(save);
        $('#BtnReset').click(reset);
        $('#BtnAddAdvice').click(addAdvice);
        $('#BtnAddInstruction').click(addInstruction);
        //$('#labelChember').click(showHideChember);
    };

    var showHideChember = function () {
        var x = document.getElementById("divChember");
        if (x.style.display === "none") {
            x.style.display = "block";
            document.getElementById('labelChember').innerHTML = '-';
        } else {
            x.style.display = "none";
            document.getElementById('labelChember').innerHTML = '+';
        }
    };

    var addAdvice = function () {
        var newAdvice = $('#AdviceSelection').val() + '. ';
        var oldAdvice = $('#Advice').val();
        $('#Advice').val('');
        if (oldAdvice) {
            $('#Advice').val(oldAdvice + newAdvice);
        }
        else {
            $('#Advice').val(newAdvice);
        }
        $('#AdviceSelection').val('');
    };

    var addInstruction = function () {
        instructionCounter++;
        var newInstruction = $('#Instruction').val();
        newInstruction = newInstruction + '. ';
        var oldInstruction = document.getElementsByName('Notes' + counter)[0].value;
        document.getElementsByName('Notes' + counter)[0].value = '';
        if (oldInstruction) {
            document.getElementsByName('Notes' + counter)[0].value = oldInstruction + '#' + newInstruction;
        } else {
            document.getElementsByName('Notes' + counter)[0].value = newInstruction;
        }

        $('#Instruction').val('');
    };

    $('#BtnAddMedicine').click(function (event) {
        var counter = 0;
        var medicineTxt = $('#MedicineName').val();

        if (!medicineTxt) {
            ShowNotification(2, "Please enter medicine.");
            $('#MedicineName').focus();
            return;
        }

        if (medicineTxt) {
            event.preventDefault();
            counter++;
            var newRow = jQuery('<tr><td class="collapse"><input type="text" readonly="readonly" class="form-control" value = "' + counter + '" name="slNo' +
                counter +
                '"/><td><input type="text" readonly="readonly" class="form-control" id="MedicineName" value="' + medicineTxt + '" name="MedicineName' +
                counter +
                '"/><td><input type="text" id="Dose" class="form-control" name="Dose' +
                counter +
                '"/><td><input type="text" id="Frequency"  class="form-control" list="json-datalistDose" oninput="SmartRX.loadDataForDose()" name="Frequency' +
                counter +
                '"/><datalist id="json-datalistDose"></datalist></td><td><input type="text" id="Duration" onkeypress="return integer(event,this)" class="form-control" list="json-datalistDuration" oninput="SmartRX.loadDataForDuration()" name="Duration' +
                counter +
                '"/></td><td class="collapse"><input type="text" class="form-control" onkeypress="return decimal(event,this)" id="Quantity" name="Quantity' +
                counter +
                '"/><datalist id="json-datalistDuration"></datalist></td><td><input type="text"  id="Instruction" class="form-control" list="json-datalistNotes" oninput="SmartRX.loadDataForInstruction()" name="Instruction' +
                counter +
                '"/></td></tr>');
            jQuery('table.medicine-list').append(newRow);
        } else {
            ShowNotification(2, "Please enter medicine.");
        }
        $('#MedicineName').val('');

    });

    $('#BtnAddLabInvestigation').click(function (event) {
        var counter = 0;
        var TestName = $('#TestName').val();

        if (!TestName) {
            ShowNotification(2, "Please enter test name.");
            $('#TestName').focus();
            return;
        }

        if (TestName) {
            event.preventDefault();
            counter++;
            var newRow = jQuery('<tr><td class="collapse"><input type="text" readonly="readonly" class="form-control" value = "' + counter + '" name="slNo' +
                counter +
                '"/><td><input type="text" readonly="readonly" class="form-control" id="TestName" value="' + TestName + '" name="TestName' +
                counter +
                '"/><datalist id="json-datalistDuration"></datalist></td><td><input type="text"  id="Instruction" class="form-control"  name="Instruction' +
                counter +
                '"/></td></tr>');
            jQuery('table.LabInvestigation-list').append(newRow);
        } else {
            ShowNotification(2, "Please select test.");
        }
        $('#TestName').val('');

    });

    $('#BtnRemoveMedicine').click(function (event) {
        var table = document.getElementById('medicineTable');
        var rowCount = table.rows.length;
        if (rowCount < 2) {
            ShowNotification(2, "No Row Available.");
            return false;
        }

        $('#medicineTable tr:last').remove();
        if (counter > 0) {
            counter = counter - 1;
        }
    });

    $('#BtnRemoveLabInvestigation').click(function (event) {
        var table = document.getElementById('LabInvestigationTable');
        var rowCount = table.rows.length;
        if (rowCount < 2) {
            ShowNotification(2, "No Row Available.");
            return false;
        }

        $('#LabInvestigationTable tr:last').remove();
        if (counter > 0) {
            counter = counter - 1;
        }
    });

    $('#BtnRemoveLab').click(function (event) {
        var table = document.getElementById('labTable');
        var rowCount = table.rows.length;
        if (rowCount < 2) {
            ShowNotification(2, "No Row Available.");
            return false;
        }

        $('#labTable tr:last').remove();
        if (labCounter > 0) {
            labCounter = labCounter - 1;
        }
    });

    var loadDataByMedicineName = function () {
        var dataList = document.getElementById('json-datalist');

        var companyId = $('#CompanyID').val();
        var text = $('#MedicineName').val();

        var data = {
            companyId: companyId,
            text: text
        };
        //$('#MedicineName').empty();

        if (text.length > 1) {
            $.ajax({
                url: '/SmartRX/GetAllMedicineByText',
                contentType: 'application/json;charset=utf-8',
                method: 'get',
                dataType: 'json',
                data: data,
                success: function (res) {
                    dataList.innerHTML = '';
                    if (res) {
                        for (var i = 0; i < res.length; i++) {
                            var option = document.createElement('option');
                            option.value = res[i].ProductName;
                            dataList.appendChild(option);
                        }
                    }
                    GetAllMedicineByText('MedicineID', companyId, text, false);
                },
                error: function () {

                }

            });
        }
    };

    var loadDataByLabInvestigationName = function () {
        var dataList = document.getElementById('json-datalistLabInvestigation');

        var companyId = $('#CompanyID').val();
        var text = $('#TestName').val();

        var data = {
            companyId: companyId,
            text: text
        };

        if (text.length > 1) {
            $.ajax({
                url: '/SmartRX/GetAllLabInvestigationByText',
                contentType: 'application/json;charset=utf-8',
                method: 'get',
                dataType: 'json',
                data: data,
                success: function (res) {
                    dataList.innerHTML = '';
                    if (res) {
                        for (var i = 0; i < res.length; i++) {
                            var option = document.createElement('option');
                            option.value = res[i].ProductName;
                            dataList.appendChild(option);
                        }
                    }
                },
                error: function () {

                }

            });
        }
    };

    var loadAdvice = function () {

        var dataList = document.getElementById('json-datalistAdviceSelection');
        var companyId = $('#CompanyID').val();
        var text = $('#AdviceSelection').val();

        var data = {
            companyId: companyId,
            text: text
        };
        //$('#MedicineName').empty();

        if (text.length > 1) {
            $.ajax({
                url: '/SmartRX/GetAllAdviceByText',
                contentType: 'application/json;charset=utf-8',
                method: 'get',
                dataType: 'json',
                data: data,
                success: function (res) {
                    dataList.innerHTML = '';
                    if (res) {
                        for (var i = 0; i < res.length; i++) {
                            var option = document.createElement('option');
                            option.value = res[i].Advice;
                            dataList.appendChild(option);
                        }
                    }
                },
                error: function () {

                }

            });
        }

    };

    var loadDataForDose = function () {

        var dataList = document.getElementById('json-datalistDose');
        dataList.innerHTML = '';

        var data = {
            '0+0+1': '0+0+1',
            '1+0+0': '1+0+0',
            '0+1+0': '0+1+0',
            '0+1+1': '0+1+1',
            '1+0+1': '1+0+1',
            '1+1+0': '1+1+0',
            '1+1+1': '1+1+1',
            '০+০+১': '০+০+১',
            '০+১+১': '০+১+১',
            '১+০+১': '১+০+১',
            '১+১+০': '১+১+০',
            '১+০+০': '১+০+০'
        };

        for (i in data) {
            var option = document.createElement('option');
            option.value = data[i];
            dataList.appendChild(option);
        }
    };

    var loadDataForDuration = function () {

        var dataList = document.getElementById('json-datalistDuration');
        dataList.innerHTML = '';

        var data = {
            '3': '3',
            '7': '7',
            '14': '14',
            '21': '21',
            '30': '30',
            '60': '60',
            '120': '120',
            '180': '180'
        };

        for (i in data) {
            var option = document.createElement('option');
            option.value = data[i];
            dataList.appendChild(option);
        }
    };

    var loadDataForInstruction = function () {

        var dataList = document.getElementById('json-datalistNotes');
        dataList.innerHTML = '';

        var data = {
            'খাবার আগে': 'খাবার আগে',
            'খাবার পরে': 'খাবার পরে',
            'খাবার আগে ঝাঁকিয়ে নিবেন': 'খাবার আগে ঝাঁকিয়ে নিবেন',
        };

        for (i in data) {
            var option = document.createElement('option');
            option.value = data[i];
            dataList.appendChild(option);
        }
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
                PatientName: {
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

    var save = function () {

        getDataFromDataTable();
        getDataFromDataTableForLabInvestigation();

        var CompanyID = $('#CompanyID').val();
        var UserID = $('#UserID').val();
        var PrescriptionID = $('#PrescriptionID').val();
        var ChemberName = $('#ChemberName').val();
        var ContactNo = $('#ContactNo').val();
        var ChemberAddress = $('#ChemberAddress').val();
        var Area = $('#Area').val();
        var District = $('#District').val();
        var PostalCode = $('#PostalCode').val();
        var VisitingHours = $('#VisitingHours').val();
        var ChemberRemarks = $('#ChemberRemarks').val();
        var DoctorName = $('#DoctorName').val();
        var DoctorSpecialization = $('#DoctorSpecialization').val();
        var DoctorDepartment = $('#DoctorDepartment').val();
        var DoctorDesignation = $('#DoctorDesignation').val();
        var BMDCRegistrationNo = $('#BMDCRegistrationNo').val();
        var DoctorRemarks = $('#DoctorRemarks').val();
        var PatientName = $('#PatientName').val();
        var Age = $('#Age').val();
        var Gender = $('#Gender').val();
        var BloodGroup = $('#BloodGroup').val();
        var PatientAddress = $('#PatientAddress').val();
        var PatientContactNo = $('#PatientContactNo').val();
        var PatientWeight = $('#PatientWeight').val();
        var PatientBloodPressure = $('#PatientBloodPressure').val();
        var ChiefComplaint = $('#ChiefComplaint').val();
        var PresentIllness = $('#PresentIllness').val();
        var PastIllness = $('#PastIllness').val();
        var MedicineHistory = $('#MedicineHistory').val();
        var PastInvestigationRecord = $('#PastInvestigationRecord').val();
        var PatientHistoryRemarks = $('#PatientHistoryRemarks').val();
        var GeneralExamination = $('#GeneralExamination').val();
        var SystemicExamination = $('#SystemicExamination').val();
        var Diagnosis = $('#Diagnosis').val();
        var DiagonosisRemarks = $('#DiagonosisRemarks').val();
        var Remarks = $('#Remarks').val();
        var Advice = $('#AdviceSelection').val();
        var DiscountMedicine = $('#DiscountMedicine').val();
        var DiscountLab = $('#DiscountLab').val();
        var NextAppointmentDate = $('#NextAppointmentDate').val();
        var PrescriptionDate = $('#PrescriptionDate').val();
        var ReferredConsultentName = $('#ReferredConsultentName').val();
        var ReferredConsultentSpecialization = $('#ReferredConsultentSpecialization').val();
        var ReferredConsultentChember = $('#ReferredConsultentChember').val();
        var ReferredConsultentNotes = $('#ReferredConsultentNotes').val();

        if (!PatientName) {
            ShowNotification(2, 'Please enter Patient Name.');
            $('#PatientName').focus();
            return;
        }

        var url = 'SmartRX/Save';
        var list = JSON.stringify({
            'CompanyID': CompanyID, 'UserID': UserID, 'PrescriptionID': PrescriptionID, 'ChemberName': ChemberName, 'ContactNo': ContactNo, 'ChemberAddress': ChemberAddress, 'Area': Area, 'District': District, 'PostalCode': PostalCode, 'VisitingHours': VisitingHours, 'ChemberRemarks': ChemberRemarks,
            'DoctorName': DoctorName, 'DoctorSpecialization': DoctorSpecialization, 'DoctorDepartment': DoctorDepartment, 'DoctorDesignation': DoctorDesignation, 'BMDCRegistrationNo': BMDCRegistrationNo, 'DoctorRemarks': DoctorRemarks,
            'PatientName': PatientName, 'Age': Age, 'Gender': Gender, 'BloodGroup': BloodGroup, 'PatientAddress': PatientAddress, 'PatientContactNo': PatientContactNo, 'PatientWeight': PatientWeight, 'PatientBloodPressure': PatientBloodPressure,
            'ChiefComplaint': ChiefComplaint, 'PresentIllness': PresentIllness, 'PastIllness': PastIllness, 'MedicineHistory': MedicineHistory, 'PastInvestigationRecord': PastInvestigationRecord, 'PatientHistoryRemarks': PatientHistoryRemarks,
            'GeneralExamination': GeneralExamination, 'SystemicExamination': SystemicExamination, 'Diagnosis': Diagnosis, 'DiagonosisRemarks': DiagonosisRemarks, 'Remarks': Remarks,
            'Advice': Advice, 'DiscountMedicine': DiscountMedicine, 'DiscountLab': DiscountLab, 'NextAppointmentDate': NextAppointmentDate,
            'PrescriptionDate': PrescriptionDate, 'ReferredConsultentName': ReferredConsultentName, 'ReferredConsultentSpecialization': ReferredConsultentSpecialization,
            'ReferredConsultentChember': ReferredConsultentChember, 'ReferredConsultentNotes': ReferredConsultentNotes, 'details': prescriptionList, 'lab': labInvestigationList
        });

        bootbox.confirm("Do you want to save this prescription?", function (result) {
            if (result) {
                $.ajax({
                    url: url,
                    contentType: 'application/json;charset=utf-8',
                    method: 'post',
                    dataType: 'json',
                    data: list,
                    success: function (data) {
                        var vmMsg = data;
                        window.ShowNotification(vmMsg.MessageType, vmMsg.CurrentMessage);
                        //Clear();
                        //LoadEmployeeList();
                        //$("#medicineTable").find("tr:gt(0)").remove();
                        //loadCurrentPatientDetailData();
                    },
                    error: function () {

                    }

                });
                replacedArray = [];
            }
        });

    };

    var reset = function () {
        $('input[type=text]').val('');
        $('input[type=hidden]').val('');
        counter = 0;
        labCounter = 0;
        paramedicCounter = 0;
        $("#medicineTable").find("tr:gt(0)").remove();
        $("#labTable").find("tr:gt(0)").remove();
        //resetValidation();
        $('#PatientID').focus();
        document.getElementById("divSidebar").style.overflow = "initial";
    };

    var resetPrescription = function () {
        $('#Rx').val('');
        $('#Advice').val('');
        $('#DiscountPercent').val('');
        $('#MedicineCategoryID')[0].selectedIndex = 0;
        document.getElementById('IsOperationAdviced').checked = false;
        counter = 0;
        labCounter = 0;
        paramedicCounter = 0;
        instructionCounter = 0;
        $("#medicineTable").find("tr:gt(0)").remove();
        $("#labTable").find("tr:gt(0)").remove();
        $("#paramedicTable").find("tr:gt(0)").remove();
        document.getElementById("prescriptionDiv").style.display = "none";
        //resetValidation();
        $('#PatientID').focus();

    };

    var getDataFromDataTable = function () {

        prescriptionList = [];

        var tableData = document.getElementById('medicineTable');

        //var element = tableData.rows.item(row).cells[i];

        var numberOfRows = tableData.rows.length;
        for (var i = 1; i < numberOfRows; i += 1) {
            var prescriptionListObj = new Object();
            var row = tableData.rows[i];
            for (c = 0; c < row.cells.length; c++) {
                var element = row.cells[c];
                if (element.childNodes[0].getAttribute('type') == 'text') {
                    if (c == 1) {
                        prescriptionListObj.MedicinName = element.childNodes[0].value;
                    }
                    if (c == 3) {
                        prescriptionListObj.Dose = element.childNodes[0].value;
                    }
                    if (c == 5) {
                        prescriptionListObj.Duration = element.childNodes[0].value;
                    }
                    if (c == 6) {
                        prescriptionListObj.Notes = element.childNodes[0].value;
                    }
                    if (c == 8) {
                        prescriptionListObj.Quantity = element.childNodes[0].value;
                    }
                }

            }
            prescriptionList.push(prescriptionListObj);
        }
    };

    var getDataFromDataTableForLabInvestigation = function () {

        labInvestigationList = [];

        var tableData = document.getElementById('LabInvestigationTable');

        //var element = tableData.rows.item(row).cells[i];

        var numberOfRows = tableData.rows.length;
        for (var i = 1; i < numberOfRows; i += 1) {
            var labListObj = new Object();
            var row = tableData.rows[i];
            for (c = 0; c < row.cells.length; c++) {
                var element = row.cells[c];
                if (element.childNodes[0].getAttribute('type') == 'text') {
                    if (c == 1) {
                        labListObj.Investigation = element.childNodes[0].value;
                    }
                    if (c == 2) {
                        labListObj.Instruction = element.childNodes[0].value;
                    }
                }

            }
            labInvestigationList.push(labListObj);
        }
    };

    return {
        init: function () {
            alert();
            eventInitializer();
            validationInit();
            reset();
        },
        loadDataByMedicineName: loadDataByMedicineName,
        loadDataByLabInvestigationName: loadDataByLabInvestigationName,
        loadAdvice: loadAdvice,
        loadDataForInstruction: loadDataForInstruction,
        loadDataForDose: loadDataForDose,
        loadDataForDuration: loadDataForDuration,
        showHideChember: showHideChember
    };
}();