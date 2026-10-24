Imports System

' Videos de YouTube seleccionados por caso. Se indexan por el mismo alias
' de la imagen del expediente para no duplicar identificadores en los datos.
Friend Module DatosVideos

    Private ReadOnly _videos As Dictionary(Of String, VideoExpediente) = CrearDiccionario()

    Friend Function Obtener(aliasCaso As String) As VideoExpediente
        If String.IsNullOrWhiteSpace(aliasCaso) Then Return Nothing
        Dim video As VideoExpediente = Nothing
        If _videos.TryGetValue(aliasCaso.Trim(), video) Then Return video
        Return Nothing
    End Function

    Friend Function UrlBusqueda(texto As String) As String
        Return "https://www.youtube.com/results?search_query=" & Uri.EscapeDataString(texto)
    End Function

    Private Function CrearDiccionario() As Dictionary(Of String, VideoExpediente)
        Dim videos As New Dictionary(Of String, VideoExpediente)(StringComparer.OrdinalIgnoreCase)

        videos.Add("palacio-de-justicia", V(
            "j8KHEjrR7aQ",
            "Historias Innecesarias: Toma del Palacio de Justicia en Colombia",
            "Historias Innecesarias", 1300000, "23:18"))

        videos.Add("gaitan", V(
            "zEXThGFk1dk",
            "Jorge Gaitán: El Genio Bogotano Que Cambió La Historia De Colombia",
            "La Nueva Enciclopedia", 508000, "40:29"))

        videos.Add("galan", V(
            "DZ67qbRtGek",
            "Asesinato al senador Dr. Luis Carlos Galán por orden del cartel de Medellín",
            "El Patrón fans", 2300000, "12:30"))

        videos.Add("bananeras", V(
            "2gkdNaA1m4k",
            "LA MASACRE DE LAS BANANERAS - EL DÍA QUE TODO CAMBIÓ EN COLOMBIA",
            "Un Clic Al Pasado", 574000, "35:48"))

        videos.Add("colmenares", V(
            "8fafJcf2R5o",
            "El Caso COLMENARES | El Tiempo que pasa es la verdad que huye",
            "Criminalista Nocturno", 1700000, "28:36"))

        videos.Add("garavito", V(
            "ccCwY5gkVRs",
            "LA HISTORIA REAL DE GARAVITO | Lo que nadie te ha contado de La Bestia",
            "El Rincón De Giorgio", 5400000, "32:18"))

        videos.Add("yuliana", V(
            "5hF8Pqj0gk0",
            "La HISTORIA COMPLETA de la NIÑA YULIANA SAMBONI",
            "Dinosaur vlogs", 2600000, "37:48"))

        videos.Add("natalia", V(
            "79cF9cScryE",
            "Era joven y hermosa, pero un monstruo se cruzó en su camino: Natalia Ponce",
            "Una Historia Real", 407000, "17:23"))

        videos.Add("andres-escobar", V(
            "o4JnvVT8VAk",
            "Cuando un futbolista fue asesinado por un autogol",
            "Mafia e Historia | Jonah", 6400000, "26:09"))

        videos.Add("jack-destripador", V(
            "Bx0o1SVE0uE",
            "JACK EL DESTRIPADOR - Los asesinatos de Whitechapel",
            "Canal del crimen", 965000, "1:34:42"))

        videos.Add("zodiaco", V(
            "_TDOD6VCYeQ",
            "¿Por qué alguien se vuelve un asesino? | Zodiac | Relato y Reflexiones",
            "Farid Dieck", 4900000, "32:04"))

        videos.Add("db-cooper", V(
            "D7Tn6fZSJUA",
            "El Mayor Misterio en la Historia del FBI - Caso D.B. Cooper",
            "Fusgo", 2700000, "27:18"))

        videos.Add("ramsey", V(
            "B6Gi1uKr15Y",
            "TODO sobre el MISTERIOSO caso de JONBENÉT RAMSEY",
            "Paulettee", 17900000, "26:57"))

        videos.Add("mccann", V(
            "E1gx2I-nof4",
            "TODO sobre el MISTERIOSO caso de MADELEINE MCCANN",
            "Paulettee", 10900000, "21:30"))

        videos.Add("golden-state", V(
            "F9BX7ODsBP4",
            "Cómo atraparon al asesino del Golden State",
            "Veritasium en español", 1000000, "26:22"))

        videos.Add("gilgo", V(
            "QmUzeS7seJ4",
            "Las sombras de Gilgo Beach | Crímenes Imperfectos",
            "Crimenes Imperfectos Expedientes X", 260000, "18:42"))

        videos.Add("petito", V(
            "GNxZrBcyDTQ",
            "TODO sobre el caso de Gabby Petito",
            "Paul Landó", 679000, "23:53"))

        videos.Add("delphi", V(
            "_Zei-g00s5Y",
            "Las fotos de Snapchat mostraban a un hombre en el fondo - Caso Abby y Libby",
            "Paul Landó", 1100000, "39:55"))

        videos.Add("dugard", V(
            "Eto-F7RHQR8",
            "La terrorífica historia del secuestro más largo de los Estados Unidos",
            "Pepe Misterio", 3400000, "25:13"))

        videos.Add("dahmer", V(
            "wPx44UNhXeM",
            "LA HISTORIA REAL DE JEFFREY DAHMER | Lo que nadie te ha contado del Caníbal de Milwaukee",
            "El Rincón De Giorgio", 9200000, "38:36"))

        Return videos
    End Function

    Private Function V(id As String, titulo As String, canal As String,
                       vistas As Long, duracion As String) As VideoExpediente
        Return New VideoExpediente With {
            .Id = id,
            .Titulo = titulo,
            .Canal = canal,
            .Vistas = vistas,
            .Duracion = duracion,
            .Idioma = "Español",
            .Proveedor = "YouTube"
        }
    End Function

End Module
