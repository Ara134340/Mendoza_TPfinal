<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormVenta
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
        Me.cmbClientes = New System.Windows.Forms.ComboBox()
        Me.cmbProductos = New System.Windows.Forms.ComboBox()
        Me.txtCantidad = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.clienteparaventa = New System.Windows.Forms.Label()
        Me.productoparaagregar = New System.Windows.Forms.Label()
        Me.lstItems = New System.Windows.Forms.ListBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.btnAgregarProducto = New System.Windows.Forms.Button()
        Me.btnRegistrarVenta = New System.Windows.Forms.Button()
        Me.btnCancelar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'cmbClientes
        '
        Me.cmbClientes.FormattingEnabled = True
        Me.cmbClientes.Location = New System.Drawing.Point(222, 40)
        Me.cmbClientes.Name = "cmbClientes"
        Me.cmbClientes.Size = New System.Drawing.Size(121, 21)
        Me.cmbClientes.TabIndex = 0
        '
        'cmbProductos
        '
        Me.cmbProductos.FormattingEnabled = True
        Me.cmbProductos.Location = New System.Drawing.Point(231, 78)
        Me.cmbProductos.Name = "cmbProductos"
        Me.cmbProductos.Size = New System.Drawing.Size(121, 21)
        Me.cmbProductos.TabIndex = 1
        '
        'txtCantidad
        '
        Me.txtCantidad.Location = New System.Drawing.Point(224, 115)
        Me.txtCantidad.Name = "txtCantidad"
        Me.txtCantidad.Size = New System.Drawing.Size(114, 20)
        Me.txtCantidad.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(57, 118)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(151, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Ingresa cantidad de productos"
        '
        'clienteparaventa
        '
        Me.clienteparaventa.AutoSize = True
        Me.clienteparaventa.Location = New System.Drawing.Point(57, 43)
        Me.clienteparaventa.Name = "clienteparaventa"
        Me.clienteparaventa.Size = New System.Drawing.Size(159, 13)
        Me.clienteparaventa.TabIndex = 4
        Me.clienteparaventa.Text = "Selecciona cliente para la venta"
        '
        'productoparaagregar
        '
        Me.productoparaagregar.AutoSize = True
        Me.productoparaagregar.Location = New System.Drawing.Point(57, 81)
        Me.productoparaagregar.Name = "productoparaagregar"
        Me.productoparaagregar.Size = New System.Drawing.Size(168, 13)
        Me.productoparaagregar.TabIndex = 5
        Me.productoparaagregar.Text = "Selecciona producto para agregar"
        '
        'lstItems
        '
        Me.lstItems.FormattingEnabled = True
        Me.lstItems.Location = New System.Drawing.Point(39, 264)
        Me.lstItems.Name = "lstItems"
        Me.lstItems.Size = New System.Drawing.Size(347, 82)
        Me.lstItems.TabIndex = 6
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(174, 157)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(42, 13)
        Me.lblTotal.TabIndex = 7
        Me.lblTotal.Text = "TOTAL"
        '
        'btnAgregarProducto
        '
        Me.btnAgregarProducto.Location = New System.Drawing.Point(26, 202)
        Me.btnAgregarProducto.Name = "btnAgregarProducto"
        Me.btnAgregarProducto.Size = New System.Drawing.Size(107, 27)
        Me.btnAgregarProducto.TabIndex = 8
        Me.btnAgregarProducto.Text = "Agregar Producto"
        Me.btnAgregarProducto.UseVisualStyleBackColor = True
        '
        'btnRegistrarVenta
        '
        Me.btnRegistrarVenta.Location = New System.Drawing.Point(155, 202)
        Me.btnRegistrarVenta.Name = "btnRegistrarVenta"
        Me.btnRegistrarVenta.Size = New System.Drawing.Size(107, 27)
        Me.btnRegistrarVenta.TabIndex = 9
        Me.btnRegistrarVenta.Text = "Registrar Venta"
        Me.btnRegistrarVenta.UseVisualStyleBackColor = True
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(291, 202)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(107, 27)
        Me.btnCancelar.TabIndex = 10
        Me.btnCancelar.Text = "Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'FormVenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(440, 392)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.btnRegistrarVenta)
        Me.Controls.Add(Me.btnAgregarProducto)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lstItems)
        Me.Controls.Add(Me.productoparaagregar)
        Me.Controls.Add(Me.clienteparaventa)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCantidad)
        Me.Controls.Add(Me.cmbProductos)
        Me.Controls.Add(Me.cmbClientes)
        Me.Name = "FormVenta"
        Me.Text = "FormVenta"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbClientes As ComboBox
    Friend WithEvents cmbProductos As ComboBox
    Friend WithEvents txtCantidad As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents clienteparaventa As Label
    Friend WithEvents productoparaagregar As Label
    Friend WithEvents lstItems As ListBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnAgregarProducto As Button
    Friend WithEvents btnRegistrarVenta As Button
    Friend WithEvents btnCancelar As Button
End Class
