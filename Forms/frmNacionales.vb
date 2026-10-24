Public Class frmNacionales

    Public Sub New()
        InitializeComponent()
        ctlCasos1.Configurar("Casos Nacionales de Colombia", DatosEncarta.Nacionales(), "NACIONAL")

        TransicionFormulario.Aplicar(Me, 220, animarCierre:=True)
    End Sub

    Private Sub ctlCasos1_VolverSolicitado(sender As Object, e As EventArgs) Handles ctlCasos1.VolverSolicitado
        Me.Close()
    End Sub

End Class