Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Net
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports Microsoft.Web.WebView2.Core
Imports Microsoft.Web.WebView2.WinForms

' Reproductor modal de los videos de YouTube del expediente.
' Usa el reproductor oficial embebido y conserva el cierre con Esc,
' la pausa de la música y un acceso directo a YouTube como respaldo.
Public Class frmVideo
    Inherits Form
    Implements IMessageFilter

    Private ReadOnly _video As VideoExpediente
    Private ReadOnly _tituloCaso As String

    Private ReadOnly _web As New WebView2()
    Private ReadOnly _pnlPie As New Panel()
    Private ReadOnly _lblTitulo As New Label()
    Private ReadOnly _lblCredito As New Label()
    Private ReadOnly _lblAyuda As New Label()
    Private ReadOnly _btnCerrar As New BotonAnimado()
    Private ReadOnly _btnYouTube As New BotonAnimado()

    Private ReadOnly _pnlError As New Panel()
    Private ReadOnly _lblError As New Label()
    Private ReadOnly _btnAbrir As New BotonAnimado()

    Private _iniciado As Boolean
    Private _errorMostrado As Boolean
    Private _filtroActivo As Boolean
    Private _pantallaCompleta As Boolean

    Private Delegate Function LowLevelKeyboardProc(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    Private Structure KBDLLHOOKSTRUCT
        Public vkCode As Integer
        Public scanCode As Integer
        Public flags As Integer
        Public time As Integer
        Public dwExtraInfo As IntPtr
    End Structure

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function SetWindowsHookEx(idHook As Integer, lpfn As LowLevelKeyboardProc,
                                             hMod As IntPtr, dwThreadId As Integer) As IntPtr
    End Function
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function UnhookWindowsHookEx(hhk As IntPtr) As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function CallNextHookEx(hhk As IntPtr, nCode As Integer,
                                           wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function
    <DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
    Private Shared Function GetModuleHandle(lpModuleName As String) As IntPtr
    End Function

    Private Shared _hookTeclado As IntPtr
    Private Shared _hookProcedimiento As LowLevelKeyboardProc

    Public Sub New(video As VideoExpediente, tituloCaso As String)
        _video = video
        _tituloCaso = If(tituloCaso, "Video del caso")
        InicializarFormulario()
        PrepararControles()
    End Sub

    Private Sub InicializarFormulario()
        SuspendLayout()
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Black
        ClientSize = New Size(1100, 760)
        FormBorderStyle = FormBorderStyle.None
        KeyPreview = True
        MinimumSize = New Size(640, 480)
        Name = "frmVideo"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Encarta - Video"
        DoubleBuffered = True

        _web.Dock = DockStyle.Fill
        _web.BackColor = Color.Black
        _web.DefaultBackgroundColor = Color.Black
        _web.TabIndex = 0

        _pnlPie.BackColor = Color.FromArgb(10, 10, 12)
        _pnlPie.Dock = DockStyle.Bottom
        _pnlPie.Height = 64
        _pnlPie.TabIndex = 1

        _lblTitulo.AutoSize = False
        _lblTitulo.AutoEllipsis = True
        _lblTitulo.BackColor = Color.Transparent
        _lblTitulo.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point)
        _lblTitulo.ForeColor = Color.FromArgb(237, 237, 240)
        _lblTitulo.Location = New Point(20, 6)
        _lblTitulo.Size = New Size(750, 22)
        _lblTitulo.Text = If(_video IsNot Nothing, _video.Titulo, _tituloCaso)

        _lblCredito.AutoSize = False
        _lblCredito.AutoEllipsis = True
        _lblCredito.BackColor = Color.Transparent
        _lblCredito.Font = New Font("Segoe UI", 8.5F, FontStyle.Italic, GraphicsUnit.Point)
        _lblCredito.ForeColor = Color.FromArgb(130, 130, 140)
        _lblCredito.Location = New Point(20, 28)
        _lblCredito.Size = New Size(850, 18)
        _lblCredito.Text = If(_video IsNot Nothing, _video.Credito, String.Empty)

        _lblAyuda.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _lblAyuda.AutoSize = False
        _lblAyuda.BackColor = Color.Transparent
        _lblAyuda.Font = New Font("Segoe UI", 8.0F, FontStyle.Regular, GraphicsUnit.Point)
        _lblAyuda.ForeColor = Color.FromArgb(130, 130, 140)
        _lblAyuda.Location = New Point(680, 47)
        _lblAyuda.Size = New Size(400, 14)
        _lblAyuda.Text = "Esc: cerrar   ·   Abrir en YouTube"
        _lblAyuda.TextAlign = ContentAlignment.MiddleRight

        _btnCerrar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _btnCerrar.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold, GraphicsUnit.Point)
        _btnCerrar.Location = New Point(1042, 16)
        _btnCerrar.MostrarChevron = False
        _btnCerrar.Size = New Size(42, 36)
        _btnCerrar.TabIndex = 3
        _btnCerrar.Text = "×"
        _btnCerrar.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)

        _btnYouTube.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _btnYouTube.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point)
        _btnYouTube.Location = New Point(940, 16)
        _btnYouTube.MostrarChevron = False
        _btnYouTube.Size = New Size(92, 32)
        _btnYouTube.TabIndex = 4
        _btnYouTube.Text = "YouTube"
        _btnYouTube.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)

        _pnlPie.Controls.Add(_lblTitulo)
        _pnlPie.Controls.Add(_lblCredito)
        _pnlPie.Controls.Add(_lblAyuda)

        _pnlError.BackColor = Tema.FondoPrincipal
        _pnlError.Dock = DockStyle.Fill
        _pnlError.Visible = False

        _lblError.AutoSize = False
        _lblError.BackColor = Color.Transparent
        _lblError.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point)
        _lblError.ForeColor = Tema.TextoSecundario
        _lblError.TextAlign = ContentAlignment.MiddleCenter
        _lblError.Text = "No se pudo iniciar el reproductor."

        _btnAbrir.MostrarChevron = False
        _btnAbrir.Size = New Size(220, 38)
        _btnAbrir.Text = "Abrir en YouTube"
        _btnAbrir.Configurar(Tema.Vinotinto, Tema.VinotintoHover, Tema.VinotintoActivo)

        _pnlError.Controls.Add(_lblError)
        _pnlError.Controls.Add(_btnAbrir)
        AddHandler _pnlError.Resize, AddressOf ReubicarError

        Controls.Add(_web)
        Controls.Add(_pnlError)
        Controls.Add(_pnlPie)
        Controls.Add(_btnCerrar)
        Controls.Add(_btnYouTube)
        _pnlError.BringToFront()
        _btnCerrar.BringToFront()
        _btnYouTube.BringToFront()

        ResumeLayout(False)
    End Sub

    Private Sub PrepararControles()
        AddHandler _btnCerrar.Click, Sub(sender As Object, e As EventArgs) Close()
        AddHandler _btnYouTube.Click, AddressOf AbrirEnYouTube
        AddHandler _btnAbrir.Click, AddressOf AbrirEnYouTube
        AddHandler Me.KeyDown, AddressOf AlTeclear
        AddHandler Me.Resize, AddressOf ReubicarControles
        AddHandler Me.Shown, AddressOf AlMostrar
        ReubicarControles(Me, EventArgs.Empty)
        ReubicarError(Me, EventArgs.Empty)

        If Not Diseno.EnDiseno Then
            TransicionFormulario.Aplicar(Me, 180, animarCierre:=True)
        End If
    End Sub

    Private Sub ReubicarControles(sender As Object, e As EventArgs)
        _btnCerrar.Left = Math.Max(8, ClientSize.Width - _btnCerrar.Width - 18)
        _btnYouTube.Left = Math.Max(8, _btnCerrar.Left - _btnYouTube.Width - 8)
        _lblTitulo.Width = Math.Max(100, _btnYouTube.Left - 40)
        _lblCredito.Width = Math.Max(100, ClientSize.Width - 80)
        _lblAyuda.Left = Math.Max(0, ClientSize.Width - _lblAyuda.Width - 20)
    End Sub

    Private Sub ReubicarError(sender As Object, e As EventArgs)
        If _pnlError Is Nothing Then Return
        _lblError.Location = New Point(40, Math.Max(20, _pnlError.ClientSize.Height \ 2 - 70))
        _lblError.Size = New Size(Math.Max(100, _pnlError.ClientSize.Width - 80), 60)
        _btnAbrir.Left = Math.Max(20, (_pnlError.ClientSize.Width - _btnAbrir.Width) \ 2)
        _btnAbrir.Top = _lblError.Bottom + 18
    End Sub

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Diseno.EnDiseno Then Return
        If Not _filtroActivo Then
            Application.AddMessageFilter(Me)
            _filtroActivo = True
        End If
    End Sub

    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        If _filtroActivo Then
            Application.RemoveMessageFilter(Me)
            _filtroActivo = False
        End If
        MyBase.OnHandleDestroyed(e)
    End Sub

    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        If m.Msg <> &H100 Then Return False
        If Not Visible OrElse IsDisposed OrElse _pantallaCompleta Then Return False
        If m.WParam.ToInt32() <> CInt(Keys.Escape) Then Return False

        BeginInvoke(New Action(AddressOf Close))
        Return True
    End Function

    Private Sub AlTeclear(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape AndAlso Not _pantallaCompleta Then
            e.Handled = True
            Close()
        End If
    End Sub

    Private Async Sub AlMostrar(sender As Object, e As EventArgs)
        If _iniciado Then Return
        _iniciado = True
        AjustarTamanoInicial()
        InstalarFiltroTeclado()
        Await InicializarWebViewAsync()
    End Sub

    Friend Sub AjustarTamanoInicial()
        If Diseno.EnDiseno Then Return

        Dim area As Rectangle
        If Owner IsNot Nothing Then
            area = Owner.RectangleToScreen(Owner.ClientRectangle)
        Else
            area = Screen.FromControl(Me).WorkingArea
        End If

        Dim escala As Double = Math.Max(1.0R, DeviceDpi / 96.0R)
        Dim ancho As Integer = Math.Min(CInt(Math.Round(1500 * escala)),
                                        Math.Max(CInt(Math.Round(900 * escala)),
                                                 CInt(area.Width * 0.84R)))
        Dim altoDeseado As Integer = CInt(ancho * 9.0R / 16.0R) + CInt(Math.Round(64 * escala))
        Dim alto As Integer = Math.Min(CInt(Math.Round(950 * escala)),
                                       Math.Max(CInt(Math.Round(600 * escala)), altoDeseado))

        ClientSize = New Size(Math.Max(640, ancho), Math.Max(480, alto))
        ReubicarControles(Me, EventArgs.Empty)
    End Sub

    Private Sub InstalarFiltroTeclado()
        If _hookTeclado <> IntPtr.Zero Then Return
        Try
            _hookProcedimiento = New LowLevelKeyboardProc(AddressOf AlTeclaGlobal)
            _hookTeclado = SetWindowsHookEx(13, _hookProcedimiento, GetModuleHandle(Nothing), 0)
        Catch
            _hookTeclado = IntPtr.Zero
        End Try
    End Sub

    Private Sub DesinstalarFiltroTeclado()
        If _hookTeclado = IntPtr.Zero Then Return
        Try
            UnhookWindowsHookEx(_hookTeclado)
        Catch
        End Try
        _hookTeclado = IntPtr.Zero
        _hookProcedimiento = Nothing
    End Sub

    Private Function AlTeclaGlobal(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
        If nCode >= 0 AndAlso wParam.ToInt32() = &H100 Then
            Try
                Dim datos As KBDLLHOOKSTRUCT = Marshal.PtrToStructure(Of KBDLLHOOKSTRUCT)(lParam)
                If datos.vkCode = CInt(Keys.Escape) AndAlso Not _pantallaCompleta Then
                    If Visible AndAlso Not IsDisposed Then
                        BeginInvoke(New Action(AddressOf Close))
                    End If
                    Return New IntPtr(1)
                End If
            Catch
            End Try
        End If
        Return CallNextHookEx(_hookTeclado, nCode, wParam, lParam)
    End Function

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        DesinstalarFiltroTeclado()
        MyBase.OnFormClosed(e)
    End Sub

    Private Async Function InicializarWebViewAsync() As Task
        Try
            If _video Is Nothing OrElse String.IsNullOrWhiteSpace(_video.Id) Then
                MostrarError("No hay un video disponible para este expediente.")
                Return
            End If

            Dim id As String = _video.Id.Trim()
            If Not Regex.IsMatch(id, "^[A-Za-z0-9_-]{11}$") Then
                MostrarError("El identificador del video no es válido.")
                Return
            End If

            Dim carpetaDatos As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Encarta", "WebView2")
            Directory.CreateDirectory(carpetaDatos)

            Dim entorno As CoreWebView2Environment =
                Await CoreWebView2Environment.CreateAsync(Nothing, carpetaDatos, Nothing)
            If IsDisposed OrElse Disposing Then Return
            Await _web.EnsureCoreWebView2Async(entorno)
            If IsDisposed OrElse Disposing Then Return

            _web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = False
            _web.CoreWebView2.Settings.IsStatusBarEnabled = False
            _web.CoreWebView2.Settings.AreDevToolsEnabled = False
            _web.CoreWebView2.Settings.IsZoomControlEnabled = False
            AddHandler _web.CoreWebView2.ContainsFullScreenElementChanged,
                Sub(sender As Object, e As Object)
                    _pantallaCompleta = _web.CoreWebView2.ContainsFullScreenElement
                    _pnlPie.Visible = Not _pantallaCompleta
                    _btnCerrar.Visible = Not _pantallaCompleta
                    _btnYouTube.Visible = Not _pantallaCompleta
                End Sub

            ' YouTube exige un Referer real. NavigateToString deja el origen en
            ' about:blank y provoca el error 153; servimos el reproductor desde
            ' un host virtual local para conservar el origen.
            Dim carpetaHtml As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Encarta", "VideoWeb")
            Directory.CreateDirectory(carpetaHtml)
            Dim archivoHtml As String = Path.Combine(carpetaHtml, "player.html")
            File.WriteAllText(archivoHtml, ConstruirHtml(id), New UTF8Encoding(False))

            _web.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "encarta.video", carpetaHtml, CoreWebView2HostResourceAccessKind.Allow)
            _web.CoreWebView2.Navigate("https://encarta.video/player.html?v=" & Uri.EscapeDataString(id))
            _web.Visible = True
            _pnlError.Visible = False
        Catch ex As Exception
            MostrarError("No se pudo iniciar el reproductor. " & ex.Message)
        End Try
    End Function

    Private Sub AbrirEnYouTube(sender As Object, e As EventArgs)
        Try
            If _video IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(_video.Url) Then
                Process.Start(New ProcessStartInfo(_video.Url) With {.UseShellExecute = True})
            End If
        Catch
        End Try
    End Sub

    Private Sub MostrarError(mensaje As String)
        If IsDisposed OrElse Disposing OrElse _errorMostrado Then Return
        _errorMostrado = True
        _web.Visible = False
        _pnlError.Visible = True
        _pnlError.BringToFront()
        _btnCerrar.BringToFront()
        _btnYouTube.BringToFront()
        _lblError.Text = mensaje
        _btnAbrir.Visible = _video IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(_video.Url)
        ReubicarError(Me, EventArgs.Empty)
    End Sub

    Private Function ConstruirHtml(id As String) As String
        Dim tituloHtml As String = WebUtility.HtmlEncode(If(_video IsNot Nothing, _video.Titulo, _tituloCaso))

        Dim html As String = <![CDATA[
<!DOCTYPE html>
<html lang="es">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>__TITLE__</title>
<style>
  :root { color-scheme: dark; }
  * { box-sizing: border-box; }
  html, body { margin:0; width:100%; height:100%; background:#000; overflow:hidden; }
  #player { position:absolute; inset:0; background:#000; }
  iframe { display:block; width:100%; height:100%; border:0; background:#000; }
</style>
</head>
<body>
  <div id="player">
    <iframe
      src="https://www.youtube.com/embed/__ID__?autoplay=1&rel=0&modestbranding=1&playsinline=1&hl=es&origin=https://encarta.video"
      title="__TITLE__"
      allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share; fullscreen"
      allowfullscreen
      referrerpolicy="strict-origin-when-cross-origin"></iframe>
  </div>
</body>
</html>
]]>.Value

        Return html.Replace("__ID__", id).Replace("__TITLE__", tituloHtml)
    End Function

End Class
