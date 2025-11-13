Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class FormProductos

    Private comando As MySqlCommand
    Private db As New BASEDEDATOS()



    Private Sub FormProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarProductos()
    End Sub











    Private Sub CargarProductos(Optional filtro As String = "")
        Try
            db.abrirConexion()
            Dim consulta As String = "SELECT * FROM productos"




            If Not String.IsNullOrEmpty(filtro) Then
                consulta = "SELECT * FROM productos WHERE nombre LIKE @buscar OR categoria LIKE @buscar"
            End If

            comando = New MySqlCommand(consulta, db.conexion)

            If Not String.IsNullOrEmpty(filtro) Then
                comando.Parameters.AddWithValue("@buscar", "%" & filtro & "%")
            End If




            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvProductos.DataSource = tabla

        Catch ex As Exception
            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnAltaProducto_Click(sender As Object, e As EventArgs) Handles btnAltaProducto.Click
        Dim nombre As String = InputBox("Ingrese nombre del producto:")
        If String.IsNullOrEmpty(nombre) Then Return




        Dim precio As String = InputBox("Ingrese precio:")
        Dim categoria As String = InputBox("Ingrese categoría:")
        Dim stock As String = InputBox("Ingrese stock:")




        Try
            db.abrirConexion()
            Dim consulta As String = "INSERT INTO productos (nombre, precio, categoria, stock) VALUES (@nombre, @precio, @categoria, @stock)"
            comando = New MySqlCommand(consulta, db.conexion)
            comando.Parameters.AddWithValue("@nombre", nombre)
            comando.Parameters.AddWithValue("@precio", Decimal.Parse(precio))
            comando.Parameters.AddWithValue("@categoria", categoria)
            comando.Parameters.AddWithValue("@stock", Integer.Parse(stock))
            comando.ExecuteNonQuery()
            MessageBox.Show("Producto agregado.")
            CargarProductos()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnBajaProducto_Click(sender As Object, e As EventArgs) Handles btnBajaProducto.Click
        If dgvProductos.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione un producto de la lista")
            Return
        End If




        Dim id As Integer = dgvProductos.CurrentRow.Cells("id").Value
        Dim nombre As String = dgvProductos.CurrentRow.Cells("nombre").Value.ToString()




        If MessageBox.Show($"¿Está seguro de eliminar el producto: {nombre}?", "Confirmar Baja",
                          MessageBoxButtons.YesNo) = DialogResult.Yes Then

            Try
                db.abrirConexion()
                Dim consulta As String = "DELETE FROM productos WHERE id = @id"
                comando = New MySqlCommand(consulta, db.conexion)
                comando.Parameters.AddWithValue("@id", id)
                comando.ExecuteNonQuery()
                MessageBox.Show("Producto eliminado exitosamente!")
                CargarProductos()
            Catch ex As Exception
                MessageBox.Show("Error al eliminar producto: " & ex.Message)
            Finally
                db.cerrarConexion()
            End Try
        End If
    End Sub











    Private Sub btnActualizarProducto_Click(sender As Object, e As EventArgs) Handles btnActualizarProducto.Click
        If dgvProductos.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione un producto de la lista")
            Return
        End If




        Dim id As Integer = dgvProductos.CurrentRow.Cells("id").Value
        Dim nombreActual As String = dgvProductos.CurrentRow.Cells("nombre").Value.ToString()
        Dim precioActual As String = dgvProductos.CurrentRow.Cells("precio").Value.ToString()
        Dim categoriaActual As String = dgvProductos.CurrentRow.Cells("categoria").Value.ToString()
        Dim stockActual As String = dgvProductos.CurrentRow.Cells("stock").Value.ToString()




        Dim nuevoNombre As String = InputBox("Ingrese nuevo nombre:", "Actualizar Producto", nombreActual)
        If String.IsNullOrEmpty(nuevoNombre) Then Return




        Dim nuevoPrecio As String = InputBox("Ingrese nuevo precio:", "Actualizar Producto", precioActual)
        Dim nuevaCategoria As String = InputBox("Ingrese nueva categoría:", "Actualizar Producto", categoriaActual)
        Dim nuevoStock As String = InputBox("Ingrese nuevo stock:", "Actualizar Producto", stockActual)




        Try
            db.abrirConexion()
            Dim consulta As String = "UPDATE productos SET nombre = @nombre, precio = @precio, categoria = @categoria, stock = @stock WHERE id = @id"
            comando = New MySqlCommand(consulta, db.conexion)
            comando.Parameters.AddWithValue("@nombre", nuevoNombre)
            comando.Parameters.AddWithValue("@precio", Decimal.Parse(nuevoPrecio))
            comando.Parameters.AddWithValue("@categoria", nuevaCategoria)
            comando.Parameters.AddWithValue("@stock", Integer.Parse(nuevoStock))
            comando.Parameters.AddWithValue("@id", id)
            comando.ExecuteNonQuery()
            MessageBox.Show("Producto actualizado exitosamente!")
            CargarProductos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar producto: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnBuscarProducto_Click(sender As Object, e As EventArgs) Handles btnBuscarProducto.Click
        CargarProductos(txtBuscarProducto.Text)
    End Sub











    Private Sub txtBuscarProducto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBuscarProducto.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnBuscarProducto.PerformClick()
        End If
    End Sub

End Class