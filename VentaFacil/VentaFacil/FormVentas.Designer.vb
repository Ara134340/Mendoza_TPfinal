<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormVentas
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnReporteVentas = New System.Windows.Forms.Button()
        Me.btnRegistrarVenta = New System.Windows.Forms.Button()
        Me.dgvVentas = New System.Windows.Forms.DataGridView()
        Me.cmbClientes = New System.Windows.Forms.ComboBox()
        Me.cmbProductos = New System.Windows.Forms.ComboBox()
        Me.txtCantidad = New System.Windows.Forms.TextBox()
        Me.txtFechaInicio = New System.Windows.Forms.TextBox()
        Me.txtFechaFin = New System.Windows.Forms.TextBox()
        Me.lblSeleccionarCliente = New System.Windows.Forms.Label()
        Me.lblSeleccionarProducto = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblFechaInicio = New System.Windows.Forms.Label()
        Me.lblFechaFin = New System.Windows.Forms.Label()
        Me.lblTOTALVENTA = New System.Windows.Forms.Label()
        Me.btnAgregarProductoVenta = New System.Windows.Forms.Button()
        Me.btnLImpiar = New System.Windows.Forms.Button()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnReporteVentas
        '
        Me.btnReporteVentas.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnReporteVentas.Location = New System.Drawing.Point(544, 158)
        Me.btnReporteVentas.Name = "btnReporteVentas"
        Me.btnReporteVentas.Size = New System.Drawing.Size(151, 36)
        Me.btnReporteVentas.TabIndex = 15
        Me.btnReporteVentas.Text = "Reportar Venta"
        Me.btnReporteVentas.UseVisualStyleBackColor = True
        '
        'btnRegistrarVenta
        '
        Me.btnRegistrarVenta.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnRegistrarVenta.Location = New System.Drawing.Point(405, 437)
        Me.btnRegistrarVenta.Name = "btnRegistrarVenta"
        Me.btnRegistrarVenta.Size = New System.Drawing.Size(172, 36)
        Me.btnRegistrarVenta.TabIndex = 14
        Me.btnRegistrarVenta.Text = "Registrar Venta"
        Me.btnRegistrarVenta.UseVisualStyleBackColor = True
        '
        'dgvVentas
        '
        Me.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvVentas.Location = New System.Drawing.Point(44, 30)
        Me.dgvVentas.Name = "dgvVentas"
        Me.dgvVentas.Size = New System.Drawing.Size(424, 194)
        Me.dgvVentas.TabIndex = 16
        '
        'cmbClientes
        '
        Me.cmbClientes.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.cmbClientes.FormattingEnabled = True
        Me.cmbClientes.Location = New System.Drawing.Point(538, 268)
        Me.cmbClientes.Name = "cmbClientes"
        Me.cmbClientes.Size = New System.Drawing.Size(167, 28)
        Me.cmbClientes.TabIndex = 17
        '
        'cmbProductos
        '
        Me.cmbProductos.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.cmbProductos.FormattingEnabled = True
        Me.cmbProductos.Location = New System.Drawing.Point(538, 316)
        Me.cmbProductos.Name = "cmbProductos"
        Me.cmbProductos.Size = New System.Drawing.Size(167, 28)
        Me.cmbProductos.TabIndex = 18
        '
        'txtCantidad
        '
        Me.txtCantidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.txtCantidad.Location = New System.Drawing.Point(529, 357)
        Me.txtCantidad.Name = "txtCantidad"
        Me.txtCantidad.Size = New System.Drawing.Size(108, 27)
        Me.txtCantidad.TabIndex = 19
        '
        'txtFechaInicio
        '
        Me.txtFechaInicio.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.txtFechaInicio.Location = New System.Drawing.Point(605, 58)
        Me.txtFechaInicio.Name = "txtFechaInicio"
        Me.txtFechaInicio.Size = New System.Drawing.Size(108, 27)
        Me.txtFechaInicio.TabIndex = 20
        '
        'txtFechaFin
        '
        Me.txtFechaFin.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.txtFechaFin.Location = New System.Drawing.Point(605, 109)
        Me.txtFechaFin.Name = "txtFechaFin"
        Me.txtFechaFin.Size = New System.Drawing.Size(108, 27)
        Me.txtFechaFin.TabIndex = 21
        '
        'lblSeleccionarCliente
        '
        Me.lblSeleccionarCliente.AutoSize = True
        Me.lblSeleccionarCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.lblSeleccionarCliente.Location = New System.Drawing.Point(335, 271)
        Me.lblSeleccionarCliente.Name = "lblSeleccionarCliente"
        Me.lblSeleccionarCliente.Size = New System.Drawing.Size(174, 22)
        Me.lblSeleccionarCliente.TabIndex = 22
        Me.lblSeleccionarCliente.Text = "Selecciona al cliente"
        '
        'lblSeleccionarProducto
        '
        Me.lblSeleccionarProducto.AutoSize = True
        Me.lblSeleccionarProducto.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.lblSeleccionarProducto.Location = New System.Drawing.Point(335, 319)
        Me.lblSeleccionarProducto.Name = "lblSeleccionarProducto"
        Me.lblSeleccionarProducto.Size = New System.Drawing.Size(192, 22)
        Me.lblSeleccionarProducto.TabIndex = 23
        Me.lblSeleccionarProducto.Text = "Selecciona al producto"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.Label1.Location = New System.Drawing.Point(335, 360)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(161, 22)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Ingrese la cantidad"
        '
        'lblFechaInicio
        '
        Me.lblFechaInicio.AutoSize = True
        Me.lblFechaInicio.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.lblFechaInicio.Location = New System.Drawing.Point(493, 61)
        Me.lblFechaInicio.Name = "lblFechaInicio"
        Me.lblFechaInicio.Size = New System.Drawing.Size(106, 22)
        Me.lblFechaInicio.TabIndex = 25
        Me.lblFechaInicio.Text = "Fecha inicio"
        '
        'lblFechaFin
        '
        Me.lblFechaFin.AutoSize = True
        Me.lblFechaFin.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.lblFechaFin.Location = New System.Drawing.Point(493, 114)
        Me.lblFechaFin.Name = "lblFechaFin"
        Me.lblFechaFin.Size = New System.Drawing.Size(84, 22)
        Me.lblFechaFin.TabIndex = 26
        Me.lblFechaFin.Text = "Fecha fin"
        '
        'lblTOTALVENTA
        '
        Me.lblTOTALVENTA.AutoSize = True
        Me.lblTOTALVENTA.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.lblTOTALVENTA.Location = New System.Drawing.Point(335, 398)
        Me.lblTOTALVENTA.Name = "lblTOTALVENTA"
        Me.lblTOTALVENTA.Size = New System.Drawing.Size(144, 22)
        Me.lblTOTALVENTA.TabIndex = 27
        Me.lblTOTALVENTA.Text = "Total de la venta"
        '
        'btnAgregarProductoVenta
        '
        Me.btnAgregarProductoVenta.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnAgregarProductoVenta.Location = New System.Drawing.Point(529, 390)
        Me.btnAgregarProductoVenta.Name = "btnAgregarProductoVenta"
        Me.btnAgregarProductoVenta.Size = New System.Drawing.Size(200, 36)
        Me.btnAgregarProductoVenta.TabIndex = 28
        Me.btnAgregarProductoVenta.Text = "Agregar otro producto"
        Me.btnAgregarProductoVenta.UseVisualStyleBackColor = True
        '
        'btnLImpiar
        '
        Me.btnLImpiar.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnLImpiar.Location = New System.Drawing.Point(80, 426)
        Me.btnLImpiar.Name = "btnLImpiar"
        Me.btnLImpiar.Size = New System.Drawing.Size(77, 36)
        Me.btnLImpiar.TabIndex = 29
        Me.btnLImpiar.Text = "Limpiar"
        Me.btnLImpiar.UseVisualStyleBackColor = True
        '
        'FormVentas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(759, 485)
        Me.Controls.Add(Me.btnLImpiar)
        Me.Controls.Add(Me.btnAgregarProductoVenta)
        Me.Controls.Add(Me.lblTOTALVENTA)
        Me.Controls.Add(Me.lblFechaFin)
        Me.Controls.Add(Me.lblFechaInicio)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblSeleccionarProducto)
        Me.Controls.Add(Me.lblSeleccionarCliente)
        Me.Controls.Add(Me.txtFechaFin)
        Me.Controls.Add(Me.txtFechaInicio)
        Me.Controls.Add(Me.txtCantidad)
        Me.Controls.Add(Me.cmbProductos)
        Me.Controls.Add(Me.cmbClientes)
        Me.Controls.Add(Me.dgvVentas)
        Me.Controls.Add(Me.btnReporteVentas)
        Me.Controls.Add(Me.btnRegistrarVenta)
        Me.Name = "FormVentas"
        Me.Text = "FormVentas"
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnReporteVentas As Button
    Friend WithEvents btnRegistrarVenta As Button
    Friend WithEvents dgvVentas As DataGridView
    Friend WithEvents cmbClientes As ComboBox
    Friend WithEvents cmbProductos As ComboBox
    Friend WithEvents txtCantidad As TextBox
    Friend WithEvents txtFechaInicio As TextBox
    Friend WithEvents txtFechaFin As TextBox
    Friend WithEvents lblSeleccionarCliente As Label
    Friend WithEvents lblSeleccionarProducto As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblFechaInicio As Label
    Friend WithEvents lblFechaFin As Label
    Friend WithEvents lblTOTALVENTA As Label
    Friend WithEvents btnAgregarProductoVenta As Button
    Friend WithEvents btnLImpiar As Button
End Class
