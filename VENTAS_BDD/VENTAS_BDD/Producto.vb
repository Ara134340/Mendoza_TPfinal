Imports MySql.Data.MySqlClient

Public Class Producto
    Private _id As Integer
    Private _nombre As String
    Private _precio As Decimal
    Private _categoria As String
    Private _stock As Integer

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            If value >= 0 Then _id = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            If Not String.IsNullOrEmpty(value) Then _nombre = value
        End Set
    End Property

    Public Property Precio As Decimal
        Get
            Return _precio
        End Get
        Set(value As Decimal)
            If value >= 0 Then _precio = value
        End Set
    End Property

    Public Property Categoria As String
        Get
            Return _categoria
        End Get
        Set(value As String)
            _categoria = value
        End Set
    End Property

    Public Property Stock As Integer
        Get
            Return _stock
        End Get
        Set(value As Integer)
            If value >= 0 Then _stock = value
        End Set
    End Property




    Public Sub New()

    End Sub




    Public Sub New(nombre As String, precio As Decimal)
        Me.Nombre = nombre
        Me.Precio = precio
    End Sub

    Public Sub New(nombre As String, precio As Decimal, categoria As String, stock As Integer)
        Me.Nombre = nombre
        Me.Precio = precio
        Me.Categoria = categoria
        Me.Stock = stock
    End Sub








    Public Sub ActualizarStock(nuevoStock As Integer)
        Using conexion As MySqlConnection = Conexiontodo.ObtenerConexion()
            Try
                conexion.Open()
                Dim consulta As String = "UPDATE productos SET stock = @stock WHERE id = @id"
                Using comando As New MySqlCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@stock", nuevoStock)
                    comando.Parameters.AddWithValue("@id", Me.Id)
                    comando.ExecuteNonQuery()
                    Me.Stock = nuevoStock
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar stock: " & ex.Message)
            End Try
        End Using
    End Sub

End Class
