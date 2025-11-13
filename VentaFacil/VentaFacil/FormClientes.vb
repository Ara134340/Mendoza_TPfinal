Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient

Public Class FormClientes

    Private comando As MySqlCommand
    Private db As New BASEDEDATOS()



    Private Sub FormClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
    End Sub








    Private Sub CargarClientes(Optional filtro As String = "")
        Try
            db.abrirConexion()
            Dim consulta As String = "SELECT * FROM clientes"

            If Not String.IsNullOrEmpty(filtro) Then
                consulta = "SELECT * FROM clientes WHERE nombre LIKE @buscar OR correo LIKE @buscar"
            End If

            comando = New MySqlCommand(consulta, db.conexion)

            If Not String.IsNullOrEmpty(filtro) Then
                comando.Parameters.AddWithValue("@buscar", "%" & filtro & "%")
            End If

            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvClientes.DataSource = tabla

        Catch ex As Exception
            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnAltaCliente_Click(sender As Object, e As EventArgs) Handles btnAltaCliente.Click
        Dim nombre As String = InputBox("Ingrese nombre:")
        If String.IsNullOrEmpty(nombre) Then Return

        Dim telefono As String = InputBox("Ingrese teléfono:")
        Dim correo As String = InputBox("Ingrese correo:")

        Try
            db.abrirConexion()
            Dim consulta As String = "INSERT INTO clientes (nombre, telefono, correo) VALUES (@nombre, @telefono, @correo)"
            comando = New MySqlCommand(consulta, db.conexion)
            comando.Parameters.AddWithValue("@nombre", nombre)
            comando.Parameters.AddWithValue("@telefono", telefono)
            comando.Parameters.AddWithValue("@correo", correo)
            comando.ExecuteNonQuery()
            MessageBox.Show("Cliente agregado.")
            CargarClientes()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnBajaCliente_Click(sender As Object, e As EventArgs) Handles btnBajaCliente.Click
        If dgvClientes.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione un cliente de la lista")
            Return
        End If

        Dim id As Integer = dgvClientes.CurrentRow.Cells("id").Value
        Dim nombre As String = dgvClientes.CurrentRow.Cells("nombre").Value.ToString()

        If MessageBox.Show($"¿Está seguro de eliminar al cliente: {nombre}?", "Confirmar Baja",
                          MessageBoxButtons.YesNo) = DialogResult.Yes Then

            Try
                db.abrirConexion()
                Dim consulta As String = "DELETE FROM clientes WHERE id = @id"
                comando = New MySqlCommand(consulta, db.conexion)
                comando.Parameters.AddWithValue("@id", id)
                comando.ExecuteNonQuery()
                MessageBox.Show("Cliente eliminado exitosamente!")
                CargarClientes()
            Catch ex As Exception
                MessageBox.Show("Error al eliminar cliente: " & ex.Message)
            Finally
                db.cerrarConexion()
            End Try
        End If
    End Sub











    Private Sub btnActualizarCliente_Click(sender As Object, e As EventArgs) Handles btnActualizarCliente.Click
        If dgvClientes.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione un cliente de la lista")
            Return
        End If

        Dim id As Integer = dgvClientes.CurrentRow.Cells("id").Value
        Dim nombreActual As String = dgvClientes.CurrentRow.Cells("nombre").Value.ToString()
        Dim telefonoActual As String = dgvClientes.CurrentRow.Cells("telefono").Value.ToString()
        Dim correoActual As String = dgvClientes.CurrentRow.Cells("correo").Value.ToString()

        Dim nuevoNombre As String = InputBox("Ingrese nuevo nombre:", "Actualizar Cliente", nombreActual)
        If String.IsNullOrEmpty(nuevoNombre) Then Return

        Dim nuevoTelefono As String = InputBox("Ingrese nuevo teléfono:", "Actualizar Cliente", telefonoActual)
        Dim nuevoCorreo As String = InputBox("Ingrese nuevo correo:", "Actualizar Cliente", correoActual)

        Try
            db.abrirConexion()
            Dim consulta As String = "UPDATE clientes SET nombre = @nombre, telefono = @telefono, correo = @correo WHERE id = @id"
            comando = New MySqlCommand(consulta, db.conexion)
            comando.Parameters.AddWithValue("@nombre", nuevoNombre)
            comando.Parameters.AddWithValue("@telefono", nuevoTelefono)
            comando.Parameters.AddWithValue("@correo", nuevoCorreo)
            comando.Parameters.AddWithValue("@id", id)
            comando.ExecuteNonQuery()
            MessageBox.Show("Cliente actualizado exitosamente!")
            CargarClientes()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar cliente: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnBuscarCliente_Click(sender As Object, e As EventArgs) Handles btnBuscarCliente.Click
        CargarClientes(txtBuscarCliente.Text)
    End Sub











    Private Sub txtBuscarCliente_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBuscarCliente.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnBuscarCliente.PerformClick()
        End If
    End Sub
End Class