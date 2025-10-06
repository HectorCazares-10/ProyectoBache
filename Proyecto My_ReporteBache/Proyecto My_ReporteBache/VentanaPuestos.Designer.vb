<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class VentanaPuestos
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
        Me.components = New System.ComponentModel.Container()
        Me.LabelPuestos = New System.Windows.Forms.Label()
        Me.DataGridViewPuestos = New System.Windows.Forms.DataGridView()
        Me.IDPUESTODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NOMBREDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PUESTOBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.My_ReporteBacheDataSet = New Proyecto_My_ReporteBache.My_ReporteBacheDataSet()
        Me.PUESTOTableAdapter = New Proyecto_My_ReporteBache.My_ReporteBacheDataSetTableAdapters.PUESTOTableAdapter()
        Me.LabelNombre = New System.Windows.Forms.Label()
        Me.TextBoxNombre = New System.Windows.Forms.TextBox()
        Me.ButtonIngresar = New System.Windows.Forms.Button()
        Me.ButtonModificar = New System.Windows.Forms.Button()
        Me.ButtonEliminar = New System.Windows.Forms.Button()
        Me.LabelId_Puesto = New System.Windows.Forms.Label()
        Me.TextBoxId_Puesto = New System.Windows.Forms.TextBox()
        CType(Me.DataGridViewPuestos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PUESTOBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.My_ReporteBacheDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelPuestos
        '
        Me.LabelPuestos.AllowDrop = True
        Me.LabelPuestos.AutoSize = True
        Me.LabelPuestos.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelPuestos.Location = New System.Drawing.Point(87, 9)
        Me.LabelPuestos.Name = "LabelPuestos"
        Me.LabelPuestos.Size = New System.Drawing.Size(85, 20)
        Me.LabelPuestos.TabIndex = 1
        Me.LabelPuestos.Text = "PUESTOS"
        '
        'DataGridViewPuestos
        '
        Me.DataGridViewPuestos.AutoGenerateColumns = False
        Me.DataGridViewPuestos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewPuestos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDPUESTODataGridViewTextBoxColumn, Me.NOMBREDataGridViewTextBoxColumn})
        Me.DataGridViewPuestos.DataSource = Me.PUESTOBindingSource
        Me.DataGridViewPuestos.Location = New System.Drawing.Point(263, 9)
        Me.DataGridViewPuestos.Name = "DataGridViewPuestos"
        Me.DataGridViewPuestos.Size = New System.Drawing.Size(373, 251)
        Me.DataGridViewPuestos.TabIndex = 6
        '
        'IDPUESTODataGridViewTextBoxColumn
        '
        Me.IDPUESTODataGridViewTextBoxColumn.DataPropertyName = "ID_PUESTO"
        Me.IDPUESTODataGridViewTextBoxColumn.HeaderText = "ID_PUESTO"
        Me.IDPUESTODataGridViewTextBoxColumn.Name = "IDPUESTODataGridViewTextBoxColumn"
        Me.IDPUESTODataGridViewTextBoxColumn.ReadOnly = True
        Me.IDPUESTODataGridViewTextBoxColumn.Width = 80
        '
        'NOMBREDataGridViewTextBoxColumn
        '
        Me.NOMBREDataGridViewTextBoxColumn.DataPropertyName = "NOMBRE"
        Me.NOMBREDataGridViewTextBoxColumn.HeaderText = "NOMBRE"
        Me.NOMBREDataGridViewTextBoxColumn.Name = "NOMBREDataGridViewTextBoxColumn"
        Me.NOMBREDataGridViewTextBoxColumn.Width = 250
        '
        'PUESTOBindingSource
        '
        Me.PUESTOBindingSource.DataMember = "PUESTO"
        Me.PUESTOBindingSource.DataSource = Me.My_ReporteBacheDataSet
        '
        'My_ReporteBacheDataSet
        '
        Me.My_ReporteBacheDataSet.DataSetName = "My_ReporteBacheDataSet"
        Me.My_ReporteBacheDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PUESTOTableAdapter
        '
        Me.PUESTOTableAdapter.ClearBeforeFill = True
        '
        'LabelNombre
        '
        Me.LabelNombre.AutoSize = True
        Me.LabelNombre.Location = New System.Drawing.Point(22, 76)
        Me.LabelNombre.Name = "LabelNombre"
        Me.LabelNombre.Size = New System.Drawing.Size(47, 13)
        Me.LabelNombre.TabIndex = 5
        Me.LabelNombre.Text = "Nombre:"
        '
        'TextBoxNombre
        '
        Me.TextBoxNombre.Location = New System.Drawing.Point(75, 73)
        Me.TextBoxNombre.MaxLength = 50
        Me.TextBoxNombre.Name = "TextBoxNombre"
        Me.TextBoxNombre.Size = New System.Drawing.Size(182, 20)
        Me.TextBoxNombre.TabIndex = 1
        '
        'ButtonIngresar
        '
        Me.ButtonIngresar.Location = New System.Drawing.Point(20, 99)
        Me.ButtonIngresar.Name = "ButtonIngresar"
        Me.ButtonIngresar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonIngresar.TabIndex = 3
        Me.ButtonIngresar.Text = "Agregar"
        Me.ButtonIngresar.UseVisualStyleBackColor = True
        '
        'ButtonModificar
        '
        Me.ButtonModificar.Location = New System.Drawing.Point(101, 99)
        Me.ButtonModificar.Name = "ButtonModificar"
        Me.ButtonModificar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonModificar.TabIndex = 4
        Me.ButtonModificar.Text = "Modificar"
        Me.ButtonModificar.UseVisualStyleBackColor = True
        '
        'ButtonEliminar
        '
        Me.ButtonEliminar.Location = New System.Drawing.Point(182, 99)
        Me.ButtonEliminar.Name = "ButtonEliminar"
        Me.ButtonEliminar.Size = New System.Drawing.Size(75, 23)
        Me.ButtonEliminar.TabIndex = 5
        Me.ButtonEliminar.Text = "Eliminar"
        Me.ButtonEliminar.UseVisualStyleBackColor = True
        '
        'LabelId_Puesto
        '
        Me.LabelId_Puesto.AutoSize = True
        Me.LabelId_Puesto.Location = New System.Drawing.Point(12, 51)
        Me.LabelId_Puesto.Name = "LabelId_Puesto"
        Me.LabelId_Puesto.Size = New System.Drawing.Size(57, 13)
        Me.LabelId_Puesto.TabIndex = 10
        Me.LabelId_Puesto.Text = "ID Puesto:"
        '
        'TextBoxId_Puesto
        '
        Me.TextBoxId_Puesto.Location = New System.Drawing.Point(75, 48)
        Me.TextBoxId_Puesto.MaxLength = 5
        Me.TextBoxId_Puesto.Name = "TextBoxId_Puesto"
        Me.TextBoxId_Puesto.Size = New System.Drawing.Size(182, 20)
        Me.TextBoxId_Puesto.TabIndex = 0
        '
        'VentanaPuestos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(655, 275)
        Me.Controls.Add(Me.TextBoxId_Puesto)
        Me.Controls.Add(Me.LabelId_Puesto)
        Me.Controls.Add(Me.ButtonEliminar)
        Me.Controls.Add(Me.ButtonModificar)
        Me.Controls.Add(Me.ButtonIngresar)
        Me.Controls.Add(Me.TextBoxNombre)
        Me.Controls.Add(Me.LabelNombre)
        Me.Controls.Add(Me.DataGridViewPuestos)
        Me.Controls.Add(Me.LabelPuestos)
        Me.Name = "VentanaPuestos"
        Me.Text = "Puestos"
        CType(Me.DataGridViewPuestos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PUESTOBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.My_ReporteBacheDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LabelPuestos As Label
    Friend WithEvents DataGridViewPuestos As DataGridView
    Friend WithEvents My_ReporteBacheDataSet As My_ReporteBacheDataSet
    Friend WithEvents PUESTOBindingSource As BindingSource
    Friend WithEvents PUESTOTableAdapter As My_ReporteBacheDataSetTableAdapters.PUESTOTableAdapter
    Friend WithEvents IDPUESTODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NOMBREDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LabelNombre As Label
    Friend WithEvents TextBoxNombre As TextBox
    Friend WithEvents ButtonIngresar As Button
    Friend WithEvents ButtonModificar As Button
    Friend WithEvents ButtonEliminar As Button
    Friend WithEvents LabelId_Puesto As Label
    Friend WithEvents TextBoxId_Puesto As TextBox
End Class
