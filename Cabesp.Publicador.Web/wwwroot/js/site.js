// Write your JavaScript code.
App.setAssetsPath('/assets/');

App.blockUI({
    boxed: true,
    message: 'Carregando...'
});

$(window).load(function () {
    App.unblockUI();
});


$.ajaxSetup({
    global: true,
    error: function (xhr, status, err) {
        if (xhr.status === 401) { //or something like that
            location.reload();
        }
    }
});

jQuery(document).ready(Prestadores.init);