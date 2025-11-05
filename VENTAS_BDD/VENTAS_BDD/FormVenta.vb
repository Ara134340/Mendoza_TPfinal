Imports MySql.Data.MySqlClient
Imports Mysqlx.XDevAPI

Public Class FormVenta

    Dim conexion As New MySqlConnection("server=localhost;user id=root;password=;database=sistema_ventas")
    Dim itemsVenta As New List(Of VentaItem)()
    Dim totalVenta As Decimal = 0

    Private Sub FormVenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
        CargarProductos()
    End Sub







    Private Sub CargarClientes()
        Try
            conexion.Open()
            Dim consulta As String = "SELECT id, nombre FROM clientes ORDER BY nombre"
            Dim adaptador As New MySqlDataAdapter(consulta, conexion)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            cmbClientes.DataSource = tabla
            cmbClientes.DisplayMember = "nombre"
            cmbClientes.ValueMember = "id"
        Catch ex As Exception
            MessageBox.Show("Error al cargar clientes: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub CargarProductos()
        Try
            conexion.Open()
            Dim consulta As String = "SELECT id, nombre, precio, stock FROM productos WHERE stock > 0 ORDER BY nombre"
            Dim adaptador As New MySqlDataAdapter(consulta, conexion)
            Dim tabla As New DataTable()
            adaptador.Fill(tabla)
            cmbProductos.DataSource = tabla
            cmbProductos.DisplayMember = "nombre"
            cmbProductos.ValueMember = "id"
        Catch ex As Exception
            MessageBox.Show("Error al cargar productos: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub







    Private Sub btnAgregarProducto_Click(sender As Object, e As EventArgs) Handles btnAgregarProducto.Click
        If cmbProductos.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un producto.")
            Return
        End If

        Dim cantidad As Integer
        If Not Integer.TryParse(txtCantidad.Text, cantidad) Or cantidad <= 0 Then
            MessageBox.Show("Ingrese una cantidad válida.")
            Return
        End If

        Try
            Dim productoId As Integer = cmbProductos.SelectedValue
            Dim productoNombre As String = cmbProductos.Text
            Dim productoPrecio As Decimal = GetPrecioProducto(productoId)
            Dim stockDisponible As Integer = GetStockProducto(productoId)

            If cantidad > stockDisponible Then
                MessageBox.Show($"Stock insuficiente. Stock disponible: {stockDisponible}")
                Return
            End If

            Dim producto As New Producto()
            producto.Id = productoId
            producto.Nombre = productoNombre
            producto.Precio = productoPrecio
            producto.Stock = stockDisponible

            Dim item As New VentaItem(producto, cantidad)
            itemsVenta.Add(item)

            ActualizarListaItems()
            totalVenta += item.Subtotal
            lblTotal.Text = $"Total: ${totalVenta}"

            txtCantidad.Text = "1"

        Catch ex As Exception
            MessageBox.Show("Error al agregar producto: " & ex.Message)
        End Try
    End Sub







    Private Function GetPrecioProducto(id As Integer) As Decimal
        Using conexion As New MySqlConnection("server=localhost;user id=root;password=;database=sistema_ventas")
            conexion.Open()
            Dim consulta As String = "SELECT precio FROM productos WHERE id=@id"
            Using comando As New MySqlCommand(consulta, conexion)
                comando.Parameters.AddWithValue("@id", id)
                Return CDec(comando.ExecuteScalar())
            End Using
        End Using
    End Function

    Private Function GetStockProducto(id As Integer) As Integer
        Using conexion As New MySqlConnection("server=localhost;user id=root;password=;database=sistema_ventas")
            conexion.Open()
            Dim consulta As String = "SELECT stock FROM productos WHERE id=@id"
            Using comando As New MySqlCommand(consulta, conexion)
                comando.Parameters.AddWithValue("@id", id)
                Return CInt(comando.ExecuteScalar())
            End Using
        End Using
    End Function

    Private Sub ActualizarListaItems()
        lstItems.Items.Clear()
        For Each item In itemsVenta
            lstItems.Items.Add($"{item.Producto.Nombre} - Cant: {item.Cantidad} - Subtotal: ${item.Subtotal}")
        Next
    End Sub







    Private Sub btnRegistrarVenta_Click(sender As Object, e As EventArgs) Handles btnRegistrarVenta.Click
        If cmbClientes.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un cliente.")
            Return
        End If

        If itemsVenta.Count = 0 Then
            MessageBox.Show("Agregue al menos un producto a la venta.")
            Return
        End If

        Try
            Dim cliente As New Cliente()
            cliente.Id = cmbClientes.SelectedValue
            cliente.Nombre = cmbClientes.Text

            Dim venta As New Venta()
            venta.Cliente = cliente

            For Each item In itemsVenta
                venta.AgregarItem(item)
            Next

            venta.Guardar()
            MessageBox.Show("Venta registrada correctamente.")
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error al registrar venta: " & ex.Message)
        End Try
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub



End Class