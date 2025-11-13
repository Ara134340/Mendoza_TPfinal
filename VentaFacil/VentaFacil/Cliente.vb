Public Class Cliente
    Private _id As Integer
    Private _nombre As String
    Private _telefono As String
    Private _correo As String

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

    Public Property Telefono() As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
        End Set
    End Property

    Public Property Correo() As String
        Get
            Return _correo
        End Get
        Set(value As String)
            If Not value.Contains("@") Then
                Throw New ArgumentException("El correo debe contener @")
            End If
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







    Public Function EsValido() As Boolean
        Return Not String.IsNullOrEmpty(_nombre) AndAlso _correo.Contains("@")
    End Function







    Public Overrides Function ToString() As String
        Return $"Cliente: {_nombre} - Tel: {_telefono} - Email: {_correo}"
    End Function
End Class
