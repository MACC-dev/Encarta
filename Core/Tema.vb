Imports System.Drawing

' Paleta central del proyecto. Se usa como referencia para todas las
' animaciones, de modo que solo se interpolen los colores existentes.
Friend Module Tema

    Friend ReadOnly FondoPrincipal As Color = Color.FromArgb(11, 11, 13)
    Friend ReadOnly FondoPanel As Color = Color.FromArgb(28, 28, 33)
    Friend ReadOnly FondoDetalle As Color = Color.FromArgb(20, 20, 24)
    Friend ReadOnly FondoLista As Color = Color.FromArgb(17, 17, 20)
    Friend ReadOnly FondoItemHover As Color = Color.FromArgb(28, 28, 33)
    Friend ReadOnly FondoItemSeleccionado As Color = Color.FromArgb(110, 0, 21)

    Friend ReadOnly Borde As Color = Color.FromArgb(46, 46, 52)
    Friend ReadOnly TextoPrincipal As Color = Color.FromArgb(237, 237, 240)
    Friend ReadOnly TextoSecundario As Color = Color.FromArgb(154, 154, 163)
    Friend ReadOnly TextoTenue As Color = Color.FromArgb(130, 130, 140)

    Friend ReadOnly Vinotinto As Color = Color.FromArgb(110, 0, 21)
    Friend ReadOnly VinotintoHover As Color = Color.FromArgb(155, 0, 32)
    Friend ReadOnly VinotintoActivo As Color = Color.FromArgb(193, 0, 40)
    Friend ReadOnly ErrorColor As Color = Color.FromArgb(193, 0, 40)

End Module
