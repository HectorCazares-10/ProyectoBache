<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VentanaReporteDeBaches
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.LabelFecha = New System.Windows.Forms.Label()
        Me.TextBoxNombreUsuario = New System.Windows.Forms.TextBox()
        Me.LabelNombreUsuario = New System.Windows.Forms.Label()
        Me.LabelTelefono = New System.Windows.Forms.Label()
        Me.TextBoxTelefono = New System.Windows.Forms.TextBox()
        Me.LabelCuadrilla = New System.Windows.Forms.Label()
        Me.LabelCalle = New System.Windows.Forms.Label()
        Me.LabelEntreCalle1 = New System.Windows.Forms.Label()
        Me.LabelEstatus = New System.Windows.Forms.Label()
        Me.LabelEntreCalle2 = New System.Windows.Forms.Label()
        Me.DataGridViewReporteBaches = New System.Windows.Forms.DataGridView()
        Me.MyReporteBacheDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.My_ReporteBacheDataSet = New Proyecto_My_ReporteBache.My_ReporteBacheDataSet()
        Me.LabelTitulo = New System.Windows.Forms.Label()
        Me.LabelNombre = New System.Windows.Forms.Label()
        Me.TextBoxNombre = New System.Windows.Forms.TextBox()
        Me.TextBoxPaterno = New System.Windows.Forms.TextBox()
        Me.TextBoxMaterno = New System.Windows.Forms.TextBox()
        Me.LabelPaterno = New System.Windows.Forms.Label()
        Me.LabelMaterno = New System.Windows.Forms.Label()
        Me.ComboBoxCuadrilla = New System.Windows.Forms.ComboBox()
        Me.ComboBoxEstatus = New System.Windows.Forms.ComboBox()
        Me.LabelEstado = New System.Windows.Forms.Label()
        Me.ComboBoxEstados = New System.Windows.Forms.ComboBox()
        Me.LabelMunicipio = New System.Windows.Forms.Label()
        Me.ComboBoxMunicipios = New System.Windows.Forms.ComboBox()
        Me.ComboBoxColonias = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboBoxCalle = New System.Windows.Forms.ComboBox()
        Me.REPORTESBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.REPORTESTableAdapter = New Proyecto_My_ReporteBache.My_ReporteBacheDataSetTableAdapters.REPORTESTableAdapter()
        Me.ComboBoxEntreCalle1 = New System.Windows.Forms.ComboBox()
        Me.ComboBoxEntreCalle2 = New System.Windows.Forms.ComboBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.LabelTrabajador = New System.Windows.Forms.Label()
        Me.ComboBoxTrabajador = New System.Windows.Forms.ComboBox()
        Me.ButtonGuardar = New System.Windows.Forms.Button()
        CType(Me.DataGridViewReporteBaches, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyReporteBacheDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.My_ReporteBacheDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.REPORTESBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelFecha
        '
        Me.LabelFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelFecha.AutoSize = True
        Me.LabelFecha.Location = New System.Drawing.Point(430, 9)
        Me.LabelFecha.Name = "LabelFecha"
        Me.LabelFecha.Size = New System.Drawing.Size(139, 13)
        Me.LabelFecha.TabIndex = 0
        Me.LabelFecha.Text = "Fecha Actual : dd/MM/yyyy"
        Me.LabelFecha.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'TextBoxNombreUsuario
        '
        Me.TextBoxNombreUsuario.Enabled = False
        Me.TextBoxNombreUsuario.Location = New System.Drawing.Point(92, 3)
        Me.TextBoxNombreUsuario.MaxLength = 50
        Me.TextBoxNombreUsuario.Name = "TextBoxNombreUsuario"
        Me.TextBoxNombreUsuario.Size = New System.Drawing.Size(334, 20)
        Me.TextBoxNombreUsuario.TabIndex = 1
        Me.TextBoxNombreUsuario.TabStop = False
        '
        'LabelNombreUsuario
        '
        Me.LabelNombreUsuario.AutoSize = True
        Me.LabelNombreUsuario.Location = New System.Drawing.Point(12, 6)
        Me.LabelNombreUsuario.Name = "LabelNombreUsuario"
        Me.LabelNombreUsuario.Size = New System.Drawing.Size(83, 13)
        Me.LabelNombreUsuario.TabIndex = 2
        Me.LabelNombreUsuario.Text = "Nombre Usuario"
        '
        'LabelTelefono
        '
        Me.LabelTelefono.AutoSize = True
        Me.LabelTelefono.Location = New System.Drawing.Point(174, 59)
        Me.LabelTelefono.Name = "LabelTelefono"
        Me.LabelTelefono.Size = New System.Drawing.Size(64, 13)
        Me.LabelTelefono.TabIndex = 3
        Me.LabelTelefono.Text = "N° Telefono"
        '
        'TextBoxTelefono
        '
        Me.TextBoxTelefono.Location = New System.Drawing.Point(243, 56)
        Me.TextBoxTelefono.MaxLength = 12
        Me.TextBoxTelefono.Name = "TextBoxTelefono"
        Me.TextBoxTelefono.Size = New System.Drawing.Size(110, 20)
        Me.TextBoxTelefono.TabIndex = 1
        '
        'LabelCuadrilla
        '
        Me.LabelCuadrilla.AutoSize = True
        Me.LabelCuadrilla.Location = New System.Drawing.Point(31, 115)
        Me.LabelCuadrilla.Name = "LabelCuadrilla"
        Me.LabelCuadrilla.Size = New System.Drawing.Size(47, 13)
        Me.LabelCuadrilla.TabIndex = 5
        Me.LabelCuadrilla.Text = "Cuadrilla"
        '
        'LabelCalle
        '
        Me.LabelCalle.AutoSize = True
        Me.LabelCalle.Location = New System.Drawing.Point(412, 91)
        Me.LabelCalle.Name = "LabelCalle"
        Me.LabelCalle.Size = New System.Drawing.Size(30, 13)
        Me.LabelCalle.TabIndex = 7
        Me.LabelCalle.Text = "Calle"
        '
        'LabelEntreCalle1
        '
        Me.LabelEntreCalle1.AutoSize = True
        Me.LabelEntreCalle1.Location = New System.Drawing.Point(395, 115)
        Me.LabelEntreCalle1.Name = "LabelEntreCalle1"
        Me.LabelEntreCalle1.Size = New System.Drawing.Size(50, 13)
        Me.LabelEntreCalle1.TabIndex = 9
        Me.LabelEntreCalle1.Text = "% Calle 1"
        '
        'LabelEstatus
        '
        Me.LabelEstatus.AutoSize = True
        Me.LabelEstatus.Location = New System.Drawing.Point(33, 140)
        Me.LabelEstatus.Name = "LabelEstatus"
        Me.LabelEstatus.Size = New System.Drawing.Size(42, 13)
        Me.LabelEstatus.TabIndex = 11
        Me.LabelEstatus.Text = "Estatus"
        '
        'LabelEntreCalle2
        '
        Me.LabelEntreCalle2.AutoSize = True
        Me.LabelEntreCalle2.Location = New System.Drawing.Point(395, 141)
        Me.LabelEntreCalle2.Name = "LabelEntreCalle2"
        Me.LabelEntreCalle2.Size = New System.Drawing.Size(50, 13)
        Me.LabelEntreCalle2.TabIndex = 13
        Me.LabelEntreCalle2.Text = "% Calle 2"
        '
        'DataGridViewReporteBaches
        '
        Me.DataGridViewReporteBaches.AutoGenerateColumns = False
        Me.DataGridViewReporteBaches.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridViewReporteBaches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewReporteBaches.DataSource = Me.MyReporteBacheDataSetBindingSource
        Me.DataGridViewReporteBaches.Location = New System.Drawing.Point(16, 164)
        Me.DataGridViewReporteBaches.Name = "DataGridViewReporteBaches"
        Me.DataGridViewReporteBaches.ReadOnly = True
        Me.DataGridViewReporteBaches.Size = New System.Drawing.Size(556, 150)
        Me.DataGridViewReporteBaches.TabIndex = 15
        '
        'MyReporteBacheDataSetBindingSource
        '
        Me.MyReporteBacheDataSetBindingSource.DataSource = Me.My_ReporteBacheDataSet
        Me.MyReporteBacheDataSetBindingSource.Position = 0
        '
        'My_ReporteBacheDataSet
        '
        Me.My_ReporteBacheDataSet.DataSetName = "My_ReporteBacheDataSet"
        Me.My_ReporteBacheDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LabelTitulo
        '
        Me.LabelTitulo.AutoSize = True
        Me.LabelTitulo.Font = New System.Drawing.Font("Microsoft YaHei", 12.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTitulo.ForeColor = System.Drawing.Color.OrangeRed
        Me.LabelTitulo.Location = New System.Drawing.Point(88, 317)
        Me.LabelTitulo.Name = "LabelTitulo"
        Me.LabelTitulo.Size = New System.Drawing.Size(406, 24)
        Me.LabelTitulo.TabIndex = 16
        Me.LabelTitulo.Text = "Lista de Reportes de baches en la Fecha Actual"
        Me.LabelTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'LabelNombre
        '
        Me.LabelNombre.AutoSize = True
        Me.LabelNombre.Location = New System.Drawing.Point(19, 30)
        Me.LabelNombre.Name = "LabelNombre"
        Me.LabelNombre.Size = New System.Drawing.Size(44, 13)
        Me.LabelNombre.TabIndex = 17
        Me.LabelNombre.Text = "Nombre"
        '
        'TextBoxNombre
        '
        Me.TextBoxNombre.Enabled = False
        Me.TextBoxNombre.Location = New System.Drawing.Point(69, 27)
        Me.TextBoxNombre.Name = "TextBoxNombre"
        Me.TextBoxNombre.Size = New System.Drawing.Size(100, 20)
        Me.TextBoxNombre.TabIndex = 2
        Me.TextBoxNombre.TabStop = False
        '
        'TextBoxPaterno
        '
        Me.TextBoxPaterno.Enabled = False
        Me.TextBoxPaterno.Location = New System.Drawing.Point(225, 27)
        Me.TextBoxPaterno.Name = "TextBoxPaterno"
        Me.TextBoxPaterno.Size = New System.Drawing.Size(100, 20)
        Me.TextBoxPaterno.TabIndex = 19
        Me.TextBoxPaterno.TabStop = False
        '
        'TextBoxMaterno
        '
        Me.TextBoxMaterno.Enabled = False
        Me.TextBoxMaterno.Location = New System.Drawing.Point(383, 27)
        Me.TextBoxMaterno.Name = "TextBoxMaterno"
        Me.TextBoxMaterno.Size = New System.Drawing.Size(100, 20)
        Me.TextBoxMaterno.TabIndex = 20
        Me.TextBoxMaterno.TabStop = False
        '
        'LabelPaterno
        '
        Me.LabelPaterno.AutoSize = True
        Me.LabelPaterno.Location = New System.Drawing.Point(175, 30)
        Me.LabelPaterno.Name = "LabelPaterno"
        Me.LabelPaterno.Size = New System.Drawing.Size(44, 13)
        Me.LabelPaterno.TabIndex = 21
        Me.LabelPaterno.Text = "Paterno"
        '
        'LabelMaterno
        '
        Me.LabelMaterno.AutoSize = True
        Me.LabelMaterno.Location = New System.Drawing.Point(331, 30)
        Me.LabelMaterno.Name = "LabelMaterno"
        Me.LabelMaterno.Size = New System.Drawing.Size(46, 13)
        Me.LabelMaterno.TabIndex = 22
        Me.LabelMaterno.Text = "Materno"
        '
        'ComboBoxCuadrilla
        '
        Me.ComboBoxCuadrilla.FormattingEnabled = True
        Me.ComboBoxCuadrilla.Location = New System.Drawing.Point(81, 112)
        Me.ComboBoxCuadrilla.Name = "ComboBoxCuadrilla"
        Me.ComboBoxCuadrilla.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxCuadrilla.TabIndex = 2
        '
        'ComboBoxEstatus
        '
        Me.ComboBoxEstatus.FormattingEnabled = True
        Me.ComboBoxEstatus.Location = New System.Drawing.Point(81, 137)
        Me.ComboBoxEstatus.Name = "ComboBoxEstatus"
        Me.ComboBoxEstatus.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxEstatus.TabIndex = 3
        '
        'LabelEstado
        '
        Me.LabelEstado.AutoSize = True
        Me.LabelEstado.Location = New System.Drawing.Point(223, 91)
        Me.LabelEstado.Name = "LabelEstado"
        Me.LabelEstado.Size = New System.Drawing.Size(40, 13)
        Me.LabelEstado.TabIndex = 25
        Me.LabelEstado.Text = "Estado"
        '
        'ComboBoxEstados
        '
        Me.ComboBoxEstados.FormattingEnabled = True
        Me.ComboBoxEstados.Location = New System.Drawing.Point(269, 87)
        Me.ComboBoxEstados.Name = "ComboBoxEstados"
        Me.ComboBoxEstados.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxEstados.TabIndex = 4
        '
        'LabelMunicipio
        '
        Me.LabelMunicipio.AutoSize = True
        Me.LabelMunicipio.Location = New System.Drawing.Point(211, 115)
        Me.LabelMunicipio.Name = "LabelMunicipio"
        Me.LabelMunicipio.Size = New System.Drawing.Size(52, 13)
        Me.LabelMunicipio.TabIndex = 27
        Me.LabelMunicipio.Text = "Municipio"
        '
        'ComboBoxMunicipios
        '
        Me.ComboBoxMunicipios.FormattingEnabled = True
        Me.ComboBoxMunicipios.Location = New System.Drawing.Point(269, 112)
        Me.ComboBoxMunicipios.Name = "ComboBoxMunicipios"
        Me.ComboBoxMunicipios.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxMunicipios.TabIndex = 5
        '
        'ComboBoxColonias
        '
        Me.ComboBoxColonias.FormattingEnabled = True
        Me.ComboBoxColonias.Location = New System.Drawing.Point(268, 138)
        Me.ComboBoxColonias.Name = "ComboBoxColonias"
        Me.ComboBoxColonias.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxColonias.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(216, 141)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 30
        Me.Label1.Text = "Colonias"
        '
        'ComboBoxCalle
        '
        Me.ComboBoxCalle.FormattingEnabled = True
        Me.ComboBoxCalle.Location = New System.Drawing.Point(448, 88)
        Me.ComboBoxCalle.Name = "ComboBoxCalle"
        Me.ComboBoxCalle.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxCalle.TabIndex = 7
        '
        'REPORTESBindingSource
        '
        Me.REPORTESBindingSource.DataMember = "REPORTES"
        Me.REPORTESBindingSource.DataSource = Me.MyReporteBacheDataSetBindingSource
        '
        'REPORTESTableAdapter
        '
        Me.REPORTESTableAdapter.ClearBeforeFill = True
        '
        'ComboBoxEntreCalle1
        '
        Me.ComboBoxEntreCalle1.FormattingEnabled = True
        Me.ComboBoxEntreCalle1.Location = New System.Drawing.Point(448, 112)
        Me.ComboBoxEntreCalle1.Name = "ComboBoxEntreCalle1"
        Me.ComboBoxEntreCalle1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxEntreCalle1.TabIndex = 8
        '
        'ComboBoxEntreCalle2
        '
        Me.ComboBoxEntreCalle2.FormattingEnabled = True
        Me.ComboBoxEntreCalle2.Location = New System.Drawing.Point(448, 137)
        Me.ComboBoxEntreCalle2.Name = "ComboBoxEntreCalle2"
        Me.ComboBoxEntreCalle2.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxEntreCalle2.TabIndex = 9
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'LabelTrabajador
        '
        Me.LabelTrabajador.AutoSize = True
        Me.LabelTrabajador.Location = New System.Drawing.Point(20, 91)
        Me.LabelTrabajador.Name = "LabelTrabajador"
        Me.LabelTrabajador.Size = New System.Drawing.Size(58, 13)
        Me.LabelTrabajador.TabIndex = 31
        Me.LabelTrabajador.Text = "Trabajador"
        '
        'ComboBoxTrabajador
        '
        Me.ComboBoxTrabajador.FormattingEnabled = True
        Me.ComboBoxTrabajador.Location = New System.Drawing.Point(81, 87)
        Me.ComboBoxTrabajador.Name = "ComboBoxTrabajador"
        Me.ComboBoxTrabajador.Size = New System.Drawing.Size(121, 21)
        Me.ComboBoxTrabajador.TabIndex = 32
        '
        'ButtonGuardar
        '
        Me.ButtonGuardar.Location = New System.Drawing.Point(494, 53)
        Me.ButtonGuardar.Name = "ButtonGuardar"
        Me.ButtonGuardar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonGuardar.TabIndex = 33
        Me.ButtonGuardar.Text = "Guardar"
        Me.ButtonGuardar.UseVisualStyleBackColor = True
        '
        'VentanaReporteDeBaches
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(581, 350)
        Me.Controls.Add(Me.ButtonGuardar)
        Me.Controls.Add(Me.ComboBoxTrabajador)
        Me.Controls.Add(Me.LabelTrabajador)
        Me.Controls.Add(Me.ComboBoxEntreCalle2)
        Me.Controls.Add(Me.ComboBoxEntreCalle1)
        Me.Controls.Add(Me.ComboBoxCalle)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ComboBoxColonias)
        Me.Controls.Add(Me.ComboBoxMunicipios)
        Me.Controls.Add(Me.LabelMunicipio)
        Me.Controls.Add(Me.ComboBoxEstados)
        Me.Controls.Add(Me.LabelEstado)
        Me.Controls.Add(Me.ComboBoxEstatus)
        Me.Controls.Add(Me.ComboBoxCuadrilla)
        Me.Controls.Add(Me.LabelMaterno)
        Me.Controls.Add(Me.LabelPaterno)
        Me.Controls.Add(Me.TextBoxMaterno)
        Me.Controls.Add(Me.TextBoxPaterno)
        Me.Controls.Add(Me.TextBoxNombre)
        Me.Controls.Add(Me.LabelNombre)
        Me.Controls.Add(Me.LabelTitulo)
        Me.Controls.Add(Me.DataGridViewReporteBaches)
        Me.Controls.Add(Me.LabelEntreCalle2)
        Me.Controls.Add(Me.LabelEstatus)
        Me.Controls.Add(Me.LabelEntreCalle1)
        Me.Controls.Add(Me.LabelCalle)
        Me.Controls.Add(Me.LabelCuadrilla)
        Me.Controls.Add(Me.TextBoxTelefono)
        Me.Controls.Add(Me.LabelTelefono)
        Me.Controls.Add(Me.LabelNombreUsuario)
        Me.Controls.Add(Me.TextBoxNombreUsuario)
        Me.Controls.Add(Me.LabelFecha)
        Me.Name = "VentanaReporteDeBaches"
        Me.Text = "Reporte de Baches"
        CType(Me.DataGridViewReporteBaches, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyReporteBacheDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.My_ReporteBacheDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.REPORTESBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelFecha As Label
    Friend WithEvents TextBoxNombreUsuario As TextBox
    Friend WithEvents LabelNombreUsuario As Label
    Friend WithEvents LabelTelefono As Label
    Friend WithEvents TextBoxTelefono As TextBox
    Friend WithEvents LabelCuadrilla As Label
    Friend WithEvents LabelCalle As Label
    Friend WithEvents LabelEntreCalle1 As Label
    Friend WithEvents LabelEstatus As Label
    Friend WithEvents LabelEntreCalle2 As Label
    Friend WithEvents DataGridViewReporteBaches As DataGridView
    Friend WithEvents MyReporteBacheDataSetBindingSource As BindingSource
    Friend WithEvents My_ReporteBacheDataSet As My_ReporteBacheDataSet
    Friend WithEvents LabelTitulo As Label
    Friend WithEvents LabelNombre As Label
    Friend WithEvents TextBoxNombre As TextBox
    Friend WithEvents TextBoxPaterno As TextBox
    Friend WithEvents TextBoxMaterno As TextBox
    Friend WithEvents LabelPaterno As Label
    Friend WithEvents LabelMaterno As Label
    Friend WithEvents ComboBoxCuadrilla As ComboBox
    Friend WithEvents ComboBoxEstatus As ComboBox
    Friend WithEvents LabelEstado As Label
    Friend WithEvents ComboBoxEstados As ComboBox
    Friend WithEvents LabelMunicipio As Label
    Friend WithEvents ComboBoxMunicipios As ComboBox
    Friend WithEvents ComboBoxColonias As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ComboBoxCalle As ComboBox
    Friend WithEvents REPORTESBindingSource As BindingSource
    Friend WithEvents REPORTESTableAdapter As My_ReporteBacheDataSetTableAdapters.REPORTESTableAdapter
    Friend WithEvents ComboBoxEntreCalle1 As ComboBox
    Friend WithEvents ComboBoxEntreCalle2 As ComboBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents LabelTrabajador As Label
    Friend WithEvents ComboBoxTrabajador As ComboBox
    Friend WithEvents ButtonGuardar As Button
End Class
