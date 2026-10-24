Public Class frmInternacionales

    Public Sub New()
        InitializeComponent()
        ctlCasos1.Configurar("Casos Internacionales Famosos", DatosEncarta.Internacionales(), "INTERNACIONAL")

        TransicionFormulario.Aplicar(Me, 220, animarCierre:=True)
    End Sub

    Private Sub ctlCasos1_VolverSolicitado(sender As Object, e As EventArgs) Handles ctlCasos1.VolverSolicitado
        Me.Close()
    End Sub

End Class