<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class VentanaLogin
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
        Me.LabelUsuario = New System.Windows.Forms.Label()
        Me.LabelContraseña = New System.Windows.Forms.Label()
        Me.TextBoxUsuario = New System.Windows.Forms.TextBox()
        Me.TextBoxContraseña = New System.Windows.Forms.TextBox()
        Me.BotonIngreso = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'LabelUsuario
        '
        Me.LabelUsuario.AutoSize = True
        Me.LabelUsuario.Location = New System.Drawing.Point(57, 24)
        Me.LabelUsuario.Name = "LabelUsuario"
        Me.LabelUsuario.Size = New System.Drawing.Size(43, 13)
        Me.LabelUsuario.TabIndex = 0
        Me.LabelUsuario.Text = "Usuario"
        '
        'LabelContraseña
        '
        Me.LabelContraseña.AutoSize = True
        Me.LabelContraseña.Location = New System.Drawing.Point(57, 60)
        Me.LabelContraseña.Name = "LabelContraseña"
        Me.LabelContraseña.Size = New System.Drawing.Size(61, 13)
        Me.LabelContraseña.TabIndex = 1
        Me.LabelContraseña.Text = "Contraseña"
        '
        'TextBoxUsuario
        '
        Me.TextBoxUsuario.Location = New System.Drawing.Point(106, 21)
        Me.TextBoxUsuario.MaxLength = 50
        Me.TextBoxUsuario.Name = "TextBoxUsuario"
        Me.TextBoxUsuario.Size = New System.Drawing.Size(179, 20)
        Me.TextBoxUsuario.TabIndex = 0
        '
        'TextBoxContraseña
        '
        Me.TextBoxContraseña.Location = New System.Drawing.Point(124, 57)
        Me.TextBoxContraseña.MaxLength = 50
        Me.TextBoxContraseña.Name = "TextBoxContraseña"
        Me.TextBoxContraseña.Size = New System.Drawing.Size(161, 20)
        Me.TextBoxContraseña.TabIndex = 1
        '
        'BotonIngreso
        '
        Me.BotonIngreso.AccessibleRole = System.Windows.Forms.AccessibleRole.MenuPopup
        Me.BotonIngreso.Location = New System.Drawing.Point(60, 108)
        Me.BotonIngreso.Name = "BotonIngreso"
        Me.BotonIngreso.Size = New System.Drawing.Size(75, 23)
        Me.BotonIngreso.TabIndex = 2
        Me.BotonIngreso.Text = "Ingresar"
        Me.BotonIngreso.UseVisualStyleBackColor = True
        '
        'VentanaLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(332, 154)
        Me.Controls.Add(Me.BotonIngreso)
        Me.Controls.Add(Me.TextBoxContraseña)
        Me.Controls.Add(Me.TextBoxUsuario)
        Me.Controls.Add(Me.LabelContraseña)
        Me.Controls.Add(Me.LabelUsuario)
        Me.Name = "VentanaLogin"
        Me.Text = "Acceso"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelUsuario As Label
    Friend WithEvents LabelContraseña As Label
    Friend WithEvents TextBoxUsuario As TextBox
    Friend WithEvents TextBoxContraseña As TextBox
    Friend WithEvents BotonIngreso As Button
End Class
