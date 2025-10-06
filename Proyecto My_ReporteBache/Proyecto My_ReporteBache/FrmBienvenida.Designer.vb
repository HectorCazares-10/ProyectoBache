<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmBienvenida
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LabelEstados = New System.Windows.Forms.Label()
        Me.ComboBoxEstados = New System.Windows.Forms.ComboBox()
        Me.LabelMunicipios = New System.Windows.Forms.Label()
        Me.ComboBoxMunicipios = New System.Windows.Forms.ComboBox()
        Me.LabelColonias = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboBoxCalles = New System.Windows.Forms.ComboBox()
        Me.LabelReportes = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'LabelEstados
        '
        Me.LabelEstados.AutoSize = True
        Me.LabelEstados.Location = New System.Drawing.Point(22, 18)
        Me.LabelEstados.Name = "LabelEstados"
        Me.LabelEstados.Size = New System.Drawing.Size(48, 13)
        Me.LabelEstados.TabIndex = 0
        Me.LabelEstados.Text = "Estados:"
        '
        'ComboBoxEstados
        '
        Me.ComboBoxEstados.FormattingEnabled = True
        Me.ComboBoxEstados.Location = New System.Drawing.Point(76, 15)
        Me.ComboBoxEstados.Name = "ComboBoxEstados"
        Me.ComboBoxEstados.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxEstados.TabIndex = 1
        '
        'LabelMunicipios
        '
        Me.LabelMunicipios.AutoSize = True
        Me.LabelMunicipios.Location = New System.Drawing.Point(215, 18)
        Me.LabelMunicipios.Name = "LabelMunicipios"
        Me.LabelMunicipios.Size = New System.Drawing.Size(60, 13)
        Me.LabelMunicipios.TabIndex = 2
        Me.LabelMunicipios.Text = "Municipios:"
        '
        'ComboBoxMunicipios
        '
        Me.ComboBoxMunicipios.FormattingEnabled = True
        Me.ComboBoxMunicipios.Location = New System.Drawing.Point(281, 15)
        Me.ComboBoxMunicipios.Name = "ComboBoxMunicipios"
        Me.ComboBoxMunicipios.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxMunicipios.TabIndex = 3
        '
        'LabelColonias
        '
        Me.LabelColonias.AutoSize = True
        Me.LabelColonias.Location = New System.Drawing.Point(423, 18)
        Me.LabelColonias.Name = "LabelColonias"
        Me.LabelColonias.Size = New System.Drawing.Size(50, 13)
        Me.LabelColonias.TabIndex = 4
        Me.LabelColonias.Text = "Colonias:"
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(479, 15)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox1.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(37, 50)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(33, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Calle:"
        '
        'ComboBoxCalles
        '
        Me.ComboBoxCalles.FormattingEnabled = True
        Me.ComboBoxCalles.Location = New System.Drawing.Point(76, 47)
        Me.ComboBoxCalles.Name = "ComboBoxCalles"
        Me.ComboBoxCalles.Size = New System.Drawing.Size(326, 21)
        Me.ComboBoxCalles.TabIndex = 7
        '
        'LabelReportes
        '
        Me.LabelReportes.AutoSize = True
        Me.LabelReportes.BackColor = System.Drawing.Color.WhiteSmoke
        Me.LabelReportes.ForeColor = System.Drawing.Color.Maroon
        Me.LabelReportes.Location = New System.Drawing.Point(266, 100)
        Me.LabelReportes.Name = "LabelReportes"
        Me.LabelReportes.Size = New System.Drawing.Size(66, 13)
        Me.LabelReportes.TabIndex = 8
        Me.LabelReportes.Text = "REPORTES"
        '
        'FrmBienvenida
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(621, 355)
        Me.Controls.Add(Me.LabelReportes)
        Me.Controls.Add(Me.ComboBoxCalles)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.LabelColonias)
        Me.Controls.Add(Me.ComboBoxMunicipios)
        Me.Controls.Add(Me.LabelMunicipios)
        Me.Controls.Add(Me.ComboBoxEstados)
        Me.Controls.Add(Me.LabelEstados)
        Me.Name = "FrmBienvenida"
        Me.Text = "FrmBienvenida"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelEstados As Label
    Friend WithEvents ComboBoxEstados As ComboBox
    Friend WithEvents LabelMunicipios As Label
    Friend WithEvents ComboBoxMunicipios As ComboBox
    Friend WithEvents LabelColonias As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ComboBoxCalles As ComboBox
    Friend WithEvents LabelReportes As Label
End Class
