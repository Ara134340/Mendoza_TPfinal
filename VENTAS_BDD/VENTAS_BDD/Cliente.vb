Imports MySql.Data.MySqlClient

Public Class Cliente
    Private _id As Integer
    Private _nombre As String
    Private _telefono As String
    Private _correo As String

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
            If Not String.IsNullOrEmpty(value) Then
                _nombre = value
            Else
                Throw New ArgumentException("El nombre no puede estar vacío")
            End If
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _correo
        End Get
        Set(value As String)
            _correo = value
        End Set
    End Property



    Public Sub New()

    End Sub



    Public Sub New(nombre As String, telefono As String, correo As String)
        Me.Nombre = nombre
        Me.Telefono = telefono
        Me.Correo = correo
    End Sub







    Public Sub Guardar()
        Using conexion As MySqlConnection = Conexiontodo.ObtenerConexion()
            Try
                conexion.Open()
                Dim consulta As String = "INSERT INTO clientes (nombre, telefono, correo) VALUES (@nombre, @telefono, @correo)"
                Using comando As New MySqlCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@nombre", Me.Nombre)
                    comando.Parameters.AddWithValue("@telefono", Me.Telefono)
                    comando.Parameters.AddWithValue("@correo", Me.Correo)
                    comando.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Throw New Exception("Error al guardar cliente: " & ex.Message)
            End Try
        End Using
    End Sub

End Class
