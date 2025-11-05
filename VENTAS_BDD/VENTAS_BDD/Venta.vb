Imports MySql.Data.MySqlClient

Public Class Venta
    Private _id As Integer
    Private _cliente As Cliente
    Private _fecha As DateTime
    Private _total As Decimal
    Private _items As New List(Of VentaItem)()

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property Cliente As Cliente
        Get
            Return _cliente
        End Get
        Set(value As Cliente)
            _cliente = value
        End Set
    End Property

    Public Property Fecha As DateTime
        Get
            Return _fecha
        End Get
        Set(value As DateTime)
            _fecha = value
        End Set
    End Property

    Public ReadOnly Property Total As Decimal
        Get
            Return _total
        End Get
    End Property

    Public ReadOnly Property Items As List(Of VentaItem)
        Get
            Return _items
        End Get
    End Property

    Public Sub New()
        _fecha = DateTime.Now
    End Sub

    Public Sub AgregarItem(item As VentaItem)
        _items.Add(item)
        _total += item.Subtotal
    End Sub

    Public Sub Guardar()
        Using conexion As MySqlConnection = Conexiontodo.ObtenerConexion()
            Try
                conexion.Open()

                Dim consultaVenta As String = "INSERT INTO ventas (id_cliente, fecha, total) VALUES (@id_cliente, @fecha, @total)"
                Using comando As New MySqlCommand(consultaVenta, conexion)
                    comando.Parameters.AddWithValue("@id_cliente", Me.Cliente.Id)
                    comando.Parameters.AddWithValue("@fecha", Me.Fecha)
                    comando.Parameters.AddWithValue("@total", Me.Total)
                    comando.ExecuteNonQuery()

                    Me.Id = CInt(comando.LastInsertedId)
                End Using

                For Each item In _items
                    Dim consultaItem As String = "INSERT INTO venta_items (id_venta, id_producto, cantidad, precio_unitario) VALUES (@id_venta, @id_producto, @cantidad, @precio_unitario)"
                    Using comandoItem As New MySqlCommand(consultaItem, conexion)
                        comandoItem.Parameters.AddWithValue("@id_venta", Me.Id)
                        comandoItem.Parameters.AddWithValue("@id_producto", item.Producto.Id)
                        comandoItem.Parameters.AddWithValue("@cantidad", item.Cantidad)
                        comandoItem.Parameters.AddWithValue("@precio_unitario", item.PrecioUnitario)
                        comandoItem.ExecuteNonQuery()
                    End Using

                    item.Producto.ActualizarStock(item.Producto.Stock - item.Cantidad)
                Next

            Catch ex As Exception
                Throw New Exception("Error al guardar venta: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
