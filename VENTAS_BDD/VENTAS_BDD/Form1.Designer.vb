<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dgvClientes = New System.Windows.Forms.DataGridView()
        Me.dgvProductos = New System.Windows.Forms.DataGridView()
        Me.dgvVentas = New System.Windows.Forms.DataGridView()
        Me.btnAltaCliente = New System.Windows.Forms.Button()
        Me.btnBajaCliente = New System.Windows.Forms.Button()
        Me.btnActualizarCliente = New System.Windows.Forms.Button()
        Me.btnBuscarCliente = New System.Windows.Forms.Button()
        Me.btnBuscarProducto = New System.Windows.Forms.Button()
        Me.btnActualizarProducto = New System.Windows.Forms.Button()
        Me.btnBajaProducto = New System.Windows.Forms.Button()
        Me.btnAltaProducto = New System.Windows.Forms.Button()
        Me.btnRegistrarVenta = New System.Windows.Forms.Button()
        Me.btnReporteVentas = New System.Windows.Forms.Button()
        Me.btnSalir = New System.Windows.Forms.Button()
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvClientes
        '
        Me.dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvClientes.Location = New System.Drawing.Point(175, 12)
        Me.dgvClientes.Name = "dgvClientes"
        Me.dgvClientes.Size = New System.Drawing.Size(467, 145)
        Me.dgvClientes.TabIndex = 0
        '
        'dgvProductos
        '
        Me.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProductos.Location = New System.Drawing.Point(175, 187)
        Me.dgvProductos.Name = "dgvProductos"
        Me.dgvProductos.Size = New System.Drawing.Size(467, 145)
        Me.dgvProductos.TabIndex = 1
        '
        'dgvVentas
        '
        Me.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvVentas.Location = New System.Drawing.Point(175, 354)
        Me.dgvVentas.Name = "dgvVentas"
        Me.dgvVentas.Size = New System.Drawing.Size(467, 145)
        Me.dgvVentas.TabIndex = 2
        '
        'btnAltaCliente
        '
        Me.btnAltaCliente.Location = New System.Drawing.Point(47, 30)
        Me.btnAltaCliente.Name = "btnAltaCliente"
        Me.btnAltaCliente.Size = New System.Drawing.Size(102, 27)
        Me.btnAltaCliente.TabIndex = 3
        Me.btnAltaCliente.Text = "Alta Cliente"
        Me.btnAltaCliente.UseVisualStyleBackColor = True
        '
        'btnBajaCliente
        '
        Me.btnBajaCliente.Location = New System.Drawing.Point(47, 64)
        Me.btnBajaCliente.Name = "btnBajaCliente"
        Me.btnBajaCliente.Size = New System.Drawing.Size(102, 27)
        Me.btnBajaCliente.TabIndex = 4
        Me.btnBajaCliente.Text = "Baja Cliente"
        Me.btnBajaCliente.UseVisualStyleBackColor = True
        '
        'btnActualizarCliente
        '
        Me.btnActualizarCliente.Location = New System.Drawing.Point(47, 97)
        Me.btnActualizarCliente.Name = "btnActualizarCliente"
        Me.btnActualizarCliente.Size = New System.Drawing.Size(102, 27)
        Me.btnActualizarCliente.TabIndex = 5
        Me.btnActualizarCliente.Text = "Actualizar Cliente"
        Me.btnActualizarCliente.UseVisualStyleBackColor = True
        '
        'btnBuscarCliente
        '
        Me.btnBuscarCliente.Location = New System.Drawing.Point(47, 130)
        Me.btnBuscarCliente.Name = "btnBuscarCliente"
        Me.btnBuscarCliente.Size = New System.Drawing.Size(102, 27)
        Me.btnBuscarCliente.TabIndex = 6
        Me.btnBuscarCliente.Text = "Buscar Cliente"
        Me.btnBuscarCliente.UseVisualStyleBackColor = True
        '
        'btnBuscarProducto
        '
        Me.btnBuscarProducto.Location = New System.Drawing.Point(47, 302)
        Me.btnBuscarProducto.Name = "btnBuscarProducto"
        Me.btnBuscarProducto.Size = New System.Drawing.Size(102, 27)
        Me.btnBuscarProducto.TabIndex = 10
        Me.btnBuscarProducto.Text = "Buscar Producto"
        Me.btnBuscarProducto.UseVisualStyleBackColor = True
        '
        'btnActualizarProducto
        '
        Me.btnActualizarProducto.Location = New System.Drawing.Point(47, 262)
        Me.btnActualizarProducto.Name = "btnActualizarProducto"
        Me.btnActualizarProducto.Size = New System.Drawing.Size(102, 34)
        Me.btnActualizarProducto.TabIndex = 9
        Me.btnActualizarProducto.Text = "Actualizar Producto"
        Me.btnActualizarProducto.UseVisualStyleBackColor = True
        '
        'btnBajaProducto
        '
        Me.btnBajaProducto.Location = New System.Drawing.Point(47, 229)
        Me.btnBajaProducto.Name = "btnBajaProducto"
        Me.btnBajaProducto.Size = New System.Drawing.Size(102, 27)
        Me.btnBajaProducto.TabIndex = 8
        Me.btnBajaProducto.Text = "Baja Producto"
        Me.btnBajaProducto.UseVisualStyleBackColor = True
        '
        'btnAltaProducto
        '
        Me.btnAltaProducto.Location = New System.Drawing.Point(47, 196)
        Me.btnAltaProducto.Name = "btnAltaProducto"
        Me.btnAltaProducto.Size = New System.Drawing.Size(102, 27)
        Me.btnAltaProducto.TabIndex = 7
        Me.btnAltaProducto.Text = "Alta Producto"
        Me.btnAltaProducto.UseVisualStyleBackColor = True
        '
        'btnRegistrarVenta
        '
        Me.btnRegistrarVenta.Location = New System.Drawing.Point(47, 394)
        Me.btnRegistrarVenta.Name = "btnRegistrarVenta"
        Me.btnRegistrarVenta.Size = New System.Drawing.Size(102, 27)
        Me.btnRegistrarVenta.TabIndex = 11
        Me.btnRegistrarVenta.Text = "RegistrarVenta"
        Me.btnRegistrarVenta.UseVisualStyleBackColor = True
        '
        'btnReporteVentas
        '
        Me.btnReporteVentas.Location = New System.Drawing.Point(47, 427)
        Me.btnReporteVentas.Name = "btnReporteVentas"
        Me.btnReporteVentas.Size = New System.Drawing.Size(102, 27)
        Me.btnReporteVentas.TabIndex = 12
        Me.btnReporteVentas.Text = "Reportar Venta"
        Me.btnReporteVentas.UseVisualStyleBackColor = True
        '
        'btnSalir
        '
        Me.btnSalir.Location = New System.Drawing.Point(68, 492)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(64, 19)
        Me.btnSalir.TabIndex = 13
        Me.btnSalir.Text = "SALIR"
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(675, 523)
        Me.Controls.Add(Me.btnSalir)
        Me.Controls.Add(Me.btnReporteVentas)
        Me.Controls.Add(Me.btnRegistrarVenta)
        Me.Controls.Add(Me.btnBuscarProducto)
        Me.Controls.Add(Me.btnActualizarProducto)
        Me.Controls.Add(Me.btnBajaProducto)
        Me.Controls.Add(Me.btnAltaProducto)
        Me.Controls.Add(Me.btnBuscarCliente)
        Me.Controls.Add(Me.btnActualizarCliente)
        Me.Controls.Add(Me.btnBajaCliente)
        Me.Controls.Add(Me.btnAltaCliente)
        Me.Controls.Add(Me.dgvVentas)
        Me.Controls.Add(Me.dgvProductos)
        Me.Controls.Add(Me.dgvClientes)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvClientes As DataGridView
    Friend WithEvents dgvProductos As DataGridView
    Friend WithEvents dgvVentas As DataGridView
    Friend WithEvents btnAltaCliente As Button
    Friend WithEvents btnBajaCliente As Button
    Friend WithEvents btnActualizarCliente As Button
    Friend WithEvents btnBuscarCliente As Button
    Friend WithEvents btnBuscarProducto As Button
    Friend WithEvents btnActualizarProducto As Button
    Friend WithEvents btnBajaProducto As Button
    Friend WithEvents btnAltaProducto As Button
    Friend WithEvents btnRegistrarVenta As Button
    Friend WithEvents btnReporteVentas As Button
    Friend WithEvents btnSalir As Button
End Class
