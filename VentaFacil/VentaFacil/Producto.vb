Public Class Producto
    Private _id As Integer
    Private _nombre As String
    Private _precio As Decimal
    Private _categoria As String
    Private _stock As Integer

    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property




    Public Property Nombre() As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            If String.IsNullOrEmpty(value) Then
                Throw New ArgumentException("El nombre no puede estar vacío")
            End If
            _nombre = value
        End Set
    End Property





    Public Property Precio() As Decimal
        Get
            Return _precio
        End Get
        Set(value As Decimal)
            If value < 0 Then
                Throw New ArgumentException("El precio no puede ser negativo")
            End If
            _precio = value
        End Set
    End Property

    Public Property Categoria() As String
        Get
            Return _categoria
        End Get
        Set(value As String)
            _categoria = value
        End Set
    End Property

    Public Property Stock() As Integer
        Get
            Return _stock
        End Get
        Set(value As Integer)
            If value < 0 Then
                Throw New ArgumentException("El stock no puede ser negativo")
            End If
            _stock = value
        End Set
    End Property

    Public Sub New()

    End Sub

    Public Sub New(nombre As String, precio As Decimal, categoria As String, stock As Integer)
        Me.Nombre = nombre
        Me.Precio = precio
        Me.Categoria = categoria
        Me.Stock = stock
    End Sub





    Public Sub ReducirStock(cantidad As Integer)
        If cantidad > _stock Then
            Throw New InvalidOperationException("Stock insuficiente")
        End If
        _stock -= cantidad
    End Sub





    Public Sub AumentarStock(cantidad As Integer)
        _stock += cantidad
    End Sub

    Public Function TieneStock() As Boolean
        Return _stock > 0
    End Function

    Public Overrides Function ToString() As String
        Return $"Producto: {_nombre} - Precio: ${_precio} - Stock: {_stock}"
    End Function
End Class
