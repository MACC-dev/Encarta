Imports System.Drawing.Drawing2D

Public Class ctlCasos

    ' Fuentes compartidas: se crean una sola vez para no generar objetos GDI
    ' nuevos cada vez que se reconstruye el detalle de un caso.
    Private Shared ReadOnly _fuenteTitulo As New Font("Segoe UI", 17.0F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteSeccion As New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteCampo As New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteCuerpo As New Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteCredito As New Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteLista As New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
    Private Shared ReadOnly _fuenteListaSeleccionada As New Font("Segoe UI", 11.0F, FontStyle.Bold, GraphicsUnit.Point)

    Private _casos As List(Of CasoEnciclopedia)
    Private _casoActual As CasoEnciclopedia
    Private _anchoRenderizado As Integer
    Private _renderizando As Boolean

    ' Espera a que termine el redimensionamiento antes de reconstruir el detalle.
    Private WithEvents _temporizador As New Timer()

    ' Lista animada
    Private ReadOnly _animadorHover As New Animador()
    Private ReadOnly _animadorSeleccion As New Animador()
    Private ReadOnly _animadorEntradaLista As New Animador()
    Private ReadOnly _tooltip As New ToolTip()

    Private _indiceHover As Integer = -1
    Private _indiceHoverAnterior As Integer = -1
    Private _progresoHover As Double = 1.0
    Private _indiceSeleccion As Integer = -1
    Private _indiceSeleccionAnterior As Integer = -1
    Private _progresoSeleccion As Double = 1.0
    Private _progresoEntradaLista As Double = 1.0
    Private _ultimoIndiceTooltip As Integer = -1

    ' Detalle animado
    Private ReadOnly _animadorDetalle As New Animador()
    Private ReadOnly _controlesAnimados As New List(Of Control)()
    Private ReadOnly _topsFinales As New List(Of Integer)()
    Private ReadOnly _separadoresAnimados As New List(Of Panel)()
    Private ReadOnly _anchosSeparadores As New List(Of Integer)()
    Private _progresoDetalle As Double = 1.0
    Private _animarDetalleActual As Boolean

    ' Brillo de cabecera
    Private ReadOnly _animadorBrillo As New Animador()
    Private _progresoBrillo As Double = 1.0
    Private _brilloIniciado As Boolean

    ' Botón Volver
    Private ReadOnly _animVolver As AnimadorBoton

    Public Sub New()
        InitializeComponent()
        DoubleBuffered = True
        _temporizador.Interval = 160

        ' Altura de dos líneas, adaptada al DPI actual.
        lstCasos.ItemHeight = Math.Max(54, CInt(Math.Round(lstCasos.Font.GetHeight() * 2.0R)) + 16)

        AddHandler Me.Disposed, AddressOf LiberarRecursos
        AddHandler _animadorHover.Frame, AddressOf AlFrameHover
        AddHandler _animadorSeleccion.Frame, AddressOf AlFrameSeleccion
        AddHandler _animadorEntradaLista.Frame, AddressOf AlFrameEntradaLista
        AddHandler _animadorDetalle.Frame, AddressOf AlFrameDetalle
        AddHandler _animadorBrillo.Frame, AddressOf AlFrameBrillo

        _animVolver = New AnimadorBoton(btnVolver, Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)
    End Sub

    Private Sub LiberarRecursos(sender As Object, e As EventArgs)
        _temporizador.Stop()
        _temporizador.Dispose()

        _animadorHover.Dispose()
        _animadorSeleccion.Dispose()
        _animadorEntradaLista.Dispose()
        _animadorDetalle.Dispose()
        _animadorBrillo.Dispose()
        _tooltip.Dispose()

        If _animVolver IsNot Nothing Then _animVolver.Dispose()

        ' Las imágenes de los casos las carga y las posee este control,
        ' así que se liberan al cerrar el formulario que lo contiene.
        If _casos IsNot Nothing Then
            For Each caso In _casos
                If caso IsNot Nothing AndAlso caso.Imagen IsNot Nothing Then
                    caso.Imagen.Dispose()
                    caso.Imagen = Nothing
                End If
            Next
            _casos = Nothing
        End If

        _casoActual = Nothing
    End Sub

    Public Sub Configurar(titulo As String, casos As List(Of CasoEnciclopedia))
        lblCabecera.Text = titulo
        _casos = casos
        _casoActual = Nothing

        _animadorEntradaLista.Detener()
        _progresoEntradaLista = If(SystemInformation.UIEffectsEnabled, 0.0, 1.0)

        lstCasos.BeginUpdate()
        Try
            lstCasos.Items.Clear()
            lstCasos.DisplayMember = "Titulo"
            lstCasos.ValueMember = Nothing

            If _casos IsNot Nothing Then
                For Each caso In _casos
                    lstCasos.Items.Add(caso)
                Next
            End If
        Finally
            lstCasos.EndUpdate()
        End Try

        If SystemInformation.UIEffectsEnabled AndAlso lstCasos.Items.Count > 0 Then
            _animadorEntradaLista.Iniciar(340)
        End If

        If lstCasos.Items.Count > 0 Then
            lstCasos.SelectedIndex = 0
        Else
            _indiceSeleccion = -1
            _indiceSeleccionAnterior = -1
            LimpiarDetalle()
        End If

        IniciarBrillo()
    End Sub

    Private Sub lstCasos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCasos.SelectedIndexChanged
        Dim anterior As Integer = _indiceSeleccion
        _indiceSeleccion = lstCasos.SelectedIndex
        _indiceSeleccionAnterior = anterior

        If SystemInformation.UIEffectsEnabled Then
            _progresoSeleccion = 0.0
            _animadorSeleccion.Iniciar(170)
        Else
            _progresoSeleccion = 1.0
        End If
        lstCasos.Invalidate()

        MostrarCaso(TryCast(lstCasos.SelectedItem, CasoEnciclopedia))
    End Sub

    ' ------------------------------------------------------------------
    ' Lista de casos: dibujo, hover y selección animados
    ' ------------------------------------------------------------------

    Private Sub lstCasos_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstCasos.DrawItem
        If e.Index < 0 OrElse e.Index >= lstCasos.Items.Count Then Return

        Dim caso As CasoEnciclopedia = TryCast(lstCasos.Items(e.Index), CasoEnciclopedia)
        Dim titulo As String = If(caso IsNot Nothing, caso.Titulo, lstCasos.Items(e.Index).ToString())

        Dim seleccion As Double = FactorSeleccion(e.Index)
        Dim hover As Double = FactorHover(e.Index)
        Dim entrada As Double = FactorEntradaLista(e.Index)

        Dim fondo As Color = Colores.Mezclar(Tema.FondoLista, Tema.FondoItemHover, hover)
        fondo = Colores.Mezclar(fondo, Tema.FondoItemSeleccionado, seleccion)

        Using b As New SolidBrush(fondo)
            e.Graphics.FillRectangle(b, e.Bounds)
        End Using

        ' Barra de acento vertical
        Dim anchoBarra As Integer = CInt(Math.Round(4.0 * Math.Max(hover * 0.75, seleccion)))
        If anchoBarra > 0 Then
            Dim colorBarra As Color = If(seleccion >= 0.5, Tema.VinotintoActivo, Tema.VinotintoHover)
            Using b As New SolidBrush(colorBarra)
                e.Graphics.FillRectangle(b, e.Bounds.X, e.Bounds.Y, anchoBarra, e.Bounds.Height)
            End Using
        End If

        ' Separador inferior tenue
        Using p As New Pen(Color.FromArgb(28, Tema.Borde), 1.0F)
            e.Graphics.DrawLine(p, e.Bounds.X + 14, e.Bounds.Bottom - 1,
                                e.Bounds.Right - 8, e.Bounds.Bottom - 1)
        End Using

        Dim colorTexto As Color = Colores.Mezclar(Tema.TextoPrincipal, Color.White, Math.Max(hover, seleccion))
        colorTexto = Colores.Mezclar(Tema.FondoLista, colorTexto, entrada)

        Dim fuente As Font = If(seleccion >= 0.5, _fuenteListaSeleccionada, _fuenteLista)
        Dim desplazamientoEntrada As Integer = CInt(Math.Round((1.0 - entrada) * 8.0))
        Dim rectTexto As New Rectangle(
            e.Bounds.X + 16,
            e.Bounds.Y + 5 + desplazamientoEntrada,
            e.Bounds.Width - 26,
            e.Bounds.Height - 10)

        Dim estado As GraphicsState = e.Graphics.Save()
        Try
            e.Graphics.SetClip(e.Bounds)
            TextRenderer.DrawText(e.Graphics, titulo, fuente, rectTexto, colorTexto,
                TextFormatFlags.Left Or TextFormatFlags.WordBreak Or TextFormatFlags.EndEllipsis Or
                TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        Finally
            e.Graphics.Restore(estado)
        End Try
    End Sub

    Private Sub lstCasos_MouseMove(sender As Object, e As MouseEventArgs) Handles lstCasos.MouseMove
        Dim indice As Integer = lstCasos.IndexFromPoint(e.Location)
        If indice = _indiceHover Then Return

        _indiceHoverAnterior = _indiceHover
        _indiceHover = indice
        ActualizarTooltip(indice)

        If SystemInformation.UIEffectsEnabled Then
            _progresoHover = 0.0
            _animadorHover.Iniciar(120)
        Else
            _progresoHover = 1.0
        End If
        lstCasos.Invalidate()
    End Sub

    Private Sub lstCasos_MouseLeave(sender As Object, e As EventArgs) Handles lstCasos.MouseLeave
        If _indiceHover = -1 Then Return

        _indiceHoverAnterior = _indiceHover
        _indiceHover = -1
        ActualizarTooltip(-1)

        If SystemInformation.UIEffectsEnabled Then
            _progresoHover = 0.0
            _animadorHover.Iniciar(140)
        Else
            _progresoHover = 1.0
        End If
        lstCasos.Invalidate()
    End Sub

    Private Sub ActualizarTooltip(indice As Integer)
        If indice = _ultimoIndiceTooltip Then Return
        _ultimoIndiceTooltip = indice

        If indice >= 0 AndAlso indice < lstCasos.Items.Count Then
            Dim caso As CasoEnciclopedia = TryCast(lstCasos.Items(indice), CasoEnciclopedia)
            _tooltip.SetToolTip(lstCasos, If(caso IsNot Nothing, caso.Titulo, String.Empty))
        Else
            _tooltip.SetToolTip(lstCasos, String.Empty)
        End If
    End Sub

    Private Function FactorSeleccion(indice As Integer) As Double
        If indice = _indiceSeleccion Then Return _progresoSeleccion
        If indice = _indiceSeleccionAnterior Then Return 1.0 - _progresoSeleccion
        Return 0.0
    End Function

    Private Function FactorHover(indice As Integer) As Double
        If indice = _indiceHover Then Return _progresoHover
        If indice = _indiceHoverAnterior Then Return 1.0 - _progresoHover
        Return 0.0
    End Function

    Private Function FactorEntradaLista(indice As Integer) As Double
        Dim total As Integer = lstCasos.Items.Count
        If total <= 0 Then Return _progresoEntradaLista

        Dim inicio As Double = indice / (total + 3.0R)
        Dim duracionItem As Double = 3.0R / (total + 3.0R)
        Dim local As Double = (_progresoEntradaLista - inicio) / duracionItem
        Return Math.Max(0.0, Math.Min(1.0, local))
    End Function

    Private Sub AlFrameHover(progreso As Double)
        _progresoHover = progreso
        lstCasos.Invalidate()
    End Sub

    Private Sub AlFrameSeleccion(progreso As Double)
        _progresoSeleccion = progreso
        lstCasos.Invalidate()
    End Sub

    Private Sub AlFrameEntradaLista(progreso As Double)
        _progresoEntradaLista = progreso
        lstCasos.Invalidate()
    End Sub

    ' ------------------------------------------------------------------
    ' Detalle
    ' ------------------------------------------------------------------

    ' Reconstruye las secciones del expediente dentro del panel con scroll.
    Private Sub MostrarCaso(caso As CasoEnciclopedia)
        If caso Is Nothing Then
            _casoActual = Nothing
            LimpiarDetalle()
            Return
        End If

        _casoActual = caso
        RenderizarCaso(preservarScroll:=False, animar:=True)
    End Sub

    Private Function CalcularAncho() As Integer
        ' ClientSize ya descuenta la barra de scroll vertical cuando aparece.
        Dim disponible As Integer = pnlScroll.ClientSize.Width - pnlScroll.Padding.Horizontal - 16
        Return Math.Max(disponible, 280)
    End Function

    Private Sub RenderizarCaso(preservarScroll As Boolean, animar As Boolean)
        If _casoActual Is Nothing Then Return

        Dim ancho As Integer = CalcularAncho()
        If ancho <= 0 Then Return

        Dim scrollAnterior As Integer = 0
        If preservarScroll Then scrollAnterior = Math.Abs(pnlScroll.AutoScrollPosition.Y)

        _renderizando = True
        _animadorDetalle.Detener()
        pnlScroll.SuspendLayout()
        Try
            LimpiarDetalle()
            _anchoRenderizado = ancho
            ConstruirDetalle(_casoActual, ancho, animar)
        Finally
            pnlScroll.ResumeLayout(True)
            _renderizando = False
        End Try

        If preservarScroll Then
            pnlScroll.AutoScrollPosition = New Point(0, scrollAnterior)
        Else
            pnlScroll.AutoScrollPosition = New Point(0, 0)
        End If
    End Sub

    ' Quita y libera los controles anteriores. Las imagenes del modelo son
    ' compartidas y cacheadas, por eso se desasocian antes de disponer el PictureBox.
    Private Sub LimpiarDetalle()
        _animadorDetalle.Detener()
        _controlesAnimados.Clear()
        _topsFinales.Clear()
        _separadoresAnimados.Clear()
        _anchosSeparadores.Clear()

        For i As Integer = pnlScroll.Controls.Count - 1 To 0 Step -1
            Dim control As Control = pnlScroll.Controls(i)
            pnlScroll.Controls.RemoveAt(i)

            Dim picture As PictureBox = TryCast(control, PictureBox)
            If picture IsNot Nothing Then picture.Image = Nothing

            control.Dispose()
        Next
    End Sub

    Private Sub ConstruirDetalle(caso As CasoEnciclopedia, ancho As Integer, animar As Boolean)
        animar = animar AndAlso SystemInformation.UIEffectsEnabled
        _animarDetalleActual = animar
        _separadoresAnimados.Clear()
        _anchosSeparadores.Clear()

        Dim y As Integer = 0

        ' Imagen
        If caso.Imagen Is Nothing Then
            caso.Imagen = UtilidadesImagen.CargarImagenCaso(caso.ImagenAlias)
        End If
        If caso.Imagen Is Nothing Then
            caso.Imagen = UtilidadesImagen.CrearPlaceholder(caso.Titulo, 1200, 675)
        End If

        Dim altoImagen As Integer = CInt(ancho * 9.0R / 16.0R)
        altoImagen = Math.Min(Math.Max(altoImagen, 180), 380)

        Dim pic As New PictureBoxReveal()
        pic.Image = caso.Imagen
        pic.BackColor = Color.FromArgb(17, 17, 20)
        pic.Size = New Size(ancho, altoImagen)
        pic.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        pnlScroll.Controls.Add(pic)

        If animar Then
            pic.Revelar(350)
        Else
            pic.Progreso = 1.0
        End If
        y += altoImagen + 6

        ' Credito de la imagen (con ajuste de linea si es largo)
        If Not String.IsNullOrWhiteSpace(caso.CreditoImagen) Then
            Dim altoCredito As Integer = Math.Max(MedidorTexto.MedirAlto(caso.CreditoImagen, _fuenteCredito, ancho) + 6, 20)

            Dim lblCredito As New Label()
            lblCredito.Text = caso.CreditoImagen
            lblCredito.Font = _fuenteCredito
            lblCredito.ForeColor = Color.FromArgb(130, 130, 140)
            lblCredito.BackColor = Color.Transparent
            lblCredito.AutoSize = False
            lblCredito.Size = New Size(ancho, altoCredito)
            lblCredito.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
            lblCredito.TextAlign = ContentAlignment.TopLeft
            pnlScroll.Controls.Add(lblCredito)
            y += altoCredito + 8
        End If
        y += 16

        ' Titulo
        y = AgregarTitulo(caso.Titulo, ancho, y)

        ' Seccion: Datos basicos
        y = AgregarEncabezadoSeccion("Datos básicos", ancho, y)
        y = AgregarCampo("Quién:", caso.Quien, ancho, y)
        y = AgregarCampo("Cómo:", caso.Como, ancho, y)
        y = AgregarCampo("Cuándo:", caso.Cuando, ancho, y)
        y = AgregarCampo("Dónde:", caso.Donde, ancho, y)

        ' Seccion: Resumen
        y = AgregarEncabezadoSeccion("Resumen del caso", ancho, y)
        y = AgregarParrafo(caso.Resumen, ancho, y)

        ' Seccion: Linea de tiempo
        y = AgregarEncabezadoSeccion("Línea de tiempo", ancho, y)
        If caso.LineaTiempo IsNot Nothing AndAlso caso.LineaTiempo.Count > 0 Then
            For Each ev In caso.LineaTiempo
                y = AgregarEvento(ev, ancho, y)
            Next
        Else
            y = AgregarParrafo("Sin fechas registradas.", ancho, y)
        End If

        ' Seccion: Impacto
        y = AgregarEncabezadoSeccion("Impacto", ancho, y)
        y = AgregarParrafo(caso.Impacto, ancho, y)

        ' Seccion: Veredicto
        y = AgregarEncabezadoSeccion("Veredicto", ancho, y)
        y = AgregarParrafoVeredicto(caso.Veredicto, ancho, y)

        ' Margen inferior
        y += 16

        If animar Then
            PrepararAnimacionDetalle()
        Else
            _progresoDetalle = 1.0
        End If
    End Sub

    Private Sub PrepararAnimacionDetalle()
        _controlesAnimados.Clear()
        _topsFinales.Clear()

        For Each control As Control In pnlScroll.Controls
            _controlesAnimados.Add(control)
            _topsFinales.Add(control.Top)
            control.Top += 14
        Next

        _progresoDetalle = 0.0
        _animadorDetalle.Iniciar(200)
    End Sub

    Private Sub AlFrameDetalle(progreso As Double)
        _progresoDetalle = progreso
        Dim desplazamiento As Integer = CInt(Math.Round((1.0 - progreso) * 14.0))

        For i As Integer = 0 To _controlesAnimados.Count - 1
            Dim control As Control = _controlesAnimados(i)
            If Not control.IsDisposed Then
                control.Top = _topsFinales(i) - desplazamiento
            End If
        Next

        For i As Integer = 0 To _separadoresAnimados.Count - 1
            Dim separador As Panel = _separadoresAnimados(i)
            If separador IsNot Nothing AndAlso Not separador.IsDisposed Then
                separador.Width = Math.Max(1, CInt(Math.Round(_anchosSeparadores(i) * progreso)))
            End If
        Next
    End Sub

    Private Function AgregarTitulo(titulo As String, ancho As Integer, y As Integer) As Integer
        Dim alto As Integer = Math.Max(MedidorTexto.MedirAlto(titulo, _fuenteTitulo, ancho) + 8, 42)

        Dim lbl As New Label()
        lbl.Text = titulo
        lbl.Font = _fuenteTitulo
        lbl.ForeColor = Color.FromArgb(237, 237, 240)
        lbl.BackColor = Color.Transparent
        lbl.AutoSize = False
        lbl.Size = New Size(ancho, alto)
        lbl.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        lbl.TextAlign = ContentAlignment.MiddleLeft
        pnlScroll.Controls.Add(lbl)

        Return y + alto + 8
    End Function

    Private Function AgregarEncabezadoSeccion(titulo As String, ancho As Integer, y As Integer) As Integer
        ' Encabezado
        Dim lbl As New Label()
        lbl.Text = titulo.ToUpper()
        lbl.Font = _fuenteSeccion
        lbl.ForeColor = Color.FromArgb(155, 0, 32)
        lbl.BackColor = Color.Transparent
        lbl.AutoSize = False
        lbl.Size = New Size(ancho, 22)
        lbl.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        lbl.TextAlign = ContentAlignment.MiddleLeft
        pnlScroll.Controls.Add(lbl)
        y += 26

        ' Linea separadora (crece durante la entrada del detalle)
        Dim sep As New Panel()
        sep.BackColor = Color.FromArgb(46, 46, 52)
        sep.Size = New Size(If(_animarDetalleActual, 0, ancho), 1)
        sep.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)
        pnlScroll.Controls.Add(sep)

        If _animarDetalleActual Then
            _separadoresAnimados.Add(sep)
            _anchosSeparadores.Add(ancho)
        End If

        Return y + 14
    End Function

    ' Campo en dos columnas: nombre resaltado + valor con altura calculada.
    Private Function AgregarCampo(nombre As String, valor As String, ancho As Integer, y As Integer) As Integer
        Const anchoNombre As Integer = 108
        Const separacion As Integer = 8

        Dim textoValor As String = If(String.IsNullOrWhiteSpace(valor), "Sin información disponible.", valor)
        Dim anchoValor As Integer = Math.Max(ancho - anchoNombre - separacion - 8, 120)

        Dim altoNombre As Integer = MedidorTexto.MedirAlto(nombre, _fuenteCampo, anchoNombre)
        Dim altoValor As Integer = MedidorTexto.MedirAlto(textoValor, _fuenteCuerpo, anchoValor)
        Dim alto As Integer = Math.Max(Math.Max(altoNombre, altoValor) + 10, 32)

        Dim contenedor As New Panel()
        contenedor.BackColor = Color.Transparent
        contenedor.Size = New Size(ancho, alto)
        contenedor.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)

        Dim lblNombre As New Label()
        lblNombre.Text = nombre
        lblNombre.Font = _fuenteCampo
        lblNombre.ForeColor = Color.FromArgb(155, 0, 32)
        lblNombre.BackColor = Color.Transparent
        lblNombre.AutoSize = False
        lblNombre.Size = New Size(anchoNombre, alto)
        lblNombre.Location = New Point(8, 0)
        lblNombre.TextAlign = ContentAlignment.TopLeft
        contenedor.Controls.Add(lblNombre)

        Dim lblValor As New Label()
        lblValor.Text = textoValor
        lblValor.Font = _fuenteCuerpo
        lblValor.ForeColor = Color.FromArgb(222, 222, 226)
        lblValor.BackColor = Color.Transparent
        lblValor.AutoSize = False
        lblValor.Size = New Size(anchoValor, Math.Max(altoValor, 20))
        lblValor.Location = New Point(anchoNombre + separacion, 0)
        lblValor.TextAlign = ContentAlignment.TopLeft
        contenedor.Controls.Add(lblValor)

        pnlScroll.Controls.Add(contenedor)
        Return y + alto + 4
    End Function

    Private Function AgregarParrafo(texto As String, ancho As Integer, y As Integer) As Integer
        Dim contenido As String = If(String.IsNullOrWhiteSpace(texto), "Sin información disponible.", texto)
        Dim anchoTexto As Integer = Math.Max(ancho - 16, 120)
        Dim alto As Integer = Math.Max(MedidorTexto.MedirAlto(contenido, _fuenteCuerpo, anchoTexto) + 8, 34)

        Dim lbl As New Label()
        lbl.Text = contenido
        lbl.Font = _fuenteCuerpo
        lbl.ForeColor = Color.FromArgb(222, 222, 226)
        lbl.BackColor = Color.Transparent
        lbl.AutoSize = False
        lbl.Size = New Size(anchoTexto, alto)
        lbl.Location = New Point(pnlScroll.Padding.Left + 8, pnlScroll.Padding.Top + y)
        lbl.TextAlign = ContentAlignment.TopLeft
        pnlScroll.Controls.Add(lbl)

        Return y + alto + 10
    End Function

    ' Evento de la linea de tiempo: fecha a la izquierda, descripcion a la derecha.
    Private Function AgregarEvento(ev As EventoLineaTiempo, ancho As Integer, y As Integer) As Integer
        Const anchoFecha As Integer = 132
        Const separacion As Integer = 12

        Dim fecha As String = "● " & If(ev.Fecha, "")
        Dim descripcion As String = If(ev.Descripcion, "")
        Dim anchoDescripcion As Integer = Math.Max(ancho - anchoFecha - separacion - 8, 120)

        Dim altoFecha As Integer = MedidorTexto.MedirAlto(fecha, _fuenteCampo, anchoFecha)
        Dim altoDescripcion As Integer = MedidorTexto.MedirAlto(descripcion, _fuenteCuerpo, anchoDescripcion)
        Dim alto As Integer = Math.Max(Math.Max(altoFecha, altoDescripcion) + 8, 26)

        Dim contenedor As New Panel()
        contenedor.BackColor = Color.Transparent
        contenedor.Size = New Size(ancho, alto)
        contenedor.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)

        Dim lblFecha As New Label()
        lblFecha.Text = fecha
        lblFecha.Font = _fuenteCampo
        lblFecha.ForeColor = Color.FromArgb(155, 0, 32)
        lblFecha.BackColor = Color.Transparent
        lblFecha.AutoSize = False
        lblFecha.Size = New Size(anchoFecha, alto)
        lblFecha.Location = New Point(8, 0)
        lblFecha.TextAlign = ContentAlignment.TopLeft
        contenedor.Controls.Add(lblFecha)

        Dim lblDescripcion As New Label()
        lblDescripcion.Text = descripcion
        lblDescripcion.Font = _fuenteCuerpo
        lblDescripcion.ForeColor = Color.FromArgb(222, 222, 226)
        lblDescripcion.BackColor = Color.Transparent
        lblDescripcion.AutoSize = False
        lblDescripcion.Size = New Size(anchoDescripcion, Math.Max(altoDescripcion, 20))
        lblDescripcion.Location = New Point(anchoFecha + separacion, 0)
        lblDescripcion.TextAlign = ContentAlignment.TopLeft
        contenedor.Controls.Add(lblDescripcion)

        pnlScroll.Controls.Add(contenedor)
        Return y + alto + 6
    End Function

    Private Function AgregarParrafoVeredicto(texto As String, ancho As Integer, y As Integer) As Integer
        Dim contenido As String = If(String.IsNullOrWhiteSpace(texto), "Sin información disponible.", texto)
        Dim anchoTexto As Integer = Math.Max(ancho - 20, 120)
        Dim altoTexto As Integer = MedidorTexto.MedirAlto(contenido, _fuenteCuerpo, anchoTexto)
        Dim alto As Integer = Math.Max(altoTexto + 20, 46)

        Dim pnl As New Panel()
        pnl.BackColor = Color.FromArgb(28, 28, 33)
        pnl.Size = New Size(ancho, alto)
        pnl.Location = New Point(pnlScroll.Padding.Left, pnlScroll.Padding.Top + y)

        Dim lbl As New Label()
        lbl.Text = contenido
        lbl.Font = _fuenteCuerpo
        lbl.ForeColor = Color.FromArgb(237, 237, 240)
        lbl.BackColor = Color.Transparent
        lbl.Dock = DockStyle.Fill
        lbl.Padding = New Padding(10, 8, 10, 8)
        lbl.TextAlign = ContentAlignment.TopLeft
        pnl.Controls.Add(lbl)

        pnlScroll.Controls.Add(pnl)
        Return y + alto + 12
    End Function

    ' ------------------------------------------------------------------
    ' Brillo de entrada de la cabecera
    ' ------------------------------------------------------------------

    Private Sub IniciarBrillo()
        If _brilloIniciado OrElse Not Me.Visible Then Return
        _brilloIniciado = True

        If Not SystemInformation.UIEffectsEnabled Then
            _progresoBrillo = 1.0
            pnlCabecera.Invalidate()
            Return
        End If

        _progresoBrillo = 0.0
        _animadorBrillo.Iniciar(600)
    End Sub

    Private Sub ctlCasos_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Me.Visible Then IniciarBrillo()
    End Sub

    Private Sub AlFrameBrillo(progreso As Double)
        _progresoBrillo = progreso
        pnlCabecera.Invalidate()
    End Sub

    Private Sub pnlCabecera_Paint(sender As Object, e As PaintEventArgs) Handles pnlCabecera.Paint
        If _progresoBrillo >= 1.0 Then Return

        Dim ancho As Integer = pnlCabecera.ClientSize.Width
        Dim alto As Integer = pnlCabecera.ClientSize.Height
        If ancho <= 0 OrElse alto <= 0 Then Return

        Dim centro As Integer = CInt(-180 + (ancho + 360) * _progresoBrillo)
        Dim puntos As Point() = {
            New Point(centro - 70, 0),
            New Point(centro + 10, 0),
            New Point(centro + 90, alto),
            New Point(centro + 10, alto)
        }

        Using b As New SolidBrush(Color.FromArgb(40, 255, 255, 255))
            e.Graphics.FillPolygon(b, puntos)
        End Using
    End Sub

    ' ------------------------------------------------------------------
    ' Redimensionamiento
    ' ------------------------------------------------------------------

    ' Al cambiar el ancho (ventana o splitter) se reconstruye el detalle con
    ' el nuevo ancho para que ningun texto quede cortado.
    Private Sub pnlScroll_ClientSizeChanged(sender As Object, e As EventArgs) Handles pnlScroll.ClientSizeChanged
        If _renderizando OrElse _casoActual Is Nothing Then Return
        If Math.Abs(CalcularAncho() - _anchoRenderizado) < 24 Then Return

        _temporizador.Stop()
        _temporizador.Start()
    End Sub

    Private Sub _temporizador_Tick(sender As Object, e As EventArgs) Handles _temporizador.Tick
        _temporizador.Stop()

        If _casoActual Is Nothing Then Return
        If Math.Abs(CalcularAncho() - _anchoRenderizado) < 24 Then Return

        RenderizarCaso(preservarScroll:=True, animar:=False)
    End Sub

    Private Sub btnVolver_Click(sender As Object, e As EventArgs) Handles btnVolver.Click
        'Notifica al formulario que lo contiene
        OnVolverSolicitado(EventArgs.Empty)
    End Sub

    Public Event VolverSolicitado As EventHandler

    Protected Overridable Sub OnVolverSolicitado(e As EventArgs)
        RaiseEvent VolverSolicitado(Me, e)
    End Sub

End Class
