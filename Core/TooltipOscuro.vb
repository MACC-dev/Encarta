Imports System.Drawing
Imports System.Drawing.Text
Imports System.Windows.Forms

' Tooltip dibujado a mano para que combine con el tema oscuro.
Friend Class TooltipOscuro
    Inherits ToolTip

    Public Sub New()
        MyBase.New()

        OwnerDraw = True
        BackColor = Tema.FondoPanel
        ForeColor = Tema.TextoPrincipal
        AddHandler Draw, AddressOf AlDibujar
    End Sub

    Private Sub AlDibujar(sender As Object, e As DrawToolTipEventArgs)
        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        Using fondo As New SolidBrush(Tema.FondoPanel)
            e.Graphics.FillRectangle(fondo, e.Bounds)
        End Using

        Using borde As New Pen(Tema.Borde, 1.0F)
            e.Graphics.DrawRectangle(borde, e.Bounds.X, e.Bounds.Y,
                                     Math.Max(0, e.Bounds.Width - 1),
                                     Math.Max(0, e.Bounds.Height - 1))
        End Using

        Dim fuente As Font = If(e.Font, SystemFonts.MessageBoxFont)
        Using texto As New SolidBrush(Tema.TextoPrincipal)
            Dim area As New RectangleF(e.Bounds.X + 8, e.Bounds.Y + 5,
                                       Math.Max(0, e.Bounds.Width - 16),
                                       Math.Max(0, e.Bounds.Height - 10))
            e.Graphics.DrawString(e.ToolTipText, fuente, texto, area)
        End Using
    End Sub

End Class
