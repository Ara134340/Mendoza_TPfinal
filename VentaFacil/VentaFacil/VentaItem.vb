Public Class VentaItem
    Private _id As Integer
    Private _idVenta As Integer
    Private _idProducto As Integer
    Private _cantidad As Integer
    Private _precioUnitario As Decimal

    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property IdVenta() As Integer
        Get
            Return _idVenta
        End Get
        Set(value As Integer)
            _idVenta = value
        End Set
    End Property

    Public Property IdProducto() As Integer
        Get
            Return _idProducto
        End Get
        Set(value As Integer)
            _idProducto = value
        End Set
    End Property

    Public Property Cantidad() As Integer
        Get
            Return _cantidad
        End Get
        Set(value As Integer)
            If value <= 0 Then
                Throw New ArgumentException("La cantidad debe ser mayor a 0")
            End If
            _cantidad = value
        End Set
    End Property






    Public Property PrecioUnitario() As Decimal
        Get
            Return _precioUnitario
        End Get
        Set(value As Decimal)
            If value < 0 Then
                Throw New ArgumentException("El precio unitario no puede ser negativo")
            End If
            _precioUnitario = value
        End Set
    End Property





    Public ReadOnly Property Subtotal() As Decimal
        Get
            Return _cantidad * _precioUnitario
        End Get
    End Property








    Public Sub New()

    End Sub

    Public Sub New(idProducto As Integer, cantidad As Integer, precioUnitario As Decimal)
        Me.IdProducto = idProducto
        Me.Cantidad = cantidad
        Me.PrecioUnitario = precioUnitario
    End Sub
End Class
