namespace LaMontanona.Components.Pages;

public static class Contenido
{
    public record Programa(string Icono, string Titulo, string Resumen, string Detalle, string Imagen, string Posicion, string[] Lineas);
    public static readonly string[] Logos =
{
        "/img/programas/01-bosque-biodiversidad.png",
        "/img/programas/02-restauracion-produccion.png",
        "/img/programas/03-gobernanza-hidrica.png",
        "/img/programas/04-turismo-desarrollo-local.png",
        "/img/programas/05-fortalecimiento-institucional.png"
    };

    public static readonly Programa[] Programas =

    {
        new(
            "M12 2L5 11h4l-3 6h12l-3-6h4L12 2zM12 17v5",
            "Protección y conservación del bosque y la biodiversidad",
            "Manejo forestal sostenible, restauración ecológica y protección de zonas de recarga hídrica en el territorio.",
            "Protección del bosque, reforestación y manejo responsable del territorio para conservar la biodiversidad y las zonas de recarga hídrica.",
            "/img/gigante-natural.jpg",
            "center",
            ["Protección del bosque y biodiversidad", "Reforestación y restauración ecológica", "Manejo responsable del territorio"]
        ),
        new(
            "M12 21V8M12 8c-4 0-6-3-6-6 4 0 6 2 6 6zm0 4c4 0 6-3 6-6-4 0-6 2-6 6z",
            "Restauración y producción sostenible",
            "Sistemas agropastoriles, agricultura sostenible y prácticas productivas amigables con el medio ambiente.",
            "Promoción de sistemas agropastoriles, agricultura sostenible y alternativas económicas compatibles con la conservación del territorio.",
            "/img/fuente-vida.jpg",
            "center",
            ["Sistemas agropastoriles", "Agricultura sostenible", "Alternativas productivas amigables con el ambiente"]
        ),
        new(
            "M12 3s6 7 6 11a6 6 0 0 1-12 0c0-4 6-11 6-11z",
            "Gobernanza para la gestión hídrica",
            "Fortalecimiento técnico, comunitario y administrativo para la gestión integral del agua en las microcuencas.",
            "Cuidado de fuentes, fortalecimiento de juntas de agua y acuerdos comunitarios para asegurar la gestión integral del recurso hídrico.",
            "/img/agua-el-salvador.jpg",
            "center",
            ["Cuidado de fuentes y microcuencas", "Fortalecimiento técnico y comunitario", "Acuerdos locales para la gestión hídrica"]
        ),
        new(
            "M8 3l4 8 5-5 5 15H2L8 3z",
            "Desarrollo económico local y turismo",
            "Impulso a emprendimientos rurales, cadenas de valor y turismo sostenible de naturaleza y montaña.",
            "Desarrollo de senderos, valoración de conocimientos locales y emprendimientos rurales que generan beneficios compartidos en el territorio.",
            "/img/turismo-sendero.jpg",
            "center",
            ["Emprendimientos rurales y cadenas de valor", "Turismo sostenible de naturaleza y montaña", "Beneficios económicos compartidos"]
        ),
        new(
            "M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10zM9 12l2 2 4-4",
            "Fortalecimiento institucional (SSAS)",
            "Implementación del Sistema de Salvaguarda Ambiental y Social, transparencia y capacidades organizativas.",
            "Implementación del Sistema de Salvaguarda Ambiental y Social (SSAS), políticas de protección, transparencia y fortalecimiento organizativo.",
            "/img/SRLAguayGobernanza.jpg",
            "center",
            ["Sistema de Salvaguarda Ambiental y Social (SSAS)", "Transparencia y rendición de cuentas", "Fortalecimiento organizativo y gobernanza"]
        )

    };
}