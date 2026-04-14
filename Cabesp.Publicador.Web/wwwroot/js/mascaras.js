(function ($) {
    "use strict";

    var definirAliasParaJqueryInputMask = function () {

        //https://github.com/RobinHerbots/Inputmask/wiki/Howto:-Effectively-using-the-data-inputmask-attribute
        // criar os alias do inputmask aqui
        Inputmask.extendAliases({
            'inteiro-esq': {
                alias: 'integer',
                rightAlign: false
            },
            'inteiro-dir': {
                alias: 'integer',
                rightAlign: true
            },
            'positivo-esq': {
                alias: 'integer',
                rightAlign: false,
                allowMinus: false
            },
            'positivo-dir': {
                alias: 'integer',
                rightAlign: true,
                allowMinus: false
            },
            'numero-dir': {
                rightAlign: true
            },
            'data10br': {    // TODO: necessario retestar
                alias: 'dd/mm/yyyy',
                placeholder: '_',
                insertMode: true,
                clearIncomplete: true
            },
            'hora24br': {
                alias: 'hh:mm',
                placeholder: '_',
                insertMode: true,
                clearIncomplete: true
            },
            'decimalbr': {
                alias: 'decimal',
                digitsOptional: true, // ?
                enforceDigitsOnBlur: true,
                groupSeparator: "",
                radixPoint: ',',
                digits: 1
            },
            'currencybr': {
                alias: 'decimalbr',
                allowMinus: false,
                digits: 2
            },
            'telefone9br': {
                mask: ["(99) 9999-9999", "(99) 99999-9999"],
                keepStatic: true,
                clearIncomplete: true
            },
            'cep': {
                mask: "99999-999",
                keepStatic: true,
                clearIncomplete: true
            },
            'cartao-ss': {
                mask: '999999999999',
                keepStatic: true,
                clearMaskOnLostFocus: true,
                clearIncomplete: true
            },
            'cpfcnpj': {
                mask: ['999.999.999-99', '99.999.999/9999-99'],
                keepStatic: true,
                clearMaskOnLostFocus: true,
                clearIncomplete: true
            }
        });
    };

    var init = function () {

        if (Inputmask) {
            definirAliasParaJqueryInputMask();
            $(":input").inputmask();
        }
    };

    return {
        init: init
    };

})(jQuery).init();
