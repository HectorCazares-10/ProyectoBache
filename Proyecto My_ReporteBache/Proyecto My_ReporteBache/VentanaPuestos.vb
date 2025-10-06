Imports System.Data.SqlClient

Public Class VentanaPuestos

    ' Cadena de conexion
    Dim conexion As New SqlConnection("Server=DESKTOP-5MKI08T\SQLEXPRESS;Database=My_ReporteBache;Integrated Security=True")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: esta línea de código carga datos en la tabla 'My_ReporteBacheDataSet.PUESTO' Puede moverla o quitarla según sea necesario.
        Me.PUESTOTableAdapter.Fill(Me.My_ReporteBacheDataSet.PUESTO)

        CargarDatos()
    End Sub

    Private Sub CargarDatos()
        Try
            Dim consulta As String = "SELECT * FROM Puesto"
            Dim adaptador As New SqlDataAdapter(consulta, conexion)
            Dim tabla As New DataTable()

            conexion.Open()
            adaptador.Fill(tabla)
            conexion.Close()

            ' Asignar la tabla al DataGridView
            DataGridViewPuestos.DataSource = tabla

            ' Habilitar la generacion automatica de columnas
            DataGridViewPuestos.AutoGenerateColumns = True
        Catch ex As Exception
            MessageBox.Show("Error al cargar los datos: " & ex.Message)
        End Try
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles LabelPuestos.Click

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub DataGridView1_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPuestos.CellClick
        ' Verifica que el usuario no haya hecho click en el encabezado
        If e.RowIndex >= 0 Then
            Dim filaSeleccionada As DataGridViewRow = DataGridViewPuestos.Rows(e.RowIndex)

            ' Se asignan los valores de las celdas a los textbox correspondientes.
            TextBoxId_Puesto.Text = filaSeleccionada.Cells(0).Value.ToString()
            TextBoxNombre.Text = filaSeleccionada.Cells(1).Value.ToString()

        End If
    End Sub

    Private Sub FillByToolStripButton_Click(sender As Object, e As EventArgs)
        Try
            Me.PUESTOTableAdapter.Fill(Me.My_ReporteBacheDataSet.PUESTO)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub LimpiarCampos()
        TextBoxNombre.Clear()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles ButtonIngresar.Click
        Try

            If TextBoxId_Puesto.Text <> "" Then
                MessageBox.Show("El campo ID no es necesario, ya que se genera automaticamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TextBoxId_Puesto.Clear()
                Exit Sub
            End If

            ' Validar si los campos estan vacios
            If TextBoxNombre.Text = "" Then
                MessageBox.Show("El campo son 'Nombre' es obligatorios.")
                Exit Sub
            End If

            ' Consulta de insercion
            Dim consulta As String = "INSERT INTO Puesto (Nombre) VALUES (@Nombre)"
            Dim comando As New SqlCommand(consulta, conexion)

            ' Agregar los parámetros
            comando.Parameters.AddWithValue("@Nombre", TextBoxNombre.Text)

            ' Ejecutar la consulta
            conexion.Open()
            comando.ExecuteNonQuery()
            conexion.Close()

            MessageBox.Show("Registro insertado correctamente.")
            CargarDatos()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al insertar el registro: " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles ButtonEliminar.Click
        Try
            ' Validar que el ID no este vacio
            If TextBoxId_Puesto.Text = "" Then
                MessageBox.Show("Debe ingresar un ID para eliminar un registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Convertir el ID a un entero
            Dim idPuesto As Integer = Convert.ToInt32(TextBoxId_Puesto.Text)
            If Not Integer.TryParse(TextBoxId_Puesto.Text, idPuesto) Then
                MessageBox.Show("El ID debe ser un número valido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Verificar si el ID existe en la tabla hija
            Dim consultaVerificar As String = "SELECT COUNT(*) FROM Trabajador WHERE Puesto_Id_Puesto = @Id_Puesto"
            Dim comandoVerificar As New SqlCommand(consultaVerificar, conexion)
            comandoVerificar.Parameters.AddWithValue("@Id_Puesto", idPuesto)

            conexion.Open()
            Dim existeEnHija As Integer = Convert.ToInt32(comandoVerificar.ExecuteScalar())
            conexion.Close()

            ' Si el ID existe en la tabla hija (Trabajador), mostrar un error
            If existeEnHija > 0 Then
                MessageBox.Show("No se puede eliminar el registro porque está en uso en otra tabla.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Confirmacion antes de eliminar
            Dim confirmacion As DialogResult = MessageBox.Show("¿Esta seguro que desea eliminar este registro?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If confirmacion = DialogResult.No Then
                Exit Sub
            End If

            ' Consulta para eliminar el registro
            Dim consulta As String = "DELETE FROM Puesto WHERE Id_Puesto = @Id_Puesto"
            Dim comando As New SqlCommand(consulta, conexion)

            ' Agregar el parámetro
            comando.Parameters.AddWithValue("@Id_Puesto", Convert.ToInt32(TextBoxId_Puesto.Text))

            ' Ejectuar la consulta
            conexion.Open()
            Dim filasAfectadas As Integer = comando.ExecuteNonQuery()
            conexion.Close()

            ' Verificar si se eliminó correctamente el registro
            If filasAfectadas > 0 Then
                MessageBox.Show("Registro eliminado correctamente.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarDatos()
                LimpiarCampos()
            Else
                MessageBox.Show("No se encontró un registro con ese ID.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar el registro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonModificar_Click(sender As Object, e As EventArgs) Handles ButtonModificar.Click
        Try
            ' Validar si los campos estan vacios
            If TextBoxId_Puesto.Text = "" Then
                MessageBox.Show("Debe ingresar un ID para modificar un registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If TextBoxNombre.Text = "" Then
                MessageBox.Show("Todos los campos son obligatorios para la modificación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Consulta de actualizacion
            Dim consulta As String = "UPDATE Puesto SET Nombre = @Nombre WHERE Id_Puesto = @Id_Puesto"
            Dim comando As New SqlCommand(consulta, conexion)

            ' Agregar parametros
            comando.Parameters.AddWithValue("@Id_Puesto", Convert.ToInt32(TextBoxId_Puesto.Text))
            comando.Parameters.AddWithValue("@Nombre", TextBoxNombre.Text)

            ' Ejecutar la consulta
            conexion.Open()
            Dim filasAfectadas As Integer = comando.ExecuteNonQuery()
            conexion.Close()

            ' Verificar si el registro fue actualizacion
            If filasAfectadas > 0 Then
                MessageBox.Show("Registro modificado correctamente.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarDatos()
                LimpiarCampos()
            Else
                MessageBox.Show("No se encontró un registro con ese ID", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al modificar el registro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub TextBoxId_Puesto_TextChanged(sender As Object, e As EventArgs) Handles TextBoxId_Puesto.TextChanged
        ' Verificar que el usuario ha ingresado un ID
        If TextBoxId_Puesto.Text.Trim() <> "" Then
            Dim conexion As New SqlConnection("Server=DESKTOP-5MKI08T\SQLEXPRESS;Database=My_ReporteBache;Integrated Security=True")
            Dim comando As New SqlCommand("SELECT Id_Puesto, Nombre FROM Puesto WHERE Id_Puesto = @ID", conexion)
            comando.Parameters.AddWithValue("@ID", TextBoxId_Puesto.Text())

            Try
                conexion.Open()
                Dim lector As SqlDataReader = comando.ExecuteReader()

                If lector.Read() Then
                    ' Rellenar los Textbox con los datos
                    TextBoxId_Puesto.Text = lector("Id_Puesto").ToString()
                    TextBoxNombre.Text = lector("Nombre").ToString()
                End If

                lector.Close()
                conexion.Close()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        Else
            ' Si el textbox esta vacio, limpiar los demas campos
            TextBoxId_Puesto.Clear()
            TextBoxNombre.Clear()
        End If
    End Sub

    Private Sub TextBoxNombre_TextChanged(sender As Object, e As EventArgs) Handles TextBoxNombre.TextChanged

    End Sub

    Private Sub DataGridViewPuestos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPuestos.CellContentClick

    End Sub
End Class