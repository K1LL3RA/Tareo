$(document).ready(function () {
    let toggle = $('#toggle-btn');
    //tamaño inicial
    toggle.on('click', (e)=> {
        e.preventDefault();
        toggle.toggleClass('active');
        $('.side-navbar').toggleClass('shrinked');
        $('.content-inner').toggleClass('active');
        //$(document).trigger('sidebarChanged');
        if ($(window).outerWidth() > 1199) {
            if ($('#toggle-btn').hasClass('active')) {
                $('.navbar-header .brand-small').hide();
                $('.navbar-header .brand-big').show();
            } else {
                $('.navbar-header .brand-small').show();
                $('.navbar-header .brand-big').hide();
            }
        }
        if ($(window).outerWidth() < 1199) {
            $('.navbar-header .brand-small').show();
        }
    });
    if ($(window).outerWidth() < 1199) {
        toggle.click();
    }
});