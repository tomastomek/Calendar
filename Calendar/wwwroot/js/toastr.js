window.showToastr = {
    success: function (message, title) {
        toastr.success(message, title);
    },
    error: function (message, title) {
        toastr.info(message, title);
    }
};