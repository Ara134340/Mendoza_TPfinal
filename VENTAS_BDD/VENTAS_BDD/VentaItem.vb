Public Class VentaItem
    Private _producto As Producto
    Private _cantidad As Integer
    Private _precioUnitario As Decimal

    Public Property Producto As Producto
        Get
            Return _producto
        End Get
        Set(value As Producto)
            _producto = value
            If value IsNot Nothing Then
                _precioUnitario = value.Precio
            End If
        End Set
    End Property

    Public Property Cantidad As Integer
        Get
            Return _cantidad
        End Get
        Set(value As Integer)
            If value > 0 Then _cantidad = value
        End Set
    End Property

    Public ReadOnly Property PrecioUnitario As Decimal
        Get
            Return _precioUnitario
        End Get
    End Property

    Public ReadOnly Property Subtotal As Decimal
        Get
            Return _cantidad * _precioUnitario
        End Get
    End Property

    Public Sub New(producto As Producto, cantidad As Integer)
        Me.Producto = producto
        Me.Cantidad = cantidad
    End Sub
End Class
