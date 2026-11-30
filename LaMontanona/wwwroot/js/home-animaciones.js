
window.iniciarAnimacionesHome = function () {
    const selectores = [
        ".portada-carrusel",
        ".portada-boton",
        ".glass#observatorio",
        ".atajos .atajo",
        ".stats .st",
        ".h2w",
        ".programas .pg",
        ".feat .ph",
        ".feat > div:last-child",
        ".noticias .nt",
        ".logos .lg",
        ".band .wrap"
    ];

    const elementos = document.querySelectorAll(selectores.join(","));

    // Configurar las animaciones
    elementos.forEach(elemento => {
        elemento.classList.add("home-reveal");

        if (elemento.matches(".glass#observatorio, .feat > div:last-child")) {
            elemento.classList.add("desde-derecha");
        }

        if (elemento.matches(".feat .ph")) {
            elemento.classList.add("desde-izquierda");
        }
    });

    // Si el navegador no admite IntersectionObserver,
    // mostrar todos los elementos normalmente.
    if (!("IntersectionObserver" in window)) {
        elementos.forEach(elemento => {
            elemento.classList.add("home-visible");
        });
        return;
    }

    const observador = new IntersectionObserver((entradas, observer) => {
        entradas.forEach(entrada => {
            if (entrada.isIntersecting) {
                entrada.target.classList.add("home-visible");
                observer.unobserve(entrada.target);
            }
        });
    }, {
        threshold: 0.12,
        rootMargin: "0px 0px -35px 0px"
    });

    elementos.forEach(elemento => {
        observador.observe(elemento);
    });
};
