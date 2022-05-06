const Loading = {
    hide: () => {
        $("#loading").fadeOut();
    },
    show: () => {
        $("#loading").fadeIn();
    },
    setText: (text) => {
        $("#spTextoProgreso").text(text);
    },
    resetText: () => {
        $("#spTextoProgreso").text("Procesando...");
    }
};