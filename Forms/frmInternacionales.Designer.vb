<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmInternacionales
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.ctlCasos1 = New ctlCasos()
        Me.SuspendLayout()
        '
        'ctlCasos1
        '
        Me.ctlCasos1.CategoriaDiseno = "INTERNACIONAL"
        Me.ctlCasos1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ctlCasos1.Location = New System.Drawing.Point(0, 0)
        Me.ctlCasos1.Name = "ctlCasos1"
        Me.ctlCasos1.Size = New System.Drawing.Size(1024, 700)
        Me.ctlCasos1.TabIndex = 0
        '
        'frmInternacionales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(28, Byte), CType(28, Byte), CType(33, Byte))
        Me.ClientSize = New System.Drawing.Size(1024, 700)
        Me.Controls.Add(Me.ctlCasos1)
        Me.MinimumSize = New System.Drawing.Size(860, 560)
        Me.Name = "frmInternacionales"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Encarta - Casos Internacionales"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ctlCasos1 As ctlCasos

End Class
