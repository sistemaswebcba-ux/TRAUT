namespace Concesionaria
{
    partial class FrmOrdenPago
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOrdenPago));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTotalaPagar = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtElectronico = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTranferencia = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEfectivo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtTotalCheque = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.GrillaChequeCobrar = new System.Windows.Forms.DataGridView();
            this.txtImporteCheque = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtCodChequeCobrar = new System.Windows.Forms.TextBox();
            this.btnBuscarChequeCobrar = new System.Windows.Forms.Button();
            this.btnQuitarChequeCobrar = new System.Windows.Forms.Button();
            this.btnAgregarChequeCobrar = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnAgregarCheque = new System.Windows.Forms.Button();
            this.txtTotalChequeEmitido = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.GrillaChequePagar = new System.Windows.Forms.DataGridView();
            this.btnBuscarChequeEmitido = new System.Windows.Forms.Button();
            this.btnQuitarChequeEmitido = new System.Windows.Forms.Button();
            this.btnAgregarChequeEmitido = new System.Windows.Forms.Button();
            this.txtImporteChequeEmitido = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCodChequeEmitido = new System.Windows.Forms.TextBox();
            this.txtProveedor = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAbrirCompra = new System.Windows.Forms.Button();
            this.btnBuscarCompra = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.Grilla = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.txtConcepto = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GrillaChequeCobrar)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GrillaChequePagar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Grilla)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnImprimir);
            this.groupBox1.Controls.Add(this.txtConcepto);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtTotalaPagar);
            this.groupBox1.Controls.Add(this.btnRegistrar);
            this.groupBox1.Controls.Add(this.tabControl1);
            this.groupBox1.Controls.Add(this.txtProveedor);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dpFecha);
            this.groupBox1.Controls.Add(this.btnEliminar);
            this.groupBox1.Controls.Add(this.btnAbrirCompra);
            this.groupBox1.Controls.Add(this.btnBuscarCompra);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtTotal);
            this.groupBox1.Controls.Add(this.Grilla);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(784, 478);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Listado de Resumen Proveedor";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(373, 249);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(94, 17);
            this.label11.TabIndex = 77;
            this.label11.Text = "Total a Pagar";
            // 
            // txtTotalaPagar
            // 
            this.txtTotalaPagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalaPagar.Location = new System.Drawing.Point(473, 249);
            this.txtTotalaPagar.Name = "txtTotalaPagar";
            this.txtTotalaPagar.ReadOnly = true;
            this.txtTotalaPagar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTotalaPagar.Size = new System.Drawing.Size(100, 23);
            this.txtTotalaPagar.TabIndex = 78;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(686, 436);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(75, 36);
            this.btnRegistrar.TabIndex = 76;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(17, 278);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(748, 152);
            this.tabControl1.TabIndex = 75;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage1.Controls.Add(this.txtElectronico);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.txtTranferencia);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.txtEfectivo);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(740, 123);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Contado";
            // 
            // txtElectronico
            // 
            this.txtElectronico.Location = new System.Drawing.Point(99, 53);
            this.txtElectronico.Name = "txtElectronico";
            this.txtElectronico.Size = new System.Drawing.Size(165, 23);
            this.txtElectronico.TabIndex = 79;
            this.txtElectronico.Leave += new System.EventHandler(this.txtElectronico_Leave);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 53);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 17);
            this.label6.TabIndex = 78;
            this.label6.Text = "Electronico";
            // 
            // txtTranferencia
            // 
            this.txtTranferencia.Location = new System.Drawing.Point(387, 15);
            this.txtTranferencia.Name = "txtTranferencia";
            this.txtTranferencia.Size = new System.Drawing.Size(165, 23);
            this.txtTranferencia.TabIndex = 77;
            this.txtTranferencia.Leave += new System.EventHandler(this.txtTranferencia_Leave);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(285, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 17);
            this.label5.TabIndex = 76;
            this.label5.Text = "Transferencia";
            // 
            // txtEfectivo
            // 
            this.txtEfectivo.Location = new System.Drawing.Point(99, 15);
            this.txtEfectivo.Name = "txtEfectivo";
            this.txtEfectivo.Size = new System.Drawing.Size(165, 23);
            this.txtEfectivo.TabIndex = 75;
            this.txtEfectivo.Leave += new System.EventHandler(this.txtEfectivo_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 17);
            this.label3.TabIndex = 74;
            this.label3.Text = "Efectivo";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage2.Controls.Add(this.txtTotalCheque);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.GrillaChequeCobrar);
            this.tabPage2.Controls.Add(this.txtImporteCheque);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.txtCodChequeCobrar);
            this.tabPage2.Controls.Add(this.btnBuscarChequeCobrar);
            this.tabPage2.Controls.Add(this.btnQuitarChequeCobrar);
            this.tabPage2.Controls.Add(this.btnAgregarChequeCobrar);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(740, 123);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Cheques Recibidos";
            // 
            // txtTotalCheque
            // 
            this.txtTotalCheque.Enabled = false;
            this.txtTotalCheque.Location = new System.Drawing.Point(77, 57);
            this.txtTotalCheque.Name = "txtTotalCheque";
            this.txtTotalCheque.ReadOnly = true;
            this.txtTotalCheque.Size = new System.Drawing.Size(100, 23);
            this.txtTotalCheque.TabIndex = 94;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(16, 57);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 17);
            this.label8.TabIndex = 93;
            this.label8.Text = "Total";
            // 
            // GrillaChequeCobrar
            // 
            this.GrillaChequeCobrar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GrillaChequeCobrar.Location = new System.Drawing.Point(321, 13);
            this.GrillaChequeCobrar.Name = "GrillaChequeCobrar";
            this.GrillaChequeCobrar.Size = new System.Drawing.Size(403, 104);
            this.GrillaChequeCobrar.TabIndex = 92;
            // 
            // txtImporteCheque
            // 
            this.txtImporteCheque.Enabled = false;
            this.txtImporteCheque.Location = new System.Drawing.Point(77, 24);
            this.txtImporteCheque.Name = "txtImporteCheque";
            this.txtImporteCheque.ReadOnly = true;
            this.txtImporteCheque.Size = new System.Drawing.Size(100, 23);
            this.txtImporteCheque.TabIndex = 88;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 17);
            this.label7.TabIndex = 87;
            this.label7.Text = "Importe";
            // 
            // txtCodChequeCobrar
            // 
            this.txtCodChequeCobrar.BackColor = System.Drawing.Color.Red;
            this.txtCodChequeCobrar.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCodChequeCobrar.Location = new System.Drawing.Point(76, 86);
            this.txtCodChequeCobrar.Name = "txtCodChequeCobrar";
            this.txtCodChequeCobrar.Size = new System.Drawing.Size(51, 23);
            this.txtCodChequeCobrar.TabIndex = 86;
            this.txtCodChequeCobrar.Visible = false;
            // 
            // btnBuscarChequeCobrar
            // 
            this.btnBuscarChequeCobrar.Image = global::Concesionaria.Properties.Resources.carpeta;
            this.btnBuscarChequeCobrar.Location = new System.Drawing.Point(183, 22);
            this.btnBuscarChequeCobrar.Name = "btnBuscarChequeCobrar";
            this.btnBuscarChequeCobrar.Size = new System.Drawing.Size(40, 29);
            this.btnBuscarChequeCobrar.TabIndex = 91;
            this.btnBuscarChequeCobrar.UseVisualStyleBackColor = true;
            this.btnBuscarChequeCobrar.Click += new System.EventHandler(this.btnBuscarChequeCobrar_Click);
            // 
            // btnQuitarChequeCobrar
            // 
            this.btnQuitarChequeCobrar.Image = ((System.Drawing.Image)(resources.GetObject("btnQuitarChequeCobrar.Image")));
            this.btnQuitarChequeCobrar.Location = new System.Drawing.Point(275, 21);
            this.btnQuitarChequeCobrar.Name = "btnQuitarChequeCobrar";
            this.btnQuitarChequeCobrar.Size = new System.Drawing.Size(40, 29);
            this.btnQuitarChequeCobrar.TabIndex = 90;
            this.btnQuitarChequeCobrar.UseVisualStyleBackColor = true;
            this.btnQuitarChequeCobrar.Click += new System.EventHandler(this.btnQuitarChequeCobrar_Click);
            // 
            // btnAgregarChequeCobrar
            // 
            this.btnAgregarChequeCobrar.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarChequeCobrar.Image")));
            this.btnAgregarChequeCobrar.Location = new System.Drawing.Point(229, 22);
            this.btnAgregarChequeCobrar.Name = "btnAgregarChequeCobrar";
            this.btnAgregarChequeCobrar.Size = new System.Drawing.Size(40, 29);
            this.btnAgregarChequeCobrar.TabIndex = 89;
            this.btnAgregarChequeCobrar.UseVisualStyleBackColor = true;
            this.btnAgregarChequeCobrar.Click += new System.EventHandler(this.btnAgregarCliente_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage3.Controls.Add(this.btnAgregarCheque);
            this.tabPage3.Controls.Add(this.txtTotalChequeEmitido);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.GrillaChequePagar);
            this.tabPage3.Controls.Add(this.btnBuscarChequeEmitido);
            this.tabPage3.Controls.Add(this.btnQuitarChequeEmitido);
            this.tabPage3.Controls.Add(this.btnAgregarChequeEmitido);
            this.tabPage3.Controls.Add(this.txtImporteChequeEmitido);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.txtCodChequeEmitido);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(740, 123);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Cheques Emitidos";
            // 
            // btnAgregarCheque
            // 
            this.btnAgregarCheque.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarCheque.Image")));
            this.btnAgregarCheque.Location = new System.Drawing.Point(183, 18);
            this.btnAgregarCheque.Name = "btnAgregarCheque";
            this.btnAgregarCheque.Size = new System.Drawing.Size(40, 29);
            this.btnAgregarCheque.TabIndex = 104;
            this.btnAgregarCheque.UseVisualStyleBackColor = true;
            this.btnAgregarCheque.Click += new System.EventHandler(this.btnAgregarCheque_Click);
            // 
            // txtTotalChequeEmitido
            // 
            this.txtTotalChequeEmitido.Enabled = false;
            this.txtTotalChequeEmitido.Location = new System.Drawing.Point(77, 53);
            this.txtTotalChequeEmitido.Name = "txtTotalChequeEmitido";
            this.txtTotalChequeEmitido.ReadOnly = true;
            this.txtTotalChequeEmitido.Size = new System.Drawing.Size(100, 23);
            this.txtTotalChequeEmitido.TabIndex = 103;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(16, 53);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 17);
            this.label9.TabIndex = 102;
            this.label9.Text = "Total";
            // 
            // GrillaChequePagar
            // 
            this.GrillaChequePagar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GrillaChequePagar.Location = new System.Drawing.Point(321, 9);
            this.GrillaChequePagar.Name = "GrillaChequePagar";
            this.GrillaChequePagar.Size = new System.Drawing.Size(416, 104);
            this.GrillaChequePagar.TabIndex = 101;
            // 
            // btnBuscarChequeEmitido
            // 
            this.btnBuscarChequeEmitido.Image = global::Concesionaria.Properties.Resources.carpeta;
            this.btnBuscarChequeEmitido.Location = new System.Drawing.Point(275, 53);
            this.btnBuscarChequeEmitido.Name = "btnBuscarChequeEmitido";
            this.btnBuscarChequeEmitido.Size = new System.Drawing.Size(40, 29);
            this.btnBuscarChequeEmitido.TabIndex = 100;
            this.btnBuscarChequeEmitido.UseVisualStyleBackColor = true;
            this.btnBuscarChequeEmitido.Click += new System.EventHandler(this.btnBuscarChequeEmitido_Click);
            // 
            // btnQuitarChequeEmitido
            // 
            this.btnQuitarChequeEmitido.Image = ((System.Drawing.Image)(resources.GetObject("btnQuitarChequeEmitido.Image")));
            this.btnQuitarChequeEmitido.Location = new System.Drawing.Point(275, 17);
            this.btnQuitarChequeEmitido.Name = "btnQuitarChequeEmitido";
            this.btnQuitarChequeEmitido.Size = new System.Drawing.Size(40, 29);
            this.btnQuitarChequeEmitido.TabIndex = 99;
            this.btnQuitarChequeEmitido.UseVisualStyleBackColor = true;
            this.btnQuitarChequeEmitido.Click += new System.EventHandler(this.btnQuitarChequeEmitido_Click);
            // 
            // btnAgregarChequeEmitido
            // 
            this.btnAgregarChequeEmitido.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregarChequeEmitido.Image")));
            this.btnAgregarChequeEmitido.Location = new System.Drawing.Point(229, 18);
            this.btnAgregarChequeEmitido.Name = "btnAgregarChequeEmitido";
            this.btnAgregarChequeEmitido.Size = new System.Drawing.Size(40, 29);
            this.btnAgregarChequeEmitido.TabIndex = 98;
            this.btnAgregarChequeEmitido.UseVisualStyleBackColor = true;
            this.btnAgregarChequeEmitido.Click += new System.EventHandler(this.btnAgregarChequeEmitido_Click);
            // 
            // txtImporteChequeEmitido
            // 
            this.txtImporteChequeEmitido.Enabled = false;
            this.txtImporteChequeEmitido.Location = new System.Drawing.Point(77, 20);
            this.txtImporteChequeEmitido.Name = "txtImporteChequeEmitido";
            this.txtImporteChequeEmitido.ReadOnly = true;
            this.txtImporteChequeEmitido.Size = new System.Drawing.Size(100, 23);
            this.txtImporteChequeEmitido.TabIndex = 97;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(16, 20);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 17);
            this.label10.TabIndex = 96;
            this.label10.Text = "Importe";
            // 
            // txtCodChequeEmitido
            // 
            this.txtCodChequeEmitido.BackColor = System.Drawing.Color.Red;
            this.txtCodChequeEmitido.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCodChequeEmitido.Location = new System.Drawing.Point(76, 82);
            this.txtCodChequeEmitido.Name = "txtCodChequeEmitido";
            this.txtCodChequeEmitido.Size = new System.Drawing.Size(51, 23);
            this.txtCodChequeEmitido.TabIndex = 95;
            this.txtCodChequeEmitido.Visible = false;
            // 
            // txtProveedor
            // 
            this.txtProveedor.Location = new System.Drawing.Point(234, 27);
            this.txtProveedor.Name = "txtProveedor";
            this.txtProveedor.ReadOnly = true;
            this.txtProveedor.Size = new System.Drawing.Size(165, 23);
            this.txtProveedor.TabIndex = 74;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(154, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 17);
            this.label1.TabIndex = 73;
            this.label1.Text = "Proveedor";
            // 
            // dpFecha
            // 
            this.dpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dpFecha.Location = new System.Drawing.Point(61, 28);
            this.dpFecha.Name = "dpFecha";
            this.dpFecha.Size = new System.Drawing.Size(87, 23);
            this.dpFecha.TabIndex = 72;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Image = global::Concesionaria.Properties.Resources.cancel;
            this.btnEliminar.Location = new System.Drawing.Point(354, -7);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(34, 30);
            this.btnEliminar.TabIndex = 53;
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Visible = false;
            // 
            // btnAbrirCompra
            // 
            this.btnAbrirCompra.Image = global::Concesionaria.Properties.Resources.carpeta;
            this.btnAbrirCompra.Location = new System.Drawing.Point(314, 0);
            this.btnAbrirCompra.Name = "btnAbrirCompra";
            this.btnAbrirCompra.Size = new System.Drawing.Size(34, 30);
            this.btnAbrirCompra.TabIndex = 52;
            this.btnAbrirCompra.UseVisualStyleBackColor = true;
            this.btnAbrirCompra.Visible = false;
            this.btnAbrirCompra.Click += new System.EventHandler(this.btnAbrirCompra_Click);
            // 
            // btnBuscarCompra
            // 
            this.btnBuscarCompra.Image = global::Concesionaria.Properties.Resources.zoom;
            this.btnBuscarCompra.Location = new System.Drawing.Point(394, -7);
            this.btnBuscarCompra.Name = "btnBuscarCompra";
            this.btnBuscarCompra.Size = new System.Drawing.Size(34, 30);
            this.btnBuscarCompra.TabIndex = 51;
            this.btnBuscarCompra.UseVisualStyleBackColor = true;
            this.btnBuscarCompra.Visible = false;
            this.btnBuscarCompra.Click += new System.EventHandler(this.btnBuscarCompra_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(573, 249);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 17);
            this.label4.TabIndex = 47;
            this.label4.Text = "Total Deuda";
            // 
            // txtTotal
            // 
            this.txtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(665, 249);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTotal.Size = new System.Drawing.Size(100, 23);
            this.txtTotal.TabIndex = 48;
            // 
            // Grilla
            // 
            this.Grilla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Grilla.Location = new System.Drawing.Point(17, 57);
            this.Grilla.Name = "Grilla";
            this.Grilla.ReadOnly = true;
            this.Grilla.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Grilla.Size = new System.Drawing.Size(744, 173);
            this.Grilla.TabIndex = 45;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 17);
            this.label2.TabIndex = 40;
            this.label2.Text = "Fecha ";
            // 
            // txtConcepto
            // 
            this.txtConcepto.Location = new System.Drawing.Point(482, 27);
            this.txtConcepto.Name = "txtConcepto";
            this.txtConcepto.ReadOnly = true;
            this.txtConcepto.Size = new System.Drawing.Size(279, 23);
            this.txtConcepto.TabIndex = 80;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(408, 30);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 17);
            this.label12.TabIndex = 79;
            this.label12.Text = "Concepto";
            // 
            // btnImprimir
            // 
            this.btnImprimir.Location = new System.Drawing.Point(605, 436);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(75, 36);
            this.btnImprimir.TabIndex = 81;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // FrmOrdenPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(806, 509);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmOrdenPago";
            this.Text = "Orden de Pago";
            this.Load += new System.EventHandler(this.FrmOrdenPago_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GrillaChequeCobrar)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GrillaChequePagar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Grilla)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtProveedor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dpFecha;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAbrirCompra;
        private System.Windows.Forms.Button btnBuscarCompra;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.DataGridView Grilla;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox txtEfectivo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTranferencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.TextBox txtElectronico;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnBuscarChequeCobrar;
        private System.Windows.Forms.Button btnQuitarChequeCobrar;
        private System.Windows.Forms.Button btnAgregarChequeCobrar;
        private System.Windows.Forms.TextBox txtImporteCheque;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtCodChequeCobrar;
        private System.Windows.Forms.DataGridView GrillaChequeCobrar;
        private System.Windows.Forms.TextBox txtTotalCheque;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox txtTotalChequeEmitido;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView GrillaChequePagar;
        private System.Windows.Forms.Button btnBuscarChequeEmitido;
        private System.Windows.Forms.Button btnQuitarChequeEmitido;
        private System.Windows.Forms.Button btnAgregarChequeEmitido;
        private System.Windows.Forms.TextBox txtImporteChequeEmitido;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtCodChequeEmitido;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtTotalaPagar;
        private System.Windows.Forms.Button btnAgregarCheque;
        private System.Windows.Forms.TextBox txtConcepto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnImprimir;
    }
}