Imports MySql.Data.MySqlClient
Imports Mysqlx.XDevAPI

Public Class Form1

    Dim idSeleccionado As Integer = -1
    Dim nombre, telefono, correo As String
    Dim precio As Decimal
    Dim categoria As String

    Dim conexion As New MySqlConnection("server=localhost;user id=root;password=;database=sistema_ventas")
    Dim comando As MySqlCommand


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
        CargarProductos()
    End Sub







    Private Sub CargarClientes()
        Try
            conexion.Open()
            Dim consulta As String = "SELECT * FROM clientes ORDER BY nombre"
            Dim adaptador As New MySqlDataAdapter(consulta, conexion)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvClientes.DataSource = tabla
        Catch ex As Exception
            MessageBox.Show("Error al cargar clientes: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub CargarProductos()
        Try
            conexion.Open()
            Dim consulta As String = "SELECT * FROM productos ORDER BY nombre"
            Dim adaptador As New MySqlDataAdapter(consulta, conexion)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvProductos.DataSource = tabla
        Catch ex As Exception
            MessageBox.Show("Error al cargar productos: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub












    Private Sub btnAltaCliente_Click(sender As Object, e As EventArgs) Handles btnAltaCliente.Click
        nombre = InputBox("Ingrese el nombre del cliente:")
        telefono = InputBox("Ingrese el teléfono:")
        correo = InputBox("Ingrese el correo:")


        Try
            Dim cliente As New Cliente(nombre, telefono, correo)
            cliente.Guardar()
            MessageBox.Show("Cliente agregado correctamente.")
            CargarClientes()
        Catch ex As Exception
            MessageBox.Show("Error al agregar cliente: " & ex.Message)
        End Try
    End Sub



    Private Sub btnBajaCliente_Click(sender As Object, e As EventArgs) Handles btnBajaCliente.Click
        If idSeleccionado = -1 Then
            MessageBox.Show("Seleccione un cliente para eliminar.")
            Return
        End If


        Try
            conexion.Open()
            Dim consulta As String = "DELETE FROM clientes WHERE id=@id"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@id", idSeleccionado)
            comando.ExecuteNonQuery()
            MessageBox.Show("Cliente eliminado correctamente.")
            conexion.Close()
            CargarClientes()
            idSeleccionado = -1
        Catch ex As Exception
            MessageBox.Show("Error al eliminar cliente: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub



    Private Sub btnActualizarCliente_Click(sender As Object, e As EventArgs) Handles btnActualizarCliente.Click
        If idSeleccionado = -1 Then
            MessageBox.Show("Seleccione un cliente para actualizar.")
            Return
        End If


        nombre = InputBox("Ingrese el nuevo nombre:", "Actualizar Cliente", nombre)
        telefono = InputBox("Ingrese el nuevo teléfono:", "Actualizar Cliente", telefono)
        correo = InputBox("Ingrese el nuevo correo:", "Actualizar Cliente", correo)


        Try
            conexion.Open()
            Dim consulta As String = "UPDATE clientes SET nombre=@nombre, telefono=@telefono, correo=@correo WHERE id=@id"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@nombre", nombre)
            comando.Parameters.AddWithValue("@telefono", telefono)
            comando.Parameters.AddWithValue("@correo", correo)
            comando.Parameters.AddWithValue("@id", idSeleccionado)
            comando.ExecuteNonQuery()
            MessageBox.Show("Cliente actualizado correctamente.")
            conexion.Close()
            CargarClientes()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar cliente: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub



    Private Sub btnBuscarCliente_Click(sender As Object, e As EventArgs) Handles btnBuscarCliente.Click
        Dim buscarTexto As String = InputBox("Ingrese el nombre a buscar:")

        If String.IsNullOrEmpty(buscarTexto) Then
            CargarClientes()
            Return
        End If

        Try
            conexion.Open()
            Dim consulta As String = "SELECT * FROM clientes WHERE nombre LIKE @buscar"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@buscar", "%" & buscarTexto & "%")
            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvClientes.DataSource = tabla
        Catch ex As Exception
            MessageBox.Show("Error al buscar cliente: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub












    Private Sub btnAltaProducto_Click(sender As Object, e As EventArgs) Handles btnAltaProducto.Click
        nombre = InputBox("Ingrese el nombre del producto:")
        precio = CDec(InputBox("Ingrese el precio:"))
        categoria = InputBox("Ingrese la categoría:")
        Dim stock As Integer = CInt(InputBox("Ingrese el stock inicial:"))

        Try
            conexion.Open()
            Dim consulta As String = "INSERT INTO productos (nombre, precio, categoria, stock) VALUES (@nombre, @precio, @categoria, @stock)"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@nombre", nombre)
            comando.Parameters.AddWithValue("@precio", precio)
            comando.Parameters.AddWithValue("@categoria", categoria)
            comando.Parameters.AddWithValue("@stock", stock)
            comando.ExecuteNonQuery()
            MessageBox.Show("Producto agregado correctamente.")
            conexion.Close()
            CargarProductos()
        Catch ex As Exception
            MessageBox.Show("Error al agregar producto: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub



    Private Sub btnBajaProducto_Click(sender As Object, e As EventArgs) Handles btnBajaProducto.Click
        If idSeleccionado = -1 Then
            MessageBox.Show("Seleccione un producto para eliminar.")
            Return
        End If

        Try
            conexion.Open()
            Dim consulta As String = "DELETE FROM productos WHERE id=@id"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@id", idSeleccionado)
            comando.ExecuteNonQuery()
            MessageBox.Show("Producto eliminado correctamente.")
            conexion.Close()
            CargarProductos()
            idSeleccionado = -1
        Catch ex As Exception
            MessageBox.Show("Error al eliminar producto: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub



    Private Sub btnActualizarProducto_Click(sender As Object, e As EventArgs) Handles btnActualizarProducto.Click
        If idSeleccionado = -1 Then
            MessageBox.Show("Seleccione un producto para actualizar.")
            Return
        End If

        nombre = InputBox("Ingrese el nuevo nombre:", "Actualizar Producto", nombre)
        precio = CDec(InputBox("Ingrese el nuevo precio:", "Actualizar Producto", precio.ToString()))
        categoria = InputBox("Ingrese la nueva categoría:", "Actualizar Producto", categoria)

        Try
            conexion.Open()
            Dim consulta As String = "UPDATE productos SET nombre=@nombre, precio=@precio, categoria=@categoria WHERE id=@id"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@nombre", nombre)
            comando.Parameters.AddWithValue("@precio", precio)
            comando.Parameters.AddWithValue("@categoria", categoria)
            comando.Parameters.AddWithValue("@id", idSeleccionado)
            comando.ExecuteNonQuery()
            MessageBox.Show("Producto actualizado correctamente.")
            conexion.Close()
            CargarProductos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar producto: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub



    Private Sub btnBuscarProducto_Click(sender As Object, e As EventArgs) Handles btnBuscarProducto.Click
        Dim buscarTexto As String = InputBox("Ingrese el nombre o categoría a buscar:")

        If String.IsNullOrEmpty(buscarTexto) Then
            CargarProductos()
            Return
        End If

        Try
            conexion.Open()
            Dim consulta As String = "SELECT * FROM productos WHERE nombre LIKE @buscar OR categoria LIKE @buscar"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@buscar", "%" & buscarTexto & "%")
            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvProductos.DataSource = tabla
        Catch ex As Exception
            MessageBox.Show("Error al buscar producto: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub












    Private Sub btnRegistrarVenta_Click(sender As Object, e As EventArgs) Handles btnRegistrarVenta.Click
        Dim formVenta As New FormVenta()
        formVenta.ShowDialog()
    End Sub

    Private Sub btnReporteVentas_Click(sender As Object, e As EventArgs) Handles btnReporteVentas.Click
        Dim fechaInicio As String = InputBox("Ingrese fecha inicio (YYYY-MM-DD):")
        Dim fechaFin As String = InputBox("Ingrese fecha fin (YYYY-MM-DD):")

        If String.IsNullOrEmpty(fechaInicio) Or String.IsNullOrEmpty(fechaFin) Then
            MessageBox.Show("Debe ingresar ambas fechas.")
            Return
        End If

        Try
            conexion.Open()
            Dim consulta As String = "SELECT v.id, c.nombre as cliente, v.fecha, v.total FROM ventas v INNER JOIN clientes c ON v.id_cliente = c.id WHERE v.fecha BETWEEN @fechaInicio AND @fechaFin ORDER BY v.fecha"
            comando = New MySqlCommand(consulta, conexion)
            comando.Parameters.AddWithValue("@fechaInicio", fechaInicio)
            comando.Parameters.AddWithValue("@fechaFin", fechaFin)
            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)

            If tabla.Rows.Count = 0 Then
                MessageBox.Show("No hay ventas en el período seleccionado.")
            Else
                dgvVentas.DataSource = tabla
            End If
        Catch ex As Exception
            MessageBox.Show("Error al generar reporte: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub











    Private Sub dgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = dgvClientes.Rows(e.RowIndex)
            idSeleccionado = fila.Cells("id").Value
            nombre = fila.Cells("nombre").Value.ToString()
            telefono = fila.Cells("telefono").Value.ToString()
            correo = fila.Cells("correo").Value.ToString()
        End If
    End Sub


















    Private Sub dgvVentas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvClientes.CellClick

    End Sub
























    Private Sub dgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductos.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = dgvProductos.Rows(e.RowIndex)
            idSeleccionado = fila.Cells("id").Value
            nombre = fila.Cells("nombre").Value.ToString()
            precio = CDec(fila.Cells("precio").Value)
            categoria = fila.Cells("categoria").Value.ToString()
        End If
    End Sub



    Private Sub dgvVentas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvVentas.CellContentClick

    End Sub



    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        End
    End Sub


End Class
