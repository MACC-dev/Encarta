Friend Module DatosEncarta
    ' ------------------------------------------------------------------
    ' CONTENIDO DE EJEMPLO. Editable: solo reemplazar los textos.
    ' Cada caso sigue la estructura: Quien / Como / Cuando / Donde /
    ' Resumen / LineaTiempo / Impacto / Veredicto.
    ' Las imagenes se cargan desde Resources\Casos\caso-<alias>.jpg.
    ' Si un caso no tiene imagen, se genera un placeholder en runtime.
    '
    ' NOTA: varios casos pueden contener datos sensibles. Este es contenido
    ' ilustrativo de ejemplo; verifique las fuentes antes de un uso formal.
    ' ------------------------------------------------------------------

    Friend Function Nacionales() As List(Of CasoEnciclopedia)
        Dim lista As New List(Of CasoEnciclopedia)()
        lista.Add(CrearCaso(
            Titulo:="Masacre del Palacio de Justicia",
            Quien:="El M-19 fue el grupo que tomó el edificio; la retoma estuvo a cargo del Ejército y la Policía, y entre las víctimas hubo magistrados, trabajadores y guerrilleros.",
            Como:="Un comando de guerrilleros ingresó con explosivos por el sótano; el edificio fue incendiado y la retoma se hizo con armamento pesado, dejando la duda sobre lo ocurrido en el interior durante la noche.",
            Cuando:="La toma inició el 6 de noviembre de 1985 y la retoma militar terminó en la madrugada del 7 de noviembre de 1985.",
            Donde:="Palacio de Justicia de Bogotá, frente a la Plaza de Bolívar, en el centro de la capital colombiana.",
            Resumen:="El M-19 exigía someter a juicio político a la insurgencia. Tras horas de fuego, el saldo definitivo nunca se cerró: varios magistrados fueron asesinados y la suerte de trabajadores y guerrilleros quedó en la impunidad. La investigación fue obstruida durante años y las exhumaciones posteriores no han permitido identificar a todos los desaparecidos.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "6/11/1985", .Descripcion = "El M-19 toma el Palacio de Justicia."},
                New EventoLineaTiempo() With {.Fecha = "7/11/1985", .Descripcion = "Retoma militar; el edificio queda en cenizas y hay desaparecidos."},
                New EventoLineaTiempo() With {.Fecha = "1986-2008", .Descripcion = "Investigaciones obstruidas y archivos perdidos."},
                New EventoLineaTiempo() With {.Fecha = "2011", .Descripcion = "Exhumaciones en la sede de la Fiscalía."},
                New EventoLineaTiempo() With {.Fecha = "2021", .Descripcion = "La Comisión de la Verdad entrega informe sobre la masacre."}
            },
            Impacto:="El caso paralizó la justicia colombiana y se convirtió en símbolo nacional de la impunidad. Obligó a discutir la separación de poderes y el uso de la fuerza estatal, y cada aniversario reaviva los reclamos de verdad por los desaparecidos.",
            Veredicto:="Hasta la fecha no ha habido condenas por las desapariciones y la magnitud de la violencia. El caso sigue abierto y las víctimas exigen la identificación de todos los desaparecidos y la verdad sobre quiénes ordenaron la retoma.",
            imagenAlias:="palacio-de-justicia",
            estado:=EstadoCaso.Abierto,
            creditoImagen:="Palacio de Justicia de Colombia, Bogotá. Foto: Wikimedia Commons (CC BY-SA 4.0)"))

        lista.Add(CrearCaso(
            Titulo:="Asesinato de Jorge Eliécer Gaitán",
            Quien:="La ejecución fue cometida por Juan Roa Sierra, pero los autores intelectuales nunca fueron identificados.",
            Como:="Gaitán fue abatido a tiros a la salida de su despacho; el presunto agresor fue linchado por la multitud, lo que impidió que declarara.",
            Cuando:="Ocurrió el 9 de abril de 1948, pocas horas antes del inicio del 'Bogotazo'.",
            Donde:="Centro de Bogotá, en los alrededores de donde Gaitán tenía su oficina.",
            Resumen:="El caudillo liberal murió en el momento en que era el candidato con mayor respaldo popular. Su asesinato desató la insurrección popular conocida como el Bogotazo, que dejó miles de muertos y dio origen a la etapa llamada 'La Violencia'. La muerte del líder ha sido objeto de decenas de teorías conspirativas.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "9/04/1948", .Descripcion = "Asesinato de Gaitán en Bogotá."},
                New EventoLineaTiempo() With {.Fecha = "9-10/04/1948", .Descripcion = "El Bogotazo: incendios, saqueos y cientos de muertos."},
                New EventoLineaTiempo() With {.Fecha = "1948-1958", .Descripcion = "La Violencia bipartidista se extiende por el país."},
                New EventoLineaTiempo() With {.Fecha = "1970-2000", .Descripcion = "Hipótesis sobre conspiraciones internas y externas, nunca probadas."}
            },
            Impacto:="El magnicidio marcó el final de la República Liberal, dio paso a décadas de violencia política y sigue siendo el mayor enigma histórico judicial del país. Cambió la percepción de la democracia y dejó un vacío de liderazgo imposible de llenar.",
            Veredicto:="No existe sentencia porque el ejecutor murió linchado y no se estableció judicialmente la autoría intelectual. Se han señalado conspiraciones, pero ninguna llegó a los estrados: el caso permanece jurídicamente inconcluso.",
            imagenAlias:="gaitan",
            estado:=EstadoCaso.SinResolver,
            creditoImagen:="Retrato de Jorge Eliécer Gaitán. Wikimedia Commons (dominio público)"))

        lista.Add(CrearCaso(
            Titulo:="Asesinato de Luis Carlos Galán",
            Quien:="Fue abatido por sicarios del narcotráfico; se condenó a varios autores materiales, mientras la autoría intelectual quedó en la impunidad.",
            Como:="Galán fue alcanzado por ráfagas de arma de fuego cuando subía al estrado de un mitin político, en medio de una gran multitud.",
            Cuando:="El atentado ocurrió el 18 de agosto de 1989.",
            Donde:="Plaza principal de Soacha, Cundinamarca, donde Galán realizaba su cierre de campaña.",
            Resumen:="Galán había convertido la lucha contra los carteles en su principal bandera. Su asesinato, atribuido al cartel de Medellín, eliminó al candidato más serio a la presidencia y desató una ola de violencia contra periodistas, jueces y políticos. La investigación avanzó contra los autores materiales pero no contra quien pagó y ordenó.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "18/08/1989", .Descripcion = "Ataque contra Galán en Soacha."},
                New EventoLineaTiempo() With {.Fecha = "1989-1990", .Descripcion = "Capturas de sicarios y miembros del Bloque de Búsqueda."},
                New EventoLineaTiempo() With {.Fecha = "1994-2010", .Descripcion = "Procesos y condenas contra autores materiales."},
                New EventoLineaTiempo() With {.Fecha = "2019", .Descripcion = "Nuevas pruebas piden reabrir el frente intelectual."}
            },
            Impacto:="El magnicidio consolidó la política de extradición y la confrontación abierta del Estado contra el narcotráfico. También evidenció los límites de la justicia frente a quienes financiaban el crimen desde el poder, marcando la agenda de seguridad del país.",
            Veredicto:="Varios sicarios e intermediarios fueron condenados, entre ellos el exsenador Vicente Guerrero Mejía. La supuesta autoría intelectual de la orden no fue judicializada y el caso es citado como ejemplo de justicia parcial.",
            imagenAlias:="galan",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Luis Carlos Galán. Foto: Iván Marulanda / Wikimedia Commons, CC BY 2.0."))

        lista.Add(CrearCaso(
            Titulo:="La Masacre de las Bananeras",
            Quien:="El Ejército colombiano, bajo el mando del general Carlos Cortés Vargas, reprimió a trabajadores de la United Fruit Company.",
            Como:="Los militares abrieron fuego contra una multitud de huelguistas reunidos cerca de la troja y el ferrocarril; muchos cuerpos habrían sido lanzados al mar.",
            Cuando:="La masacre ocurrió el 6 de diciembre de 1928, durante una huelga iniciada semanas antes.",
            Donde:="Zona bananera de Ciénaga, en el departamento del Magdalena.",
            Resumen:="Miles de trabajadores exigían mejores salarios y condiciones laborales. La empresa presionó al gobierno y el Ejército justificó la represión 'en defensa del orden'. Las cifras oficiales hablaron de pocos muertos, pero testimonios y la tradición oral elevan la cifra a cientos, incluidos muertos en el ferrocarril.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "Nov-1928", .Descripcion = "Estalla la huelga bananera."},
                New EventoLineaTiempo() With {.Fecha = "6/12/1928", .Descripcion = "El Ejército abre fuego contra los huelguistas."},
                New EventoLineaTiempo() With {.Fecha = "1929", .Descripcion = "La comisión del Congreso investiga sin resultados penales."},
                New EventoLineaTiempo() With {.Fecha = "2021", .Descripcion = "Se ordenan exhumaciones para identificar víctimas."}
            },
            Impacto:="La masacre marcó la historia laboral latinoamericana y fue inmortalizada por Gabriel García Márquez en 'Cien años de soledad'. Inspiró reformas laborales y reivindicaciones sindicales, aunque el esclarecimiento de los hechos siguió pendiente y la memoria reclama justicia.",
            Veredicto:="Ningún militar ni directivo fue condenado. El caso quedó en el archivo de la impunidad y solo ha sido reabierto mediante iniciativas de memoria histórica y exhumaciones, sin responsables penales a la fecha.",
            imagenAlias:="bananeras",
            estado:=EstadoCaso.Archivado,
            creditoImagen:="Fotografía histórica de la masacre de las bananeras (1928). Wikimedia Commons, dominio público."))

        lista.Add(CrearCaso(
            Titulo:="Desaparición de los niños de la 'Casa de Ganieves'",
            Quien:="Tres hermanos desaparecieron en un sector donde operaba una red de explotación infantil conocida como 'los Ganieves'.",
            Como:="Los menores desaparecieron cuando jugaban en un lote y se les perdió el rastro; testimonios señalan que la red contaba con connivencia local.",
            Cuando:="La desaparición ocurrió el 24 de agosto de 1996.",
            Donde:="Barrio Puente Aranda, en el occidente de Bogotá.",
            Resumen:="La madre buscó a sus hijos durante décadas, siendo reconocida nacional e internacionalmente. La investigación señaló a una red de explotación con conexiones policiales y distritales, pero las pruebas no alcanzaron para condenar a nadie. El expediente se reabrió varias veces sin resultados y la madre murió sin conocer el paradero.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "24/08/1996", .Descripcion = "Desaparición de los tres hermanos."},
                New EventoLineaTiempo() With {.Fecha = "1996-2000", .Descripcion = "Investigación apunta a la red Ganieves."},
                New EventoLineaTiempo() With {.Fecha = "2010", .Descripcion = "Fallece la madre sin conocer el paradero."},
                New EventoLineaTiempo() With {.Fecha = "2015-2020", .Descripcion = "Reactivaciones parciales del expediente."}
            },
            Impacto:="La lucha de la familia visibilizó la desaparición forzada de menores y la explotación infantil en Colombia, impulsando pedidos de organismos internacionales y recordando que la desaparición no solo afecta a adultos por motivos políticos.",
            Veredicto:="No hay condenas y el caso permanece abierto. La ONU lo cita como ejemplo de las dificultades de las víctimas para acceder a la verdad y la justicia.",
            imagenAlias:="ganieves",
            estado:=EstadoCaso.Abierto,
            creditoImagen:="Mapa de Puente Aranda, Bogotá. Louise Wolff / Wikimedia Commons, dominio público."))

        lista.Add(CrearCaso(
            Titulo:="Caso Colmenares",
            Quien:="Luis Andrés Colmenares murió durante una celebración de disfraces; la investigación señaló a Laura Moreno y Carlos Cárdenas, quienes fueron absueltos.",
            Como:="El joven desapareció en el Parque El Virrey y fue hallado horas después en un caño; las hipótesis de accidente y de homicidio convivieron durante todo el proceso.",
            Cuando:="Los hechos ocurrieron la madrugada del 1 de noviembre de 2010.",
            Donde:="Parque El Virrey, en el norte de Bogotá.",
            Resumen:="Luis Andrés asistió a una fiesta de Halloween junto a compañeros de la universidad. Según la versión de sus amigos, salió al parque y no regresó; su cuerpo fue encontrado en un caño aledaño. La Fiscalía sostuvo la tesis de homicidio y acusó a Laura Moreno y Carlos Cárdenas, pero el juicio terminó con la absolución de ambos.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "31/10/2010", .Descripcion = "Luis Andrés acude a la fiesta de disfraces."},
                New EventoLineaTiempo() With {.Fecha = "1/11/2010", .Descripcion = "Hallan su cuerpo en un caño del parque."},
                New EventoLineaTiempo() With {.Fecha = "2011-2013", .Descripcion = "La Fiscalía acusa formalmente a Moreno y Cárdenas."},
                New EventoLineaTiempo() With {.Fecha = "2017", .Descripcion = "Absolución de los acusados; el caso llega a instancias superiores."}
            },
            Impacto:="El caso se volvió un fenómeno mediático nacional: la discusión entre la tesis de homicidio y la de accidente dividió a la opinión pública y puso en duda el manejo de la prueba en el proceso penal colombiano.",
            Veredicto:="Laura Moreno y Carlos Cárdenas fueron absueltos por el tribunal. La familia de Colmenares sigue reclamando la reapertura o revisión del expediente, que permanece judicialmente cerrado en su parte penal.",
            imagenAlias:="colmenares",
            estado:=EstadoCaso.Archivado,
            creditoImagen:="Canal del Virrey y placa en memoria de Luis Andrés Colmenares. Foto: Felipe Restrepo Acosta / Wikimedia Commons, CC BY-SA 4.0."))

        lista.Add(CrearCaso(
            Titulo:="Caso Luis Alfredo Garavito",
            Quien:="Luis Alfredo Garavito, reconocido como el mayor asesino serial de menores registrado en Colombia, fue el responsable confeso.",
            Como:="Garavito abordaba a niños y adolescentes en zonas rurales y los atacaba tras ganarse su confianza, dejando los cuerpos en puntos apartados.",
            Cuando:="Confesó los hechos en 1999; se calcula que la actividad criminal se extendió durante los años 90.",
            Donde:="Regiones de Colombia, principalmente áreas rurales en varios departamentos.",
            Resumen:="El caso salió a la luz cuando se hallaron restos de varios menores y la investigación condujo a la captura de Garavito. Tras su confesión, se le imputaron más de un centenar de homicidios de niños y adolescentes. Su historia conmocionó al país y expuso fallas en los sistemas de protección de la infancia y en la alerta temprana de desapariciones.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "1990-1999", .Descripcion = "Periodo en que se cometieron los crímenes."},
                New EventoLineaTiempo() With {.Fecha = "Oct-1999", .Descripcion = "Captura de Garavito."},
                New EventoLineaTiempo() With {.Fecha = "2000", .Descripcion = "En 2000 es condenado."},
                New EventoLineaTiempo() With {.Fecha = "2023", .Descripcion = "Fallece en prisión."}
            },
            Impacto:="El caso impulsó discusiones sobre la protección de la niñez, la persecución de los delitos contra menores y la necesidad de perfiles criminales en la policía. También dejó la advertencia sobre los vacíos de información de desapariciones infantiles.",
            Veredicto:="Garavito fue condenado y permaneció preso hasta su muerte en 2023. El Estado mantuvo la investigación durante años para tratar de vincular otros casos no confesados, aunque buena parte de las víctimas adicionales quedaron sin plena identificación.",
            imagenAlias:="garavito",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Mapa de relieve de Colombia. Milenioscuro y Alexrk2 / Wikimedia Commons, CC BY-SA 3.0."))

        lista.Add(CrearCaso(
            Titulo:="Caso Yuliana Samboní",
            Quien:="Yuliana Samboní, de 7 años, fue víctima de homicidio; el condenado fue el arquitecto Rafael Uribe Noguera.",
            Como:="La menor desapareció en el norte de Bogotá y su cuerpo apareció en una residencia; el proceso estableció que fue llevada a la vivienda por el acusado.",
            Cuando:="Los hechos ocurrieron el 4 de diciembre de 2016.",
            Donde:="Residencia del norte de Bogotá, localidad de Usaquén.",
            Resumen:="La desaparición de Yuliana, que salió a pedir dinero o a comprar en el barrio, disparó una búsqueda inmediata. Su cuerpo fue hallado en el apartamento de Rafael Uribe Noguera, quien fue capturado ese mismo día. El proceso judicial fue rápido y el caso generó una ola de indignación nacional por la violencia contra la niñez.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "4/12/2016", .Descripcion = "Desaparición y hallazgo del cuerpo; captura del acusado."},
                New EventoLineaTiempo() With {.Fecha = "2017", .Descripcion = "Condena en primera instancia."},
                New EventoLineaTiempo() With {.Fecha = "2018", .Descripcion = "Confirmación de la condena por el tribunal superior."}
            },
            Impacto:="El caso conmocionó a Colombia y abrió debates sobre los agresores conocidos, el maltrato contra la infancia y la necesidad de endurecer las penas por delitos contra menores. El nombre de la víctima se convirtió en símbolo de lucha contra la violencia infantil.",
            Veredicto:="Rafael Uribe Noguera fue condenado y su sentencia fue confirmada en instancias superiores. El caso cerró con una decisión judicial firme, aunque dejó profundas preguntas sobre la prevención de estos delitos.",
            imagenAlias:="yuliana",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Plaza de Usaquén, Bogotá. Foto: Felipe Restrepo Acosta / Wikimedia Commons, CC BY-SA 4.0."))

        lista.Add(CrearCaso(
            Titulo:="Caso Michelle Simanca",
            Quien:="Michelle Simanca Parra, de 26 años, fue víctima de homicidio; el principal acusado fue su expareja.",
            Como:="La joven apareció sin vida en su vivienda en el sur de Barranquilla tras denunciar anteriores episodios de violencia de género.",
            Cuando:="El homicidio ocurrió el 26 de noviembre de 2020.",
            Donde:="Barrio del sur de Barranquilla, Atlántico.",
            Resumen:="Michelle había denunciado a su expareja por violencia y había manifestado temor por su vida. Su muerte, ocurrida dentro de su propia casa, generó una movilización nacional que reclamó atención a las alertas de feminicidio. La investigación vinculó al expareja, quien fue capturado y procesado por feminicidio.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "2020", .Descripcion = "Denuncias previas de violencia por parte de la víctima."},
                New EventoLineaTiempo() With {.Fecha = "26/11/2020", .Descripcion = "Hallazgo del cuerpo en su vivienda."},
                New EventoLineaTiempo() With {.Fecha = "2021", .Descripcion = "Captura y judicialización del acusado."}
            },
            Impacto:="El caso Michelle Simanca se convirtió en emblema de los feminicidios en Colombia y de las fallas en la respuesta estatal frente a las denuncias de violencia de género. Su nombre fue usado en jornadas de sensibilización y pedidos de reforma a las rutas de atención.",
            Veredicto:="La expareja fue capturada y procesada por feminicidio agravado. La causa avanzó con condena en contra del acusado, y el caso quedó como referencia en la lucha contra la violencia hacia la mujer.",
            imagenAlias:="michelle",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Puerto Mocho, Barranquilla. Foto: Jair Varela / Wikimedia Commons, CC BY-SA 2.0."))

        lista.Add(CrearCaso(
            Titulo:="Caso Natalia Ponce de León",
            Quien:="Natalia Ponce de León fue víctima de un ataque con ácido; el agresor fue su vecino Jonathan Vega, condenado.",
            Como:="Mientras Natalia tocaba el timbre de su casa, un hombre le lanzó un litro de ácido sulfúrico sobre el rostro, causándole graves quemaduras.",
            Cuando:="El ataque ocurrió el 27 de marzo de 2014.",
            Donde:="Localidad de Usaquén, en Bogotá.",
            Resumen:="El ataque fue planeado contra una joven que no tenía una relación previa con el agresor, quien la atacó de manera sorpresiva en la puerta de su vivienda. Natalia sobrevivió tras extensas cirugías reconstructivas y se convirtió en activista. El caso puso en el centro el delito de ataques con agentes químicos.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "27/03/2014", .Descripcion = "Ataque con ácido en Bogotá."},
                New EventoLineaTiempo() With {.Fecha = "2014", .Descripcion = "Captura del agresor."},
                New EventoLineaTiempo() With {.Fecha = "2016", .Descripcion = "Condena contra Jonathan Vega."},
                New EventoLineaTiempo() With {.Fecha = "2019", .Descripcion = "Natalia continúa su labor como vocera de las víctimas."}
            },
            Impacto:="El caso llevó a endurecer las penas para el delito de violencia con agentes químicos y a crear rutas de atención a las víctimas. Natalia Ponce de León se volvió un símbolo de resiliencia y promovió la ley que lleva su nombre.",
            Veredicto:="Jonathan Vega fue condenado por el delito de violencia con agentes químicos. Natalia sobrevivió y la sentencia se convirtió en referente del endurecimiento penal para estos ataques.",
            imagenAlias:="natalia",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Natalia Ponce de León en un evento del Departamento de Estado de EE. UU. Foto: U.S. Department of State, dominio público."))

        lista.Add(CrearCaso(
            Titulo:="Asesinato de Andrés Escobar",
            Quien:="Andrés Escobar Saldarriaga, defensa de la selección Colombia, fue asesinado a tiros; el autor material fue Humberto Muñoz Castro.",
            Como:="El futbolista fue atacado a la salida de una discoteca en Medellín, pocos días después de la eliminación de Colombia del Mundial de Estados Unidos 1994.",
            Cuando:="El homicidio ocurrió el 2 de julio de 1994, diez días después del autogol frente a Estados Unidos.",
            Donde:="Medellín, Antioquia, en inmediaciones de un establecimiento nocturno.",
            Resumen:="Andrés Escobar era uno de los defensas más reconocidos del fútbol colombiano. Su autogol en el partido contra Estados Unidos quedó ligado a la eliminación del equipo en el Mundial de 1994 y lo puso en el centro de la polémica. Pocos días después fue abordado y asesinado a tiros en Medellín. El crimen conmocionó al país y dejó al descubierto la violencia y las apuestas que rodeaban al fútbol de la época.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "13/03/1967", .Descripcion = "Nace Andrés Escobar en Medellín."},
                New EventoLineaTiempo() With {.Fecha = "22/06/1994", .Descripcion = "Su autogol queda ligado a la eliminación de Colombia en el Mundial."},
                New EventoLineaTiempo() With {.Fecha = "2/07/1994", .Descripcion = "Es asesinado a tiros en Medellín."},
                New EventoLineaTiempo() With {.Fecha = "1995", .Descripcion = "Humberto Muñoz Castro es condenado por el homicidio."},
                New EventoLineaTiempo() With {.Fecha = "2005", .Descripcion = "El condenado queda en libertad por buena conducta."}
            },
            Impacto:="El asesinato de Andrés Escobar se convirtió en símbolo de la violencia que rodeó al fútbol colombiano en los años noventa. Impulsó debates sobre las apuestas, las amenazas a deportistas y la relación entre el crimen organizado y el deporte, y su memoria sigue presente en homenajes y en la cultura futbolística del país.",
            Veredicto:="Humberto Muñoz Castro fue capturado, procesado y condenado a 43 años de prisión por el homicidio. Fue liberado en 2005 tras cumplir alrededor de once años de la pena, y el caso quedó como uno de los episodios más recordados de la historia del fútbol colombiano.",
            imagenAlias:="andres-escobar",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Estadio Atanasio Girardot, Medellín. Foto: Oo. Denis .oO / Wikimedia Commons, CC BY 4.0."))

        Return lista
    End Function

    Friend Function Internacionales() As List(Of CasoEnciclopedia)
        Dim lista As New List(Of CasoEnciclopedia)()
        lista.Add(CrearCaso(
            Titulo:="Jack el Destripador",
            Quien:="Un asesino en serie nunca identificado; decenas de sospechosos fueron estudiados sin condena.",
            Como:="Sus víctimas eran mujeres en situación de pobreza y fueron atacadas con cortes de garganta y mutilaciones posteriores al deceso.",
            Cuando:="Los crímenes ocurrieron entre agosto y noviembre de 1888.",
            Donde:="Distrito de Whitechapel, en el este de Londres, Reino Unido.",
            Resumen:="Cinco crímenes oficiales se atribuyeron al 'Destripador', aunque hubo otras víctimas posibles. La policía recibió cartas supuestamente firmadas por el asesino que se burlaban de la investigación. El caso generó una cobertura mediática sin precedentes y múltiples hipótesis: médicos, carniceros e incluso miembros de la nobleza.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "31/08/1888", .Descripcion = "Primera víctima oficial: Mary Ann Nichols."},
                New EventoLineaTiempo() With {.Fecha = "30/09/1888", .Descripcion = "Crímenes dobles de Berner Street y Mitre Square."},
                New EventoLineaTiempo() With {.Fecha = "9/11/1888", .Descripcion = "Última víctima: Mary Jane Kelly."},
                New EventoLineaTiempo() With {.Fecha = "2014-2025", .Descripcion = "Análisis genéticos apuntan a Aaron Kosminski sin consenso final."}
            },
            Impacto:="Se considera el primer caso mediático de la historia criminal y ayudó a fundar la criminología moderna y la idea del perfilador. Reconfiguró el debate periodístico sobre el crimen y la pobreza en las grandes ciudades.",
            Veredicto:="Nadie fue acusado ni condenado. Las recientes pruebas de ADN sugieren al barbero Aaron Kosminski, pero la conclusión no es unánime y el caso sigue abierto en la memoria popular.",
            imagenAlias:="jack-destripador",
            estado:=EstadoCaso.SinResolver,
            creditoImagen:="Mapa de Whitechapel (1894) y ubicación de los crímenes. Wikimedia Commons (dominio público)"))

        lista.Add(CrearCaso(
            Titulo:="El Asesino del Zodiaco",
            Quien:="Un asesino que firmaba como 'El Zodiaco'; nunca fue capturado ni identificado con certeza.",
            Como:="Atacaba a parejas en zonas solitarias y después enviaba cartas cifradas a la prensa presumiendo sus crímenes.",
            Cuando:="Los homicidios confirmados ocurrieron entre diciembre de 1968 y octubre de 1969.",
            Donde:="Norte de California, con crímenes en Vallejo, Napa y San Francisco, Estados Unidos.",
            Resumen:="El Zodiaco mató al menos a cinco personas e hirió a otras, en su mayoría jóvenes. Retó a la policía con cartas y códigos criptográficos para desafiar y ridiculizar. Uno de sus códigos, el Z340, estuvo sin resolver más de 50 años.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "20/12/1968", .Descripcion = "Primer ataque confirmado en Lake Herman."},
                New EventoLineaTiempo() With {.Fecha = "4/07/1969", .Descripcion = "Atentado en Blue Rock Springs."},
                New EventoLineaTiempo() With {.Fecha = "1969", .Descripcion = "Cartas con el sello del Zodiaco a los diarios."},
                New EventoLineaTiempo() With {.Fecha = "12/2020", .Descripcion = "Descifrado del código Z340."}
            },
            Impacto:="Su caso definió la leyenda del asesino en serie en la cultura popular estadounidense y dejó una huella en la policía y la criptografía. Las cartas impulsaron la cooperación entre departamentos y dieron origen a múltiples películas.",
            Veredicto:="No hay condena: el expediente sigue abierto en varios condados y la identidad oficial del asesino no se ha confirmado, pese a investigaciones genéticas y reportajes recientes.",
            imagenAlias:="zodiaco",
            estado:=EstadoCaso.SinResolver,
            creditoImagen:="Cartel policial de San Francisco (1969). Wikimedia Commons (dominio público)"))

        lista.Add(CrearCaso(
            Titulo:="El caso D. B. Cooper",
            Quien:="Un desconocido que se identificó como 'Dan Cooper'; su verdadera identidad jamás se estableció.",
            Como:="Amenazó con una bomba, exigió 200.000 dólares y cuatro paracaídas, liberó a los rehenes y saltó desde el avión en pleno vuelo.",
            Cuando:="El secuestro ocurrió el 24 de noviembre de 1971.",
            Donde:="Vuelo entre Portland y Seattle; el salto se realizó sobre el suroeste del estado de Washington.",
            Resumen:="Cooper embarcó con un supuesto explosivo, negoció el rescate y, al despegar hacia Reno, se lanzó con el dinero. Pese a una búsqueda federal masiva, no se encontró su cuerpo ni el dinero completo; solo apareció en 1980 una parte del botín.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "24/11/1971", .Descripcion = "Secuestro y salto de D.B. Cooper."},
                New EventoLineaTiempo() With {.Fecha = "1980", .Descripcion = "Hallazgo de parte del rescate en el río Columbia."},
                New EventoLineaTiempo() With {.Fecha = "2007-2010", .Descripcion = "Nuevos sospechosos estudiados sin pruebas definitivas."},
                New EventoLineaTiempo() With {.Fecha = "2016", .Descripcion = "El FBI suspende la investigación activa."}
            },
            Impacto:="El caso cambió la seguridad aerocomercial: detección de pasajeros, revisión de equipaje y protocolos de respuesta a secuestros aéreos en EE. UU. También se volvió mito cultural estadounidense.",
            Veredicto:="Sin detenidos ni condenados. La investigación federal se dio por cerrada en 2016 por falta de avances, aunque el misterio de la identidad y su supervivencia sigue abierto.",
            imagenAlias:="db-cooper",
            estado:=EstadoCaso.SinResolver,
            creditoImagen:="Retrato compuesto del FBI (dominio público, gobierno de EE. UU.)"))

        lista.Add(CrearCaso(
            Titulo:="El caso JonBenét Ramsey",
            Quien:="La víctima fue JonBenét Ramsey, de seis años; el ADN de una persona desconocida es la principal pista sin identificar, y los padres fueron exonerados.",
            Como:="Fue hallada sin vida en el sótano de su casa con una nota de rescate y señales de asfixia; la escena fue contaminada desde el inicio.",
            Cuando:="El hallazgo ocurrió el 26 de diciembre de 1996.",
            Donde:="Boulder, Colorado, Estados Unidos, en la residencia de la familia.",
            Resumen:="Sus padres reportaron un secuestro la madrugada siguiente a Navidad, pero horas después el padre encontró el cuerpo en casa. La investigación sufrió graves errores de cadena de custodia. El caso se volvió mediático por los concursos infantiles de belleza y las teorías conspirativas.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "25/12/1996", .Descripcion = "Última noche en que se la vio con vida."},
                New EventoLineaTiempo() With {.Fecha = "26/12/1996", .Descripcion = "Hallazgo del cuerpo y denuncia de secuestro."},
                New EventoLineaTiempo() With {.Fecha = "2008", .Descripcion = "El ADN exculpa a los padres."},
                New EventoLineaTiempo() With {.Fecha = "2022-2024", .Descripcion = "Secuenciación genética sin resultados concluyentes."}
            },
            Impacto:="El caso transformó la cobertura mediática de crímenes infantiles y llevó a cuestionar la contaminación de escenas del crimen. Además, fue pionero en usar los concursos de belleza como ventana a un debate social en EE. UU.",
            Veredicto:="No hay imputados ni condenados. La persona del ADN no ha sido identificada y el caso permanece oficialmente sin resolver en el archivo de Boulder.",
            imagenAlias:="ramsey",
            estado:=EstadoCaso.SinResolver,
            creditoImagen:="Flatirons de Boulder, Colorado. Foto: Jesse Varner / Wikimedia Commons, CC BY-SA 2.5."))

        lista.Add(CrearCaso(
            Titulo:="La desaparición de Madeleine McCann",
            Quien:="Madeleine McCann, de tres años; se identificó a un ciudadano alemán como sospechoso sin cargos formales.",
            Como:="Desapareció de un apartamento del complejo turístico mientras sus padres cenaban en las cercanías.",
            Cuando:="La desaparición ocurrió la noche del 3 de mayo de 2007.",
            Donde:="Praia da Luz, en el Algarve, al sur de Portugal.",
            Resumen:="Los padres dejaron dormidos a sus tres hijos y al volver la encontraron desaparecida. La investigación portuguesa inicialmente trató a los padres como sospechosos y luego los exculpó. Hubo cientos de pistas y avistamientos sin confirmar en varios países, y en 2020 se identificó a un alemán con antecedentes; sin embargo, no se presentaron cargos por falta de pruebas.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "3/05/2007", .Descripcion = "Desaparición en Praia da Luz."},
                New EventoLineaTiempo() With {.Fecha = "2007-2008", .Descripcion = "Los padres quedan exculpados."},
                New EventoLineaTiempo() With {.Fecha = "2011", .Descripcion = "Scotland Yard abre la Operation Grange."},
                New EventoLineaTiempo() With {.Fecha = "2020", .Descripcion = "Un sospechoso alemán es señalado sin cargos."}
            },
            Impacto:="El caso se convirtió en el de mayor cobertura internacional de su década y movilizó la cooperación policial europea. Influyó en protocolos de seguridad en complejos turísticos y en el tratamiento mediático de las desapariciones infantiles.",
            Veredicto:="Sin condenas ni cargo formal. La investigación sigue abierta, los padres mantienen viva la esperanza y el caso representa el paradigma de la desaparición infantil no resuelta.",
            imagenAlias:="mccann",
            estado:=EstadoCaso.Abierto,
            creditoImagen:="Ocean Club, Praia da Luz, Portugal. Foto: Koshelyev / Wikimedia Commons, CC BY-SA 3.0."))

        lista.Add(CrearCaso(
            Titulo:="El asesino del Golden State",
            Quien:="Joseph James DeAngelo fue identificado mediante ADN genealógico y confesó ser el 'Golden State Killer'.",
            Como:="Durante años cometió crímenes en cadena: violaciones, asaltos y homicidios en distintos condados de California, siempre sin ser capturado.",
            Cuando:="La actividad delictiva se registró entre 1974 y 1986.",
            Donde:="California, Estados Unidos, en zonas como Sacramento, Contra Costa y el sur del estado.",
            Resumen:="El sospechoso operó durante más de una década con denuncias dispersas en varios departamentos, lo que retrasó su identificación. Décadas después, el análisis de ADN de familiares permitió acotar la búsqueda y capturar a DeAngelo en 2018, cuando ya era un hombre mayor que vivía en la zona.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "1974-1986", .Descripcion = "Serie de crímenes en California."},
                New EventoLineaTiempo() With {.Fecha = "2001", .Descripcion = "El ADN vincula los distintos casos."},
                New EventoLineaTiempo() With {.Fecha = "24/04/2018", .Descripcion = "Captura de Joseph James DeAngelo."},
                New EventoLineaTiempo() With {.Fecha = "2020", .Descripcion = "Confesión y sentencia por los hechos."}
            },
            Impacto:="El caso demostró la capacidad de la genealogía genética para resolver crímenes fríos y cambió el paradigma de las investigaciones de casos no resueltos en Estados Unidos.",
            Veredicto:="DeAngelo fue condenado y sentenciado a cadena perpetua sin posibilidad de libertad condicional, cerrando judicialmente la mayoría de los cargos por los crímenes conocidos.",
            imagenAlias:="golden-state",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Sacramento, California. Foto: Quintin Soloviev / Wikimedia Commons, CC BY 4.0."))

        lista.Add(CrearCaso(
            Titulo:="Los crímenes de Gilgo Beach",
            Quien:="Rex Heuermann fue acusado de los homicidios de varias mujeres en la zona de Gilgo Beach, Long Island.",
            Como:="Las víctimas fueron halladas en un tramo de la costa; la investigación usó datos de telefonía y ADN para vincular al acusado años después.",
            Cuando:="Los restos fueron apareciendo a partir de diciembre de 2010.",
            Donde:="Gilgo Beach, en Long Island, Nueva York, Estados Unidos.",
            Resumen:="Entre 2010 y 2011 se hallaron restos de varias mujeres en la misma franja costera, un caso conocido como 'Gilgo Four'. Durante años la investigación sufrió retrasos y críticas. En 2023, la policía identificó como sospechoso a un arquitecto de la zona y lo vinculó mediante seguimiento de vehículos, teléfonos y ADN.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "12/2010", .Descripcion = "Primeros restos hallados en Gilgo Beach."},
                New EventoLineaTiempo() With {.Fecha = "2011", .Descripcion = "Aparecen restos de varias mujeres en la zona."},
                New EventoLineaTiempo() With {.Fecha = "13/07/2023", .Descripcion = "Detención de Rex Heuermann."},
                New EventoLineaTiempo() With {.Fecha = "2024", .Descripcion = "El acusado enfrenta cargos por múltiples homicidios."}
            },
            Impacto:="El caso reavivó el debate sobre la atención a víctimas de violencia sexual y de trabajadoras sexuales, además de exponer los límites de las investigaciones que tardaron años en avanzar.",
            Veredicto:="Rex Heuermann fue detenido y acusado formalmente por varios de los homicidios. El proceso judicial sigue en curso a la fecha de esta edición.",
            imagenAlias:="gilgo",
            estado:=EstadoCaso.Abierto,
            creditoImagen:="Gilgo Beach, Long Island. Foto: Sebastien Rigault / Wikimedia Commons, CC BY-SA 2.0."))

        lista.Add(CrearCaso(
            Titulo:="El caso Gabby Petito",
            Quien:="Gabby Petito desapareció durante un viaje por carretera con su pareja Brian Laundrie; la investigación la convirtió en un caso mediático mundial.",
            Como:="La joven dejó de enviar mensajes durante el viaje; su vehículo fue hallado sin ella y su cuerpo apareció días después en un parque de Wyoming.",
            Cuando:="La desaparición se reportó en septiembre de 2021.",
            Donde:="Estados Unidos: el viaje recorrió varios estados y el cuerpo fue encontrado en el parque nacional Grand Teton, Wyoming.",
            Resumen:="Gabby y Brian viajaban en una furgoneta documentando su ruta. Tras una discusión en Utah, la pareja siguió el viaje; luego Gabby dejó de comunicarse y Brian regresó solo a Florida. La falta de cooperación inicial del joven y el hallazgo del cuerpo transformaron la historia en una cobertura mediática masiva. Brian Laundrie fue hallado muerto semanas después en una reserva natural.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "Jul-2021", .Descripcion = "Comienza el viaje por carretera de la pareja."},
                New EventoLineaTiempo() With {.Fecha = "12/08/2021", .Descripcion = "Intervención policial por una discusión en Utah."},
                New EventoLineaTiempo() With {.Fecha = "19/09/2021", .Descripcion = "Hallazgo del cuerpo de Gabby en Wyoming."},
                New EventoLineaTiempo() With {.Fecha = "20/10/2021", .Descripcion = "Hallan el cuerpo de Brian Laundrie en Florida."}
            },
            Impacto:="El caso expuso el fenómeno de los crímenes 'virales' en redes sociales, la violencia en relaciones de pareja y la necesidad de mejorar las respuestas ante denuncias de desaparición. También impulsó reformas y mayor conciencia pública sobre la violencia doméstica.",
            Veredicto:="La autopsia determinó que la muerte de Gabby fue homicidio. Brian Laundrie fue hallado sin vida y su fallecimiento impidió un juicio; el caso cerró sin acusaciones penales formales contra él.",
            imagenAlias:="petito",
            estado:=EstadoCaso.SinResolver,
            creditoImagen:="Gran Teton, Wyoming. Foto: Jon Sullivan / Wikimedia Commons, dominio público."))

        lista.Add(CrearCaso(
            Titulo:="Los asesinatos de Delphi",
            Quien:="Abigail Williams y Liberty German, dos adolescentes, fueron las víctimas; el acusado fue Richard Allen.",
            Como:="Las jóvenes desaparecieron mientras caminaban por un sendero; el caso se hizo famoso por un video y un audio grabados por una de ellas.",
            Cuando:="Los hechos ocurrieron el 13 de febrero de 2017.",
            Donde:="Delphi, Indiana, Estados Unidos, en los senderos cercanos a un antiguo puente de ferrocarril.",
            Resumen:="Las dos amigas fueron dejadas en un sendero para una caminata y no regresaron. El hallazgo de sus cuerpos al día siguiente conmocionó a la pequeña comunidad. La liberación de un video y un audio captados por Liberty mantuvo el misterio durante años. En 2022, Richard Allen fue detenido y acusado, con un proceso que generó controversia por el manejo de pruebas.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "13/02/2017", .Descripcion = "Desaparición de las dos adolescentes."},
                New EventoLineaTiempo() With {.Fecha = "14/02/2017", .Descripcion = "Hallazgo de los cuerpos en el sendero."},
                New EventoLineaTiempo() With {.Fecha = "2017-2021", .Descripcion = "La investigación se mantiene sin acusados."},
                New EventoLineaTiempo() With {.Fecha = "Oct-2022", .Descripcion = "Detención y acusación de Richard Allen."}
            },
            Impacto:="El caso se convirtió en uno de los más seguidos del 'true crime' en internet, con miles de especulaciones. Expuso los nuevos desafíos de las pequeñas comunidades frente a crímenes que capturan la atención mundial.",
            Veredicto:="Richard Allen fue declarado culpable y sentenciado por los homicidios en 2025, cerrando uno de los casos más esperados de la década en Estados Unidos.",
            imagenAlias:="delphi",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Puente de piedra en Delphi, Indiana. Foto: Adam Moss / Wikimedia Commons, CC BY-SA 2.0."))

        lista.Add(CrearCaso(
            Titulo:="El caso Jaycee Dugard",
            Quien:="Jaycee Lee Dugard fue secuestrada a los 11 años; los responsables fueron Phillip y Nancy Garrido.",
            Como:="La niña fue tomada de una parada de autobús camino a su casa y retenida en cautiverio durante 18 años en el patio trasero de sus captores.",
            Cuando:="El secuestro ocurrió el 10 de junio de 1991 y terminó cuando fue hallada en 2009.",
            Donde:="El secuestro ocurrió en South Lake Tahoe, California; fue encontrada cerca de Antioch, California.",
            Resumen:="Jaycee fue tomada por Phillip Garrido mientras caminaba a casa desde la parada del autobús. Durante 18 años estuvo oculta en una propiedad con dos hijas nacidas durante el cautiverio. La policía la encontró en 2009 cuando Garrido acudió a una reunión con la universidad y el comportamiento del hombre levantó sospechas.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "10/06/1991", .Descripcion = "Secuestro de Jaycee Dugard."},
                New EventoLineaTiempo() With {.Fecha = "1991-2009", .Descripcion = "Cautiverio oculto de 18 años."},
                New EventoLineaTiempo() With {.Fecha = "26/08/2009", .Descripcion = "Jaycee es localizada con vida."},
                New EventoLineaTiempo() With {.Fecha = "2011", .Descripcion = "Juicio y condena de los captores."}
            },
            Impacto:="El caso expuso las fallas del sistema penal: Garrido era un liberado condicional bajo supervisión. Impulsó reformas al programa de liberados y el estudio de los 'crímenes sin detección' que ocurren en aparente normalidad.",
            Veredicto:="Phillip Garrido fue condenado a cadena perpetua y Nancy Garrido recibió una condena de prisión. Jaycee Dugard publicó su historia y creó una fundación para víctimas de secuestro.",
            imagenAlias:="dugard",
            estado:=EstadoCaso.Condena,
            creditoImagen:="South Lake Tahoe, California. Foto: Mark Miller / Wikimedia Commons, CC BY-SA 3.0."))

        lista.Add(CrearCaso(
            Titulo:="Los crímenes de Jeffrey Dahmer",
            Quien:="Jeffrey Lionel Dahmer, nacido en Milwaukee en 1960, fue responsable confeso de una serie de homicidios en Estados Unidos.",
            Como:="Atraía a sus víctimas, en su mayoría hombres jóvenes, con ofertas de dinero o compañía; las drogaba y las atacaba en su vivienda.",
            Cuando:="Los crímenes se cometieron entre 1978 y 1991; fue detenido el 22 de julio de 1991.",
            Donde:="Milwaukee, Wisconsin; el primer homicidio ocurrió en Ohio, en 1978.",
            Resumen:="Dahmer confesó el asesinato de 17 personas, en su mayoría hombres jóvenes, varios de ellos negros, asiáticos y latinos. La investigación reveló que había actuado durante más de una década y que varias oportunidades de detenerlo fueron desaprovechadas. El caso estalló en 1991, cuando una de las personas que había llevado a su vivienda logró escapar y alertó a la policía; en el lugar se hallaron restos y pruebas de los crímenes. El juicio se convirtió en uno de los más seguidos de la época.",
            LineaTiempo:=New List(Of EventoLineaTiempo)() From {
                New EventoLineaTiempo() With {.Fecha = "1978", .Descripcion = "Primer homicidio, en Ohio."},
                New EventoLineaTiempo() With {.Fecha = "1987-1991", .Descripcion = "Serie de crímenes en Milwaukee."},
                New EventoLineaTiempo() With {.Fecha = "22/07/1991", .Descripcion = "Detención tras la huida de una víctima."},
                New EventoLineaTiempo() With {.Fecha = "1992", .Descripcion = "Condena por 15 homicidios en Wisconsin y cadena perpetua."},
                New EventoLineaTiempo() With {.Fecha = "28/11/1994", .Descripcion = "Es asesinado por otro recluso en prisión."}
            },
            Impacto:="El caso expuso fallas graves de la policía y de los servicios sociales: un adolescente de 14 años que había escapado fue devuelto a Dahmer por agentes que no atendieron sus denuncias. También puso sobre la mesa el racismo, la homofobia y la indiferencia ante la desaparición de personas marginadas. El caso provocó protestas, revisión de actuaciones policiales y un debate sobre la protección de las víctimas.",
            Veredicto:="Dahmer fue declarado culpable de 15 homicidios en Wisconsin en 1992 y condenado a cadena perpetua; posteriormente recibió una condena adicional por el homicidio de 1978 en Ohio. Fue asesinado por otro recluso en la Institución Correccional de Columbia, en Portage, Wisconsin, en 1994.",
            imagenAlias:="dahmer",
            estado:=EstadoCaso.Condena,
            creditoImagen:="Vista de Milwaukee, Wisconsin. Foto: Isaac Rowlett / Bfkenney, Wikimedia Commons, CC BY-SA 4.0."))

        Return lista
    End Function

    ' Helper para construir un caso de forma compacta y legible.
    Private Function CrearCaso(titulo As String, quien As String, como As String, cuando As String,
                               donde As String, resumen As String, impacto As String, veredicto As String,
                               lineaTiempo As List(Of EventoLineaTiempo),
                               Optional imagenAlias As String = Nothing,
                               Optional creditoImagen As String = Nothing,
                               Optional estado As EstadoCaso = EstadoCaso.SinResolver) As CasoEnciclopedia
        Dim caso As New CasoEnciclopedia()
        caso.Titulo = titulo
        caso.Quien = quien
        caso.Como = como
        caso.Cuando = cuando
        caso.Donde = donde
        caso.Resumen = resumen
        caso.Impacto = impacto
        caso.Veredicto = veredicto
        caso.LineaTiempo = lineaTiempo
        caso.ImagenAlias = imagenAlias
        caso.CreditoImagen = creditoImagen
        caso.Estado = estado
        caso.Video = DatosVideos.Obtener(imagenAlias)
        Return caso
    End Function

End Module