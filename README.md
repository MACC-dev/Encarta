# Encarta

Enciclopedia de escritorio de casos criminales y judiciales famosos, desarrollada en
**VB.NET con Windows Forms** sobre **.NET 10**.

## Contenido

- **Casos Nacionales de Colombia**: 11 expedientes.
- **Casos Internacionales**: 11 expedientes.
- Cada caso incluye imagen, video de YouTube cuando está disponible, datos básicos, resumen, línea de tiempo, impacto y veredicto.
- Cada expediente tiene un estado: `ABIERTO`, `CONDENA`, `ARCHIVADO` o `SIN RESOLVER`.

## Acceso

- Usuario: `admin`
- Contraseña: `1234`

Las credenciales se configuran en `Core\Credenciales.vb`.

## Interfaz

Tema oscuro con acento vinotinto, textura de grano, viñeta y animaciones discretas:

- Login con entrada escalonada, foco animado, error con sacudida y logo de archivo.
- Menú con destello de entrada, botones con iconos, acento y atenuación modal.
- Explorador con lista animada, vista previa flotante y transición hero hacia la ficha.
- Ficha de expediente con número fantasma, chip animado y acento dibujado bajo el título.
- Mini-cabecera fija con porcentaje y progreso de lectura.
- Navegación vertical por secciones con anillo de progreso y etiquetas al pasar el cursor.
- Imagen con revelado, parallax, grano, fondo ambiental, esquinas de visor, crédito y lightbox con zoom.
- Botón flotante para volver al inicio de la ficha.
- Sección **Video** con póster, canal, duración y vistas; reproductor de YouTube con WebView2.
- Línea de tiempo dibujada a medida y veredicto con sello y textura de tinta.
- Ambiente de archivo: polvo, foco que sigue al cursor y pin pulsante sobre el mapa.
- Ecualizador mínimo junto al control de audio.
- Barra de título y tooltips oscuros integrados con el tema.

Todas las animaciones respetan la configuración de **reducir movimiento** de Windows.
Los fondos del login y del menú son estáticos después de la entrada para mantener el
consumo de CPU en reposo cerca de cero; el destello de entrada y las microinteracciones
siguen activos.

La ficha usa un ancho máximo de lectura centrado, imágenes 16:9 y tamaños escalados por
DPI. Login, menú, lightbox y reproductor se adaptan al maximizar y restaurar la ventana.

## Diseñador y ejecución

Las vistas principales (`frmLogin`, `frmMenu`, `frmNacionales`, `frmInternacionales`,
`frmImagen` y `ctlCasos`) muestran en el **diseñador de Visual Studio** el mismo aspecto
estático que en ejecución: fondo con viñeta y grano, logo, línea de acento, iconos de los
botones, pie de archivo, ficha de expediente y detalle del primer caso. Las animaciones
(entrada, hover, revelado, scroll suave, sello y lightbox) solo se reproducen al ejecutar
la aplicación; el diseñador muestra el estado final.

## Ejecutar

```powershell
dotnet run --project Encarta.vbproj
```

Para compilar:

```powershell
dotnet build Encarta.vbproj
```

## Audio

- **Grito de apertura**: se reproduce una sola vez al abrir el login.
- **Música de fondo**: loop de suspenso que continúa durante la sesión.
- **Control de audio** en login, menú, casos y lightbox: botón de altavoz que
  abre un popup vertical con el slider de volumen.
- **Atajos globales**: `M` mute/desmute, `+` subir volumen y `-` bajar volumen.
- El volumen afecta solo a la música; el grito mantiene su nivel.
- El audio de los videos de YouTube se controla desde el reproductor de YouTube.
- El estado de mute/volumen se mantiene mientras la aplicación esté abierta;
  no se guarda entre sesiones.
- Reproducción con **NAudio** (MIT).
- Assets en `Resources\audio\`:
  - `grito.mp3` — *Human Scream 05*, SFXMint, CC0 1.0.
  - `musica-suspenso.mp3` — *Spooky* de **leberch**, Pixabay, Pixabay Content License.

## Video

Cada expediente tiene un video explicativo de YouTube cuando existe una opción adecuada:

- Se reproducen con el reproductor oficial de YouTube embebido en **WebView2**.
  Requiere internet y el runtime de Microsoft Edge WebView2, incluido en Windows 10/11 actualizados.
- No se descargan videos ni se almacenan copias locales.
- Controles oficiales de YouTube: reproducir/pausa, progreso, volumen y pantalla completa.
- La música de fondo se pausa al abrir el video y se reanuda al cerrarlo.
- El botón **YouTube** abre el video en el navegador si la incrustación falla.
- Los casos sin un video completo disponible muestran un aviso y un enlace de búsqueda.
  Actualmente son dos: la desaparición de los niños de la 'Casa de Ganieves' y el caso Michelle Simanca.
- Selección, canales y enlaces en `Resources\Videos\CREDITOS.md`.

## Créditos de imágenes y mapas

Las fotografías de los casos se acreditan en cada expediente dentro de la aplicación.
Los videos de YouTube y sus canales están acreditados en `Resources\Videos\CREDITOS.md`.

Los mapas de las cabeceras son adaptaciones (silueta blanca con transparencia) de:

- **World map - low resolution.svg** — Al MacDonald / Wikimedia Commons, CC BY-SA 3.0.
- **Colombia (orthographic projection).svg** — Addicted04 / Wikimedia Commons, CC BY-SA 3.0.

Imágenes agregadas para los nuevos expedientes:

- **Milwaukee Skyline 2023.jpg** — Isaac Rowlett / Bfkenney, Wikimedia Commons, CC BY-SA 4.0.
- **Estadio Atanasio Girardot 2024.jpg** — Oo. Denis .oO, Wikimedia Commons, CC BY 4.0.

El logo y el icono de Encarta son propios del proyecto.
