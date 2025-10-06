Imports System.Data.SqlClient

Public Class VentanaLogin

    Dim conexion As New SqlConnection
    Dim comando As New SqlCommand

    ' Variables publicas para compartir ID del recepcionista logueado
    Public Shared IDRecepcionistaLogueado As Integer
    Public Shared NombreRecepcionistaLogueado As String

    Private Sub LabelUsuario_Click(sender As Object, e As EventArgs) Handles LabelUsuario.Click

    End Sub

    Private Sub TextBoxUsuario_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxUsuario.KeyPress

        ' Configuracion para el salto del cursor
        If e.KeyChar = ChrW(Keys.Enter) Then
            TextBoxContraseña.Focus() ' Mueve el cursor a la caja de la contraseña
            e.Handled = True ' Evita que el Enter emita un sonido
        End If

    End Sub

    Private Sub FormAcceso_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Guardar la conexion al servidor y a la base de datos
        conexion = New SqlConnection("Server=DESKTOP-5MKI08T\SQLEXPRESS;Database=My_ReporteBache;Integrated Security=True")
        ' Comenzar con el cursor en TextBoxUsuario
        TextBoxUsuario.Focus()
    End Sub

    Private Sub BotonIngresar_Click(sender As Object, e As EventArgs) Handles BotonIngreso.Click

        ' Verificar si la cajas de texto estan vacias antes de hacer la conexion
        If TextBoxUsuario.Text.Trim() = "" Then
            MessageBox.Show("El campo Usuario es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxUsuario.Focus() ' Poner el foco en la caja vacía 
            Exit Sub ' Salir del procedimiento
        End If

        If TextBoxContraseña.Text.Trim() = "" Then
            MessageBox.Show("El campo Contraseña es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBoxContraseña.Focus() ' Poner el foco en la caja vacía 
            Exit Sub ' Salir del procedimiento
        End If

        conexion.Open()

        Dim consulta As String = "SELECT ID_RECEPCIONISTA, NOMBRE_USUARIO, CONTRASEÑA FROM Recepcionista WHERE Nombre_usuario = '" & TextBoxUsuario.Text & "' AND Contraseña = '" & TextBoxContraseña.Text & "' "

        comando = New SqlCommand(consulta, conexion)
        Dim lector As SqlDataReader
        lector = comando.ExecuteReader

        If lector.HasRows Then
            lector.Read()
            Dim nombreUsuario As String = TextBoxUsuario.Text ' Le pasamos el nombre de login a VentanaReporteDeBaches
            Dim ventanaReportes As New VentanaReporteDeBaches()

            ventanaReportes.NombreUsuario = nombreUsuario
            ventanaReportes.IDRecepcionista = Convert.ToInt32(lector("ID_RECEPCIONISTA"))

            ventanaReportes.Show()

            Me.Hide()
            'VentanaPuestos.Show()
            'Me.Hide()

        Else
            MessageBox.Show("Este usuario no existe o los datos son incorrectos")
        End If

        conexion.Close()
    End Sub

    Private Sub TextBoxContraseña_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxContraseña.KeyPress
        ' Configuracion para el salto del cursor
        If e.KeyChar = ChrW(Keys.Enter) Then
            BotonIngreso.Focus() ' Mueve el cursor a la caja de la contraseña
            e.Handled = True ' Evita que el Enter emita un sonido
        End If
    End Sub

    Private Sub LabelContraseña_Click(sender As Object, e As EventArgs) Handles LabelContraseña.Click

    End Sub

    Private Sub TextBoxUsuario_TextChanged(sender As Object, e As EventArgs) Handles TextBoxUsuario.TextChanged

    End Sub

    Private Sub TextBoxContraseña_TextChanged(sender As Object, e As EventArgs) Handles TextBoxContraseña.TextChanged

    End Sub


End Class
