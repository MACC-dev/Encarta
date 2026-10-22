Public Class frmInternacionales

    Private WithEvents ctlCasos1 As ctlCasos

    Public Sub New()
        InitializeComponent()
        ctlCasos1 = New ctlCasos()
        ctlCasos1.Dock = DockStyle.Fill
        Me.Controls.Add(ctlCasos1)
        ctlCasos1.Configurar("Casos Internacionales Famosos", DatosEncarta.Internacionales())

        FadeFormulario.Aplicar(Me, 220, soloPrimeraVez:=True)
    End Sub

    Private Sub ctlCasos1_VolverSolicitado(sender As Object, e As EventArgs) Handles ctlCasos1.VolverSolicitado
        Me.Close()
    End Sub

End Class