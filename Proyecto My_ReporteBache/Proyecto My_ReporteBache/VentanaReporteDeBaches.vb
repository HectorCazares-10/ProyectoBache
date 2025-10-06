
Imports System.Data.SqlClient
Public Class VentanaReporteDeBaches

    Public NombreUsuario As String
    Public Property IDRecepcionista As Integer
    Private Sub VentanaReporteDeBaches_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: esta línea de código carga datos en la tabla 'My_ReporteBacheDataSet.REPORTES' Puede moverla o quitarla según sea necesario.
        Me.REPORTESTableAdapter.Fill(Me.My_ReporteBacheDataSet.REPORTES)
        LabelFecha.Text = "Fecha actual: " & DateTime.Now.ToString("dd/MM/yyyy") ' Mostrar la fecha actual
        TextBoxNombreUsuario.Text = NombreUsuario ' Mostrar el Nombre
        CargarNombres() ' Mostar el nombre del recepcionista logeado
        CargarReportes() ' Mostar los reportes de la fecha actual
        CargarComboBoxTrabajadores()
        CargarComboBoxCuadrillas()
        CargarComboBoxEstatus()
        CargarComboBoxEstados()

    End Sub


    Private Sub CargarReportes()
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "
        SELECT 
            C.TELEFONO AS Telefono,
            Q.NOMBRE AS Cuadrilla,
            CA.NOMBRE AS Calle,
            E.ESTATUS AS Estatus
        FROM REPORTES R
        JOIN CIUDADANOS C ON R.CIUDADANOS_TELEFONO = C.TELEFONO
        JOIN TRABAJADOR T ON R.TRABAJADOR_ID_TRABAJADOR = T.ID_TRABAJADOR
        JOIN CUADRILLA Q ON T.CUADRILLA_ID_CUADRILLA = Q.ID_CUADRILLA
        JOIN CALLE CA ON R.CALLE_ID_CALLE = CA.ID_CALLE
        JOIN ESTATUS E ON R.ESTATUS_ID_ESTATUS = E.ID_ESTATUS
        JOIN COLONIAS CO ON CA.COLONIAS_ID_COLONIA = CO.ID_COLONIA
        JOIN MUNICIPIOS M ON CO.MUNICIPIOS_ID_MUNICIPIO = M.ID_MUNICIPIO
        JOIN ESTADOS ES ON M.ESTADOS_ID_ESTADO = ES.ID_ESTADO
        ORDER BY C.TELEFONO ASC    "
        ' 'HERE CONVERT(DATE, R.FECHA_HORA) = CONVERT(DATE, GETDATE());


        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        Dim tabla As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tabla)
            DataGridViewReporteBaches.DataSource = tabla
            ' Habilitar la generacion automatica de columnas
            DataGridViewReporteBaches.AutoGenerateColumns = True
        Catch ex As Exception
            MessageBox.Show("Error al cargar los datos: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub CargarNombres()
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")


        Dim comando As New SqlCommand("SELECT NOMBRE, PATERNO, MATERNO FROM RECEPCIONISTA WHERE ID_RECEPCIONISTA = @Id", conexion)
        Dim comandoID As New SqlCommand("SELECT ID_RECEPCIONISTA FROM RECEPCIONISTA WHERE NOMBRE_USUARIO = @Usuario", conexion)
        comandoID.Parameters.AddWithValue("@Usuario", NombreUsuario)
        comando.Parameters.AddWithValue("@Id", NombreUsuario)

        Try
            conexion.Open()
            Dim idRecepcionista As Integer = -1
            Dim lectorID As SqlDataReader = comandoID.ExecuteReader()

            If lectorID.Read() Then
                idRecepcionista = CInt(lectorID("ID_RECEPCIONISTA"))
            Else
                MessageBox.Show("No se encontró el usuario.")
                lectorID.Close()
                Exit Sub
            End If
            lectorID.Close()

            ' Ahora obtener los datos personales
            Dim comandoDatos As New SqlCommand("SELECT NOMBRE, PATERNO, MATERNO FROM RECEPCIONISTA WHERE ID_RECEPCIONISTA = @Id", conexion)
            comandoDatos.Parameters.AddWithValue("@Id", idRecepcionista)

            Dim lectorDatos As SqlDataReader = comandoDatos.ExecuteReader()
            If lectorDatos.Read() Then
                TextBoxNombre.Text = lectorDatos("NOMBRE").ToString()
                TextBoxPaterno.Text = lectorDatos("PATERNO").ToString()
                TextBoxMaterno.Text = lectorDatos("MATERNO").ToString()
            End If
            lectorDatos.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conexion.Close()
        End Try

    End Sub

    Private Sub CargarComboBoxTrabajadores()
        Try
            Using conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
                Dim consulta As String = "SELECT ID_TRABAJADOR, NOMBRE FROM TRABAJADOR"
                Dim adaptador As New SqlDataAdapter(consulta, conexion)
                Dim tabla As New DataTable()
                adaptador.Fill(tabla)

                ComboBoxTrabajador.DataSource = tabla
                ComboBoxTrabajador.DisplayMember = "NOMBRE"
                ComboBoxTrabajador.ValueMember = "ID_TRABAJADOR"
                ComboBoxTrabajador.SelectedIndex = -1
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar los trabajadores: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarComboBoxCuadrillas()
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "SELECT ID_CUADRILLA, NOMBRE FROM CUADRILLA"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        Dim tabla As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tabla)

            ComboBoxCuadrilla.DataSource = tabla
            ComboBoxCuadrilla.DisplayMember = "NOMBRE"        ' Lo que se muestra en la lista
            ComboBoxCuadrilla.ValueMember = "ID_CUADRILLA"    ' El valor real asociado

        Catch ex As Exception
            MessageBox.Show("Error al cargar cuadrillas: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub CargarComboBoxEstatus()
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "SELECT ID_ESTATUS, ESTATUS FROM ESTATUS"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        Dim tabla As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tabla)

            ComboBoxEstatus.DataSource = tabla
            ComboBoxEstatus.DisplayMember = "ESTATUS"        ' Lo que se muestra
            ComboBoxEstatus.ValueMember = "ID_ESTATUS"       ' Lo que se guarda

        Catch ex As Exception
            MessageBox.Show("Error al cargar estatus: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub CargarComboBoxEstados()
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "SELECT ID_ESTADO, NOMBRE FROM ESTADOS"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        Dim tabla As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tabla)
            conexion.Close()

            ComboBoxEstados.DataSource = tabla
            ComboBoxEstados.DisplayMember = "NOMBRE"
            ComboBoxEstados.ValueMember = "ID_ESTADO"
            ComboBoxEstados.SelectedIndex = -1 ' Para que no seleccione nada al iniciar
        Catch ex As Exception
            MessageBox.Show("Error al cargar los estados: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarComboBoxMunicipios(idEstado As Integer)
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "SELECT ID_MUNICIPIO, NOMBRE FROM MUNICIPIOS WHERE ESTADOS_ID_ESTADO = @idEstado"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        adaptador.SelectCommand.Parameters.AddWithValue("@idEstado", idEstado)
        Dim tabla As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tabla)
            conexion.Close()

            ComboBoxMunicipios.DataSource = tabla
            ComboBoxMunicipios.DisplayMember = "NOMBRE"
            ComboBoxMunicipios.ValueMember = "ID_MUNICIPIO"
            ComboBoxMunicipios.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar los municipios: " & ex.Message)
        End Try

    End Sub

    Private Sub CargarComboBoxColonias(idMunicipio As Integer)
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "SELECT ID_COLONIA, NOMBRE FROM COLONIAS WHERE MUNICIPIOS_ID_MUNICIPIO = @idMunicipio"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        adaptador.SelectCommand.Parameters.AddWithValue("@idMunicipio", idMunicipio)
        Dim tabla As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tabla)
            conexion.Close()

            ComboBoxColonias.DataSource = tabla
            ComboBoxColonias.DisplayMember = "NOMBRE"
            ComboBoxColonias.ValueMember = "ID_COLONIA"
            ComboBoxColonias.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar las colonias: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarComboBoxCalles(idColonia As Integer)
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "SELECT ID_CALLE, NOMBRE FROM CALLE WHERE COLONIAS_ID_COLONIA = @idColonia"
        Dim adaptador As New SqlDataAdapter(consulta, conexion)
        adaptador.SelectCommand.Parameters.AddWithValue("@idColonia", idColonia)
        Dim tablaOriginal As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tablaOriginal)
            Dim tablaCalle As DataTable = tablaOriginal.Copy()
            Dim tablaEntreCalle1 As DataTable = tablaOriginal.Copy()
            Dim tablaEntreCalle2 As DataTable = tablaOriginal.Copy()


            ComboBoxCalle.DataSource = tablaCalle
            ComboBoxCalle.DisplayMember = "NOMBRE"
            ComboBoxCalle.ValueMember = "ID_CALLE"
            ComboBoxCalle.SelectedIndex = -1

            ComboBoxEntreCalle1.DataSource = tablaEntreCalle1
            ComboBoxEntreCalle1.DisplayMember = "NOMBRE"
            ComboBoxEntreCalle1.ValueMember = "ID_CALLE"
            ComboBoxEntreCalle1.SelectedIndex = -1

            ComboBoxEntreCalle2.DataSource = tablaEntreCalle2
            ComboBoxEntreCalle2.DisplayMember = "NOMBRE"
            ComboBoxEntreCalle2.ValueMember = "ID_CALLE"
            ComboBoxEntreCalle2.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Error al cargar las calles: " & ex.Message)
        End Try
    End Sub

    Private Sub ActualizarDataGridView()
        Dim conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
        Dim consulta As String = "
        SELECT 
            C.TELEFONO AS Telefono,
            Q.NOMBRE AS Cuadrilla,
            CA.NOMBRE AS Calle,
            E.ESTATUS AS Estatus
        FROM REPORTES R
        JOIN CIUDADANOS C ON R.CIUDADANOS_TELEFONO = C.TELEFONO
        JOIN TRABAJADOR T ON R.TRABAJADOR_ID_TRABAJADOR = T.ID_TRABAJADOR
        JOIN CUADRILLA Q ON T.CUADRILLA_ID_CUADRILLA = Q.ID_CUADRILLA
        JOIN CALLE CA ON R.CALLE_ID_CALLE = CA.ID_CALLE
        JOIN ESTATUS E ON R.ESTATUS_ID_ESTATUS = E.ID_ESTATUS
        JOIN COLONIAS CO ON CA.COLONIA_ID_COLONIA = CO.ID_COLONIA
        JOIN MUNICIPIO M ON CO.MUNICIPIO_ID_MUNICIPIO = M.ID_MUNICIPIO
        JOIN ESTADO ES ON M.ESTADO_ID_ESTADO = ES.ID_ESTADO
        ORDER BY CA.NOMBRE ASC "

        ' Agregar filtros
        If ComboBoxEstados.SelectedIndex <> -1 Then
            consulta &= " AND ES.ID_ESTADO = @Estado"
        End If
        If ComboBoxMunicipios.SelectedIndex <> -1 Then
            consulta &= " AND M.ID_MUNICIPIO = @Municipio"
        End If
        If ComboBoxColonias.SelectedIndex <> -1 Then
            consulta &= " AND CO.ID_COLONIA = @Colonia"
        End If
        If ComboBoxCalle.SelectedIndex <> -1 Then
            consulta &= " AND CA.ID_CALLE = @Calle"
        End If


        Dim comando As New SqlCommand(consulta, conexion)

        If ComboBoxEstados.SelectedIndex <> -1 Then
            comando.Parameters.AddWithValue("@Estado", ComboBoxEstados.SelectedValue)
        End If
        If ComboBoxMunicipios.SelectedIndex <> -1 Then
            comando.Parameters.AddWithValue("@Municipio", ComboBoxMunicipios.SelectedValue)
        End If
        If ComboBoxColonias.SelectedIndex <> -1 Then
            comando.Parameters.AddWithValue("@Colonia", ComboBoxColonias.SelectedValue)
        End If
        If ComboBoxCalle.SelectedIndex <> -1 Then
            comando.Parameters.AddWithValue("@Calle", ComboBoxCalle.SelectedValue)
        End If

        Dim adaptador As New SqlDataAdapter(comando)
        Dim tabla As New DataTable()

        Try
            conexion.Open()
            adaptador.Fill(tabla)
            DataGridViewReporteBaches.DataSource = tabla
        Catch ex As Exception
            MessageBox.Show("Error al cargar los datos filtrados: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub DataGridViewReporteBaches_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridViewReporteBaches.SelectionChanged
        If DataGridViewReporteBaches.SelectedRows.Count > 0 Then
            Dim fila As DataGridViewRow = DataGridViewReporteBaches.SelectedRows(0)

            ' Verifica y asigna valores solo si existen
            If fila.Cells("Telefono").Value IsNot Nothing Then
                TextBoxTelefono.Text = fila.Cells("Telefono").Value.ToString()
            End If
        End If


    End Sub



    Private Sub TextBoxTelefono_TextChanged(sender As Object, e As EventArgs) Handles TextBoxTelefono.TextChanged
        Dim textoBuscado As String = TextBoxTelefono.Text.Trim()
        Dim encontrado As Boolean = False

        For Each fila As DataGridViewRow In DataGridViewReporteBaches.Rows
            If Not fila.IsNewRow AndAlso fila.Cells("Telefono").Value.ToString().Trim() = textoBuscado Then
                '' Coincidencia exacta encontrada




                ' Seleccionar la fila (opcional)
                fila.Selected = True
                encontrado = True
                Exit For
            End If
        Next

        ' Si no se encuentra coincidencia, limpiar los otros campos
        If Not encontrado Then
            'TextBoxCalle.Clear()
        End If
    End Sub

    Private Sub ComboBoxEstados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEstados.SelectedIndexChanged
        ComboBoxMunicipios.DataSource = Nothing
        ComboBoxColonias.DataSource = Nothing
        ComboBoxCalle.DataSource = Nothing

        If ComboBoxEstados.SelectedIndex <> -1 AndAlso ComboBoxEstados.SelectedValue IsNot Nothing Then
            Dim idEstado As Integer
            If Integer.TryParse(ComboBoxEstados.SelectedValue.ToString(), idEstado) Then
                CargarComboBoxMunicipios(idEstado)
            End If
        End If

        'ActualizarDataGridView()

    End Sub

    Private Sub ComboBoxMunicipios_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxMunicipios.SelectedIndexChanged
        ComboBoxColonias.DataSource = Nothing
        ComboBoxCalle.DataSource = Nothing

        If ComboBoxMunicipios.SelectedIndex <> -1 AndAlso ComboBoxMunicipios.SelectedValue IsNot Nothing Then
            Dim idMunicipio As Integer
            If Integer.TryParse(ComboBoxMunicipios.SelectedValue.ToString(), idMunicipio) Then
                CargarComboBoxColonias(idMunicipio)
            End If
        End If


    End Sub

    Private Sub ComboBoxColonias_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxColonias.SelectedIndexChanged
        ComboBoxCalle.DataSource = Nothing

        If ComboBoxColonias.SelectedIndex <> -1 AndAlso ComboBoxColonias.SelectedValue IsNot Nothing Then
            Dim idColonia As Integer
            If Integer.TryParse(ComboBoxColonias.SelectedValue.ToString(), idColonia) Then
                CargarComboBoxCalles(idColonia)
            End If
        End If


    End Sub

    Private Sub ComboBoxCalle_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxCalle.SelectedIndexChanged

    End Sub

    Private Sub ComboBoxCalleEntreCalle1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxEntreCalle1.SelectedIndexChanged
    End Sub

    Private Sub ComboBoxCalleEntreCalle2_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBoxEntreCalle2.KeyDown
        If e.KeyCode = Keys.Enter Then
            InsertarReporte()
        End If
    End Sub

    Private Sub InsertarReporte()
        If ComboBoxCalle.SelectedIndex = -1 Or ComboBoxEntreCalle1.SelectedIndex = -1 Or ComboBoxEntreCalle2.SelectedIndex = -1 Then
            MessageBox.Show("Por favor selecciona todas las calles antes de continuar.")
            Return
        End If

        Try
            Using conexion As New SqlConnection("Data Source=DESKTOP-5MKI08T\SQLEXPRESS;Initial Catalog=My_ReporteBache;Integrated Security=True")
                Dim consulta As String = "INSERT INTO REPORTES 
                                            VALUES (@Estatus, @Trabajador, @Recepcionista, @Telefono, @Calle, @Entre1, @Entre2, GETDATE())"

                Dim comando As New SqlCommand(consulta, conexion)
                comando.Parameters.AddWithValue("@Estatus", ComboBoxEstatus.SelectedValue)
                comando.Parameters.AddWithValue("@Trabajador", ComboBoxTrabajador.SelectedValue)
                comando.Parameters.AddWithValue("@Recepcionista", Me.IDRecepcionista)
                comando.Parameters.AddWithValue("@Telefono", TextBoxTelefono.Text)
                comando.Parameters.AddWithValue("@Calle", ComboBoxCalle.SelectedValue)

                If ComboBoxEntreCalle1.SelectedValue IsNot Nothing Then
                    comando.Parameters.AddWithValue("@Entre1", ComboBoxEntreCalle1.SelectedValue)
                Else
                    comando.Parameters.AddWithValue("@Entre1", DBNull.Value)

                End If

                If ComboBoxEntreCalle1.SelectedValue IsNot Nothing Then
                    comando.Parameters.AddWithValue("@Entre2", ComboBoxEntreCalle2.SelectedValue)
                Else
                    comando.Parameters.AddWithValue("@Entre2", DBNull.Value)

                End If

                conexion.Open()
                comando.ExecuteNonQuery()
                MessageBox.Show("Reporte insertado correctamente.")

                ' Refrescar el DataGridView
                CargarReportes()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al insertar el reporte: " & ex.Message)
        End Try
    End Sub

    Private Sub ButtonGuardar_Click(sender As Object, e As EventArgs) Handles ButtonGuardar.Click
        InsertarReporte()
    End Sub
End Class