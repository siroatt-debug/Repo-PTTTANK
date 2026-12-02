function readonlyfunction(editors) {

}

function initMCE1() {
    tinyMCE.remove();
    tinyMCE.init({
        elementpath: false,
        selector: ".divEditor",
        mode: "textareas",
        theme: "modern",
        encoding: "xml",
        height:"350",
        plugins: [
            "advlist autolink lists image charmap print preview hr anchor pagebreak",
            "searchreplace wordcount code fullscreen",
            "insertdatetime media nonbreaking save table contextmenu directionality",
            "emoticons template paste textcolor colorpicker textpattern imagetools  image"
        ], file_browser_callback: function () {
            $('#ful_Test').click();
        },
        contextmenu: "paste | link image inserttable | cell row column deletetable",
        submit_patch: true,
        menubar: false,
        image_list: [

        ],
        toolbar1: "insertfile undo redo | styleselect | fontselect | fontsizeselect | bold italic |  forecolor backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link table ",
        //toolbar2: "bullist numlist outdent indent | link table | link image ",
        fontsize_formats: "8pt 10pt 12pt 14pt 16pt 18pt 20pt 22pt 24pt 36pt",
        font_formats: 'Angsana New=angsana new,times;' + 'Arial=arial,helvetica,sans-serif;' +
        'Arial Black=arial black,avant garde;' + 'Book Antiqua=book antiqua,palatino;' +
        'Comic Sans MS=comic sans ms,sans-serif;' + 'Courier New=courier new,courier;' + 'DB Sathorn X=DB Sathorn X;' +
        'Georgia=georgia,palatino;' + 'Helvetica=helvetica;' + 'Impact=impact,chicago;' + 'Symbol=symbol;' +
        'Tahoma=tahoma,arial,helvetica,sans-serif;' + 'Terminal=terminal,monaco;' + 'Times New Roman=times new roman,times;' +
        'Trebuchet MS=trebuchet ms,geneva;' + 'Verdana=verdana,geneva;' + 'Webdings=webdings;' + 'Wingdings=wingdings,zapf dingbats',
        image_advtab: true,
        templates: [
            { title: 'Test template 1', content: 'Test 1' },
            { title: 'Test template 2', content: 'Test 2' }
        ]
        ,
        paste_data_images: true,
        init_instance_callback:
        function initTinyMCE(inst) {
            var tmp = tinyMCE.DOM.get("elm1" + '_ifr');
            
        }
    }).then(function (editors) {
        readonlyfunction(editors);
        fScrollMove();
    });;


}

function initscreen() {
    $.widget("custom.combobox", {
        _create: function () {
            this.wrapper = $("<span>")
                .addClass("custom-combobox")
                .insertAfter(this.element);

            this.element.hide();
            this._createAutocomplete();
            this._createShowAllButton();
        },

        _createAutocomplete: function () {
            var selected = this.element.children(":selected"),
                value = selected.val() ? selected.text() : "";

            this.input = $("<input>")
                .appendTo(this.wrapper)
                .val(value)
                .attr("title", "")
                .addClass("custom-combobox-input ui-widget-content ui-state-default ui-corner-left")
                .autocomplete({
                    delay: 0,
                    minLength: 0,
                    source: $.proxy(this, "_source")
                })
                .tooltip({
                    tooltipClass: "ui-state-highlight"
                });

            this._on(this.input, {
                autocompleteselect: function (event, ui) {
                    ui.item.option.selected = true;
                    this._trigger("select", event, {
                        item: ui.item.option
                    });

                    __doPostBack(this.element.attr("id"), this.element.attr("id"));
                },

                autocompletechange: "_removeIfInvalid"
            });
        },

        _createShowAllButton: function () {
            var input = this.input,
                wasOpen = false;

            $("<a>")
                .attr("tabIndex", -1)
                //.attr("title", "Show All Items")
                //.tooltip()
                .appendTo(this.wrapper)
                .button({
                    icons: {
                        primary: "ui-icon-triangle-1-s"
                    },
                    text: false
                })
                .removeClass("ui-corner-all")
                .addClass("custom-combobox-toggle ui-corner-right")
                .mousedown(function () {
                    wasOpen = input.autocomplete("widget").is(":visible");
                })
                .click(function () {
                    input.focus();

                    // Close if already visible
                    if (wasOpen) {
                        return;
                    }

                    // Pass empty string as value to search for, displaying all results
                    input.autocomplete("search", "");
                });
        },

        _source: function (request, response) {
            var matcher = new RegExp($.ui.autocomplete.escapeRegex(request.term), "i");
            response(this.element.children("option").map(function () {
                var text = $(this).text();
                if (this.value && (!request.term || matcher.test(text)))
                    return {
                        label: text,
                        value: text,
                        option: this
                    };
            }));
        },

        _removeIfInvalid: function (event, ui) {

            // Selected an item, nothing to do
            if (ui.item) {
                return;
            }

            // Search for a match (case-insensitive)
            var value = this.input.val(),
                valueLowerCase = value.toLowerCase(),
                valid = false;
            this.element.children("option").each(function () {
                if ($(this).text().toLowerCase() === valueLowerCase) {
                    this.selected = valid = true;
                    return false;
                }
            });

            // Found a match, nothing to do
            if (valid) {
                return;
            }

            // Remove invalid value
            if (value != '') {
                this.input
                    .val("")
                    .attr("title", value + " didn't match any item")
                    .tooltip("open");
                this.element.val("");
                this._delay(function () {
                    this.input.tooltip("close").attr("title", "");
                }, 2500);
                this.input.data("ui-autocomplete").term = "";
            } else {
                this.input.val("");
                this.element.val("");
                this.input.data("ui-autocomplete").term = "";
            }
            __doPostBack(this.element.attr("id"), this.element.attr("id"));
        },

        _destroy: function () {
            this.wrapper.remove();
            this.element.show();
        }
    });
    $.ui.autocomplete.prototype._renderItem = function (ul, item) {
        var term = this.term.split(' ').join('|');
        var re = new RegExp("(" + term + ")", "gi");
        var t = item.label.replace(re, "<b style=\"background-color:yellow;\">$1</b>");
        return $("<li></li>")
            .data("item.autocomplete", item)
            .append("<a>" + t + "</a>")
            .appendTo(ul);
    };
}


var deletemsg = 'คุณต้องลบรายชื่อ หรือไม่';

function checkAll(objRef) {

    var GridView = objRef.parentNode.parentNode.parentNode;

    var inputList = GridView.getElementsByTagName("input");

    for (var i = 0; i < inputList.length; i++) {

        //Get the Cell To find out ColumnIndex

        var row = inputList[i].parentNode.parentNode;

        if (inputList[i].type === "checkbox" && objRef !== inputList[i]) {

            if (objRef.checked) {

                //If the header checkbox is checked

                //check all checkboxes

                //and highlight all rows

                row.style.backgroundColor = "#C6DABE";

                inputList[i].checked = true;

            }

            else {

                //If the header checkbox is checked

                //uncheck all checkboxes

                //and change rowcolor back to original

                if (row.rowIndex % 2 === 0) {

                    //Alternating Row Color

                    row.style.backgroundColor = "#F2F2F2";

                }

                else {

                    row.style.backgroundColor = "white";

                }

                inputList[i].checked = false;

            }

        }

    }
    var chklist = checklist(objRef);
    if (chklist) {
        checkevent();
    }
    else {
        uncheckevent();
    }
}

function checklist(objRef) {
    var GridView = objRef.parentNode.parentNode.parentNode;

    var inputList = GridView.getElementsByTagName("input");

    for (var i = 0; i < inputList.length; i++) {

        //Get the Cell To find out ColumnIndex

        var row = inputList[i].parentNode.parentNode;
        if (inputList[i].type === "checkbox") {
            if (inputList[i].checked) return true;
        }

    }
    return false;
}

function checkevent() {

}


function uncheckevent() {

}

function Check_Click(objRef, msg) {
    deletemsg = msg;
    //Get the Row based on checkbox

    var row = objRef.parentNode.parentNode;

    if (objRef.checked) {

        //If checked change color to Aqua

        row.style.backgroundColor = "#C6DABE";

    }

    else {

        //If not checked change back to original color

        if (row.rowIndex % 2 === 0) {

            //Alternating Row Color

            row.style.backgroundColor = "#F2F2F2";

        }

        else {

            row.style.backgroundColor = "white";

        }

    }



    //Get the reference of GridView

    var GridView = row.parentNode;



    //Get all input elements in Gridview

    var inputList = GridView.getElementsByTagName("input");



    for (var i = 0; i < inputList.length; i++) {

        //The First element is the Header Checkbox

        var headerCheckBox = inputList[0];



        //Based on all or none checkboxes

        //are checked check/uncheck Header Checkbox

        var checked = true;

        if (inputList[i].type === "checkbox" && inputList[i] !== headerCheckBox) {

            if (!inputList[i].checked) {

                checked = false;

                break;

            }

        }

    }

    headerCheckBox.checked = checked;
    var chklist = checklist(objRef);
    if (chklist) {
        checkevent();
    }
    else {
        uncheckevent();
    }


}

function disableLink(link) {
    // 1. Add isDisabled class to parent span
    link.classList.add('isDisabled');
    // 2. Store href so we can add it later
    //link.setAttribute('data-href', link.href);
    // 3. Remove href
    //link.href = '';
    // 4. Set aria-disabled to 'true'
    link.setAttribute('aria-disabled', 'true');
}
function enableLink(link) {
    // 1. Remove 'isDisabled' class from parent span
    link.classList.remove('isDisabled');
    // 2. Set href
    //link.href = link.getAttribute('data-href');
    // 3. Remove 'aria-disabled', better than setting to false
    link.removeAttribute('aria-disabled');
}

$(document).ready(function () {
    document.body.addEventListener('click', function (event) {
        // filter out clicks on any other elements
        if (event.target.nodeName === 'A' && event.target.getAttribute('aria-disabled') === 'true') {
            event.preventDefault();
        }
    });

});

function isNumberKey(evt)
{
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57))
        return false;    
    return true;
}

var block = false;
var delaytimer;
function clearPostBack() {
    $get('__EVENTTARGET').value = $get('__EVENTARGUMENT').value = '';
    Sys.WebForms.PageRequestManager.getInstance().remove_endRequest(clearPostBack);
    block = false;
    // TODO: anything you want after __doPostBack
}

function myPostBack(eventTargetUniqueId, eventArgument) {
    if (block) return;
    block = true;
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(clearPostBack);
    __doPostBack(eventTargetUniqueId, eventArgument);
}

