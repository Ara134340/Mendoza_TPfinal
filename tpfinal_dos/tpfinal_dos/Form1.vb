Imports MySql.Data.MySqlClient

Public Class Form1

    Dim conexion As New MySqlConnection("server=localhost;user id=root;password=;database=sistema_ventas")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
    End Sub

    Private Sub CargarClientes()
        Try
            conexion.Open()
            Dim consulta As String = "SELECT * FROM clientes"
            Dim adaptador As New MySqlDataAdapter(consulta, conexion)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvClientes.DataSource = tabla
        Catch ex As Exception

        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub btnAlta_Click(sender As Object, e As EventArgs) Handles btnAlta.Click
        Dim cliente As New Cliente("Nombre", "123", "correo@ejemplo.com")
        MessageBox.Show("Alta de cliente")
    End Sub

    Private Sub btnBaja_Click(sender As Object, e As EventArgs) Handles btnBaja.Click
        MessageBox.Show("Baja de cliente")
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        MessageBox.Show("Modificación")
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        MessageBox.Show("Búsqueda")
    End Sub
End Class
