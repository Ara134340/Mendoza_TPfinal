Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class FormVentas

    Private comando As MySqlCommand
    Private db As New BASEDEDATOS()


    Private Sub FormVentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
        CargarProductos()
    End Sub






    Private Sub CargarClientes()
        Try
            db.abrirConexion()
            Dim consulta As String = "SELECT id, nombre FROM clientes"
            comando = New MySqlCommand(consulta, db.conexion)
            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)




            cmbClientes.DataSource = tabla
            cmbClientes.DisplayMember = "nombre"
            cmbClientes.ValueMember = "id"
        Catch ex As Exception
            MessageBox.Show("Error al cargar clientes: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub CargarProductos()
        Try
            db.abrirConexion()
            Dim consulta As String = "SELECT id, nombre, precio, stock FROM productos"
            comando = New MySqlCommand(consulta, db.conexion)
            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)




            cmbProductos.DataSource = tabla
            cmbProductos.DisplayMember = "nombre"
            cmbProductos.ValueMember = "id"
        Catch ex As Exception
            MessageBox.Show("Error al cargar productos: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnAgregarProducto_Click(sender As Object, e As EventArgs) Handles btnAgregarProductoVenta.Click
        If cmbProductos.SelectedValue Is Nothing OrElse String.IsNullOrEmpty(txtCantidad.Text) Then
            MessageBox.Show("Seleccione un producto y ingrese cantidad")
            Return
        End If



        Dim idProducto As Integer = cmbProductos.SelectedValue
        Dim cantidad As Integer = Integer.Parse(txtCantidad.Text)
        Dim precioUnitario As Decimal = 0
        Dim nombreProducto As String = ""
        Dim stockDisponible As Integer = 0



        Try
            db.abrirConexion()
            Dim consulta As String = "SELECT precio, nombre, stock FROM productos WHERE id = @id"
            comando = New MySqlCommand(consulta, db.conexion)
            comando.Parameters.AddWithValue("@id", idProducto)
            Dim reader As MySqlDataReader = comando.ExecuteReader()

            If reader.Read() Then
                precioUnitario = reader("precio")
                nombreProducto = reader("nombre")
                stockDisponible = reader("stock")
            End If
            reader.Close()

            If cantidad > stockDisponible Then
                MessageBox.Show($"Stock insuficiente. Disponible: {stockDisponible}")
                Return
            End If


        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try



        Dim totalProducto As Decimal = cantidad * precioUnitario
        dgvVentas.Rows.Add(idProducto, nombreProducto, cantidad, precioUnitario, totalProducto)



        CalcularTotal()
        txtCantidad.Clear()
    End Sub











    Private Sub CalcularTotal()
        Dim total As Decimal = 0
        For Each fila As DataGridViewRow In dgvVentas.Rows
            If fila.Cells(4).Value IsNot Nothing Then
                total += Decimal.Parse(fila.Cells(4).Value.ToString())
            End If
        Next
        lblTOTALVENTA.Text = "Total: $" & total.ToString()
    End Sub












    Private Sub btnFinalizarVenta_Click(sender As Object, e As EventArgs) Handles btnRegistrarVenta.Click
        If cmbClientes.SelectedValue Is Nothing OrElse dgvVentas.Rows.Count = 0 Then
            MessageBox.Show("Seleccione un cliente y agregue productos")
            Return
        End If




        Dim idCliente As Integer = cmbClientes.SelectedValue
        Dim totalVenta As Decimal = 0





        For Each fila As DataGridViewRow In dgvVentas.Rows
            If fila.Cells(4).Value IsNot Nothing Then
                totalVenta += Decimal.Parse(fila.Cells(4).Value.ToString())
            End If
        Next

        Try
            db.abrirConexion()


            Dim consultaVenta As String = "INSERT INTO ventas (id_cliente, fecha, total) VALUES (@id_cliente, CURDATE(), @total)"



            comando = New MySqlCommand(consultaVenta, db.conexion)
            comando.Parameters.AddWithValue("@id_cliente", idCliente)
            comando.Parameters.AddWithValue("@total", totalVenta)
            comando.ExecuteNonQuery()




            Dim idVenta As Integer = comando.LastInsertedId




            For Each fila As DataGridViewRow In dgvVentas.Rows
                If fila.Cells(0).Value IsNot Nothing Then


                    Dim idProducto As Integer = fila.Cells(0).Value
                    Dim cantidad As Integer = fila.Cells(2).Value
                    Dim precioUnitario As Decimal = fila.Cells(3).Value



                    Dim consultaItem As String = "INSERT INTO venta_items (id_venta, id_producto, cantidad, precio_unitario) VALUES (@id_venta, @id_producto, @cantidad, @precio_unitario)"
                    comando = New MySqlCommand(consultaItem, db.conexion)
                    comando.Parameters.AddWithValue("@id_venta", idVenta)
                    comando.Parameters.AddWithValue("@id_producto", idProducto)
                    comando.Parameters.AddWithValue("@cantidad", cantidad)
                    comando.Parameters.AddWithValue("@precio_unitario", precioUnitario)
                    comando.ExecuteNonQuery()




                    Dim consultaStock As String = "UPDATE productos SET stock = stock - @cantidad WHERE id = @id_producto"
                    comando = New MySqlCommand(consultaStock, db.conexion)
                    comando.Parameters.AddWithValue("@cantidad", cantidad)
                    comando.Parameters.AddWithValue("@id_producto", idProducto)
                    comando.ExecuteNonQuery()
                End If
            Next

            MessageBox.Show("Venta registrada exitosamente!")
            dgvVentas.Rows.Clear()
            lblTOTALVENTA.Text = "Total: $0"


            CargarProductos()

        Catch ex As Exception
            MessageBox.Show("Error al registrar venta: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnFiltrarVentas_Click(sender As Object, e As EventArgs) Handles btnReporteVentas.Click
        Dim fechaInicio As String = txtFechaInicio.Text
        Dim fechaFin As String = txtFechaFin.Text

        If String.IsNullOrEmpty(fechaInicio) OrElse String.IsNullOrEmpty(fechaFin) Then
            MessageBox.Show("Ingrese ambas fechas")
            Return
        End If

        Try
            db.abrirConexion()
            Dim consulta As String = "SELECT v.id, c.nombre as cliente, v.fecha, v.total FROM ventas v INNER JOIN clientes c ON v.id_cliente = c.id WHERE v.fecha BETWEEN @fechaInicio AND @fechaFin ORDER BY v.fecha"
            comando = New MySqlCommand(consulta, db.conexion)
            comando.Parameters.AddWithValue("@fechaInicio", fechaInicio)
            comando.Parameters.AddWithValue("@fechaFin", fechaFin)



            Dim adaptador As New MySqlDataAdapter(comando)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            dgvVentas.DataSource = tabla




            MessageBox.Show($"Se encontraron {tabla.Rows.Count} ventas en el período")
        Catch ex As Exception
            MessageBox.Show("Error al filtrar ventas: " & ex.Message)
        Finally
            db.cerrarConexion()
        End Try
    End Sub











    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        dgvVentas.Rows.Clear()
        lblTOTALVENTA.Text = "Total: $0"
        txtCantidad.Clear()
    End Sub
End Class