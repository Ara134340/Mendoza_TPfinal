Public Class Venta
    Private _id As Integer
    Private _idCliente As Integer
    Private _fecha As Date
    Private _total As Decimal
    Private _items As New List(Of VentaItem)()

    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property IdCliente() As Integer
        Get
            Return _idCliente
        End Get
        Set(value As Integer)
            _idCliente = value
        End Set
    End Property

    Public Property Fecha() As Date
        Get
            Return _fecha
        End Get
        Set(value As Date)
            _fecha = value
        End Set
    End Property

    Public Property Total() As Decimal
        Get
            Return _total
        End Get
        Set(value As Decimal)
            If value < 0 Then
                Throw New ArgumentException("El total no puede ser negativo")
            End If
            _total = value
        End Set
    End Property

    Public ReadOnly Property Items() As List(Of VentaItem)
        Get
            Return _items
        End Get
    End Property

    Public Sub New()
        _fecha = Date.Today
    End Sub

    Public Sub New(idCliente As Integer)
        Me.IdCliente = idCliente
        _fecha = Date.Today
    End Sub

    Public Sub AgregarItem(item As VentaItem)
        _items.Add(item)
        CalcularTotal()
    End Sub

    Public Sub RemoverItem(item As VentaItem)
        _items.Remove(item)
        CalcularTotal()
    End Sub

    Private Sub CalcularTotal()
        _total = _items.Sum(Function(item) item.Subtotal)
    End Sub

    Public ReadOnly Property CantidadItems As Integer
        Get
            Return _items.Count
        End Get
    End Property
End Class
