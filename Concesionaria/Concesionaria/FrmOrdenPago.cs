using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Concesionaria.Clases;
using System.Data.SqlClient;

namespace Concesionaria
{
    public partial class FrmOrdenPago : FrmBase 
    {
        DataTable tbChequeCobrar;
        DataTable tbChequePagar;
        public FrmOrdenPago()
        {
            Inicializar();
            InitializeComponent();
        }

        private void FrmOrdenPago_Load(object sender, EventArgs e)
        {
            
            if (Principal.CodOrden !=null)
            {
                BuscarOrden(Convert.ToInt32 (Principal.CodOrden));
            }
            else
            {
                CargarProveedor(Convert.ToInt32(Principal.CodProveedor));
                CargarDeudas();
            }
           
           
        }

        private void Inicializar()
        {
            cFunciones fun = new Clases.cFunciones();
            string Col = "CodCheque;NumeroCheque;Importe";
            tbChequeCobrar = fun.CrearTabla(Col);
            tbChequePagar = fun.CrearTabla(Col);
        }

        private void BuscarOrden (Int32 CodOrden)
        {
            cFunciones fun = new cFunciones();
            cOrdenPago Orden = new cOrdenPago();
            DataTable trdo = Orden.GetOrdenxCodigo(CodOrden);
            Double Efectivo = 0;
            Double Tranferencia = 0;
            Double Electronico = 0;
            Double Total = 0;  
            if (trdo.Rows.Count >0)
            {
                Efectivo = Convert.ToDouble(trdo.Rows[0]["Efectivo"]);
                Tranferencia = Convert.ToDouble(trdo.Rows[0]["Tranferencia"]);
                Electronico = Convert.ToDouble(trdo.Rows[0]["Electronico"]);
                Total = Convert.ToDouble(trdo.Rows[0]["Total"]);
                if (Efectivo > 0)
                    txtEfectivo.Text = fun.SepararDecimales(Efectivo.ToString ());
                if (Tranferencia>0)
                    txtTranferencia.Text = fun.SepararDecimales(Tranferencia.ToString());
                if (Total >0)
                    txtTotal.Text = fun.SepararDecimales(Total.ToString());
                if (Electronico > 0)
                    txtElectronico.Text = fun.SepararDecimales(Electronico.ToString());
            } 
            string Col = "40;40;20";
            DataTable tbDetalle = Orden.GetDetalleOrdenxCodigo(CodOrden);
            tbDetalle = fun.TablaaMiles(tbDetalle, "Importe");
            Grilla.DataSource = tbDetalle;
            fun.AnchoColumnas(Grilla, Col);
            btnRegistrar.Enabled = false;
          
            DataTable tbChequeCobrar = Orden.GetChequeCobrarxOrdenPago(CodOrden);
            if (tbChequeCobrar.Rows.Count >0)
            {
                if (tbChequeCobrar.Rows[0]["CodCheque"].ToString ()!="")
                {    
                    tbChequeCobrar = fun.TablaaMiles(tbChequeCobrar, "Importe");                   
                    GrillaChequeCobrar.DataSource = tbChequeCobrar;
                    fun.AnchoColumnas(GrillaChequeCobrar, "0;50;50");
                    Double TotalChequeCobrar = fun.TotalizarColumna(tbChequeCobrar, "Importe");
                    txtTotalCheque.Text = fun.SepararDecimales(TotalChequeCobrar.ToString());
                }
            }

            DataTable tbChequePagar = Orden.GetChequePagarxOrdenPago(CodOrden);
            if (tbChequePagar.Rows.Count > 0)
            {
                if (tbChequePagar.Rows[0]["CodCheque"].ToString() != "")
                {    
                    tbChequePagar = fun.TablaaMiles(tbChequePagar, "Importe");                   
                    GrillaChequePagar.DataSource = tbChequePagar;
                    fun.AnchoColumnas(GrillaChequePagar, "0;50;50");
                    Double TotalChequePagar = fun.TotalizarColumna(tbChequePagar, "Importe");
                    txtTotalChequeEmitido.Text = fun.SepararDecimales(TotalChequePagar.ToString());
                }
            }
            btnAgregarChequeCobrar.Enabled = false;
            btnAgregarChequeEmitido.Enabled = false;
            btnQuitarChequeCobrar.Enabled = false;
            btnQuitarChequeEmitido.Enabled = false;  
            CalcualarTotalaPagar();
        }

        private void CargarProveedor(Int32 CodProveedor)
        {
            cProveedor Prov = new cProveedor();
            DataTable tbProv = Prov.GetProveedor(CodProveedor);
            if (tbProv.Rows.Count > 0)
            {
                txtProveedor.Text = tbProv.Rows[0]["Nombre"].ToString();
            }
        }

        private void CargarDeudas()
        {
            Double Total = 0;
            cFunciones fun = new cFunciones();
            string ListadoDeudas = Principal.ListadoDeuda;
            cDeudaProveedor Deuda = new Clases.cDeudaProveedor();
            DataTable trdo = Deuda.GetDeudasVarias(ListadoDeudas);
            trdo = fun.TablaaMiles(trdo, "Importe");
            trdo = fun.TablaaMiles(trdo, "Saldo");
            Grilla.DataSource = trdo;
            Total = fun.TotalizarColumna(trdo, "Saldo");
            txtTotal.Text = fun.FormatoEnteroMiles(Total.ToString ());
            fun.AnchoColumnas(Grilla, "0;30;40;15;15");
            Grilla.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            Grilla.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            Grilla.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            Grilla.Columns[4].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void btnAbrirCompra_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscarCompra_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Double Efectivo = 0, Tranferencia = 0;
            Double Total = 0, TotalEntrega = 0, Electronico = 0;
            Double Saldo = 0;
            Double SaldoDeuda = 0;
            Double TotalCheoque = 0;
            Double TotalChequePagar = 0;
            string DescripcionConcepto = "";
            string Concepto = "";
            cFunciones fun = new cFunciones();
            cPagoProveedor pago = new Clases.cPagoProveedor();
            cDeudaProveedor Deuda = new cDeudaProveedor();
            cCuentaProveedor Cuenta = new cCuentaProveedor();
            cMovimientoProveedor movProv = new cMovimientoProveedor();
            if (txtEfectivo.Text !="")
            {
                Efectivo = fun.ToDouble(txtEfectivo.Text);
            }
            
            if (txtTranferencia.Text != "")
            {
                Tranferencia = fun.ToDouble(txtTranferencia.Text);
            }
             
            if (txtElectronico.Text != "")
            {
                Electronico = fun.ToDouble(txtElectronico.Text);
            }

            if (txtTotal.Text !="")
            {
                Total = fun.ToDouble(txtTotal.Text);
            }

            if (txtTotalCheque.Text !="")
            {
                TotalCheoque = fun.ToDouble(txtTotalCheque.Text);
            }
                
            if (txtTotalChequeEmitido.Text != "")
            {
                TotalChequePagar = fun.ToDouble(txtTotalChequeEmitido.Text);
            }

            DescripcionConcepto = txtConcepto.Text;
            Concepto = "Pago Proveedor " + txtProveedor.Text;
            TotalEntrega = Efectivo + Tranferencia + Electronico + TotalCheoque + TotalChequePagar;
            if (Saldo <0)
            {
                MessageBox.Show("El importe a pagar supera la deuda ");
                return;
            }
            Saldo = Total - TotalEntrega;
            if (Saldo >=0)
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = Clases.cConexion.Cadenacon();
                con.Open();
                SqlTransaction Transaccion;
                Transaccion = con.BeginTransaction();
                Int32 CodOrden = 0;
                Int32 CodDeuda = 0;
                Int32 CodPago = 0;
                Double ImporteTotalPagado = 0;
                Int32 CodCuentaProveedor = 0;
                Double Importe = 0;
                if (Grilla.Rows.Count > 1)
                    CodCuentaProveedor = GetCodCuentaProveedorxCodDeuda(Convert.ToInt32(Grilla.Rows[0].Cells[0].Value));
                cOrdenPago Orden = new cOrdenPago();
                try
                {
                    //inserto el pago 
                    //averiguar si el pago es solo x una cuenta
                    //de proveedor, ya que si pago dos cuentas distantas
                    ImporteTotalPagado = Efectivo + Tranferencia + Electronico;
                    CodPago = pago.Insertar(con, Transaccion, dpFecha.Value, ImporteTotalPagado, Concepto, 0, null, CodCuentaProveedor, Efectivo  , Tranferencia, Electronico  );
                    double SaldoAnterior = Cuenta.GetSaldo(CodCuentaProveedor);
                    Double SaldoCuentaProv = movProv.GetSaldo(CodCuentaProveedor);
                    SaldoCuentaProv = SaldoCuentaProv - ImporteTotalPagado;
                    movProv.InsertarTran(con, Transaccion, CodCuentaProveedor, dpFecha.Value , Concepto, 0, ImporteTotalPagado, SaldoCuentaProv, 0, CodPago, SaldoAnterior);
                    Cuenta.ActuaizarSaldoTran(con, Transaccion, CodCuentaProveedor, SaldoCuentaProv);
                  
                    //Cuenta.ActuaizarSaldoRestandoTran(con, Transaccion, CodCuentaProveedor, -1 * ImporteTotalPagado);
                   //esto eta de mas
                 //   CodPago = pago.Insertar(con, Transaccion, dpFecha.Value, Efectivo, Concepto, 0, null, CodCuentaProveedor, Efectivo, Tranferencia, Electronico);
                    //grabo la orden
                    CodOrden = Orden.Insertar(con, Transaccion, dpFecha.Value, Efectivo, Tranferencia, Total, CodCuentaProveedor,TotalCheoque ,TotalChequePagar,Electronico, DescripcionConcepto);
                    //grabo el detalle 
                    for (int i = 0; i < Grilla.Rows.Count -1; i++)
                    {
                        CodDeuda = Convert.ToInt32(Grilla.Rows[i].Cells[0].Value);
                        Importe = fun.ToDouble(Grilla.Rows[i].Cells[3].Value.ToString());
                        Orden.InsertarDetalle(con, Transaccion, CodOrden, CodDeuda,Importe);
                        SaldoDeuda = fun.ToDouble(Grilla.Rows[i].Cells[4].Value.ToString());
                        if (TotalEntrega >= SaldoDeuda)
                        {
                            Deuda.ActualizarSaldo(con, Transaccion, CodDeuda, SaldoDeuda, CodPago);
                            TotalEntrega = TotalEntrega - SaldoDeuda;
                        }
                        else
                        {
                            Deuda.ActualizarSaldo(con, Transaccion, CodDeuda, TotalEntrega, CodPago);
                            TotalEntrega = 0;
                        }
                        
                    }

                    //grabo los cheques a cobrrar
                    if (tbChequeCobrar.Rows.Count >0)
                    {
                        if (tbChequeCobrar.Rows[0]["CodCheque"].ToString ()!="")
                        {
                            int CodChequeCobrar = 0;
                            cChequeCobrar cheque = new cChequeCobrar();
                            for (int i = 0; i < tbChequeCobrar.Rows.Count ; i++)
                            {
                                CodChequeCobrar = Convert.ToInt32(tbChequeCobrar.Rows[i]["CodCheque"].ToString());
                                Orden.InsertarOrdenChequeCobrar(con, Transaccion, CodOrden, CodChequeCobrar);
                                cheque.ActualizarFechaCobro(con, Transaccion, CodChequeCobrar, dpFecha.Value);
                            }
                        }
                    }
                     //crear la tabla para grabar los cheques a pagar
                    if (tbChequePagar.Rows.Count > 0)
                    {
                        if (tbChequePagar.Rows[0]["CodCheque"].ToString() != "")
                        {
                            int CodChequePagar = 0;
                            cChequesaPagar  cheque = new cChequesaPagar();
                            for (int i = 0; i < tbChequePagar.Rows.Count; i++)
                            {
                                CodChequePagar = Convert.ToInt32(tbChequePagar.Rows[i]["CodCheque"].ToString());
                                Orden.InsertarOrdenChequePagar(con, Transaccion, CodOrden, CodChequePagar);
                                cheque.ActualizarPagoTran(con, Transaccion, CodChequePagar, dpFecha.Value );
                            }
                        }
                    }

                    // crear la tabla para grabar el detalle de los cheques a cobrar
                    // en orden de pago
                    Transaccion.Commit();
                    con.Close();
                    MessageBox.Show("Datos grabados corectamente");
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hubo un error en el proceso de grabacion");
                    MessageBox.Show(ex.Message.ToString()); 
                    Transaccion.Rollback();
                    con.Close();                
                }
            }


        }

        private void txtEfectivo_Leave(object sender, EventArgs e)
        {
            cFunciones fun = new Clases.cFunciones();
            if (txtEfectivo.Text != "")
                txtEfectivo.Text = fun.SepararDecimales(txtEfectivo.Text);
            CalcualarTotalaPagar();

        }

        private void txtTranferencia_Leave(object sender, EventArgs e)
        {   
            cFunciones fun = new Clases.cFunciones();
            if (txtTranferencia.Text != "")
                txtTranferencia.Text = fun.SepararDecimales(txtTranferencia.Text);
            CalcualarTotalaPagar();
        }

        private Int32 GetCodCuentaProveedorxCodDeuda(Int32 CodDeuda)
        {
            Int32 CodCuentaProveedor = 0;
            cDeudaProveedor Deuda = new Clases.cDeudaProveedor();
            DataTable trdo = Deuda.GetDeudaxCodigo(CodDeuda);
            if (trdo.Rows.Count >0)
            {
                if (trdo.Rows[0]["CodCuentaProveedor"].ToString ()!="")
                {
                    CodCuentaProveedor = Convert.ToInt32(trdo.Rows[0]["CodCuentaProveedor"].ToString());
                }
            }
            return CodCuentaProveedor;

        }

        private void txtElectronico_Leave(object sender, EventArgs e)
        {   
            cFunciones fun = new Clases.cFunciones();
            if (txtElectronico.Text != "")
                txtElectronico.Text = fun.SepararDecimales(txtElectronico.Text);
            CalcualarTotalaPagar();
        }

        private void btnBuscarChequeCobrar_Click(object sender, EventArgs e)
        {
            Principal.CodCheque = null;
            FrmBuscarCheque frm = new FrmBuscarCheque();
            frm.FormClosing += new FormClosingEventHandler(form_FormClosing);
            frm.Show();
        }

        private void form_FormClosing(object sender, FormClosingEventArgs e)
        {
            cFunciones fun = new Clases.cFunciones();
            if (Principal.CodCheque != null)
            {
                Int32 CodCheque = Convert.ToInt32(Principal.CodCheque);
                cChequeCobrar cheque = new cChequeCobrar();
                DataTable trdo = cheque.GetChequexCodigo(CodCheque);
                if (trdo.Rows.Count > 0)
                {
                    txtCodChequeCobrar.Text = CodCheque.ToString();
                    Double Importe = Convert.ToDouble(trdo.Rows[0]["Importe"].ToString());
                    txtImporteCheque.Text = Importe.ToString();
                    txtImporteCheque.Text = fun.FormatoEnteroMiles(txtImporteCheque.Text);
                }
            }
        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            if (txtCodChequeCobrar.Text == "")
            {
                MessageBox.Show("Debe seleccionar un cheque ");
                return;
            }
            cFunciones fun = new cFunciones();
            Int32 CodCheque = Convert.ToInt32(txtCodChequeCobrar.Text);
            if (fun.Buscar (tbChequeCobrar ,"CodCheque", CodCheque.ToString ())==true)
            {
                MessageBox.Show("ya se ha ingresado el cheque ");
                return;
            }

            string Val = "";
           
            string NumeroCheque = "";
            Double Importe = 0;
            cChequeCobrar cheque = new cChequeCobrar();
            DataTable trdo = cheque.GetChequexCodigo(CodCheque);
            if (trdo.Rows.Count > 0)
            {
                NumeroCheque = trdo.Rows[0]["NumeroCheque"].ToString();
                if (trdo.Rows[0]["Importe"].ToString() != "")
                {
                    Importe = Convert.ToDouble(trdo.Rows[0]["Importe"].ToString());
                }

                Val = CodCheque.ToString() + ";" + NumeroCheque + ";" + fun.SepararDecimales (Importe.ToString());
                tbChequeCobrar = fun.AgregarFilas(tbChequeCobrar, Val);
                GrillaChequeCobrar.DataSource = tbChequeCobrar;
                txtCodChequeCobrar.Text = "";
                txtImporteCheque.Text = "";
                CalcularTotalCheque();
                fun.AnchoColumnas(GrillaChequeCobrar, "0;50;50");
            }
            CalcualarTotalaPagar();
        }

        private void btnQuitarChequeCobrar_Click(object sender, EventArgs e)
        {
            if (GrillaChequeCobrar.CurrentRow ==null  )
            {
                MessageBox.Show("Debe seleccionar un registro ");
                return; 
            }

            Int32 CodCheque = Convert.ToInt32(GrillaChequeCobrar.CurrentRow.Cells[0].Value);
            cFunciones fun = new cFunciones();
            tbChequeCobrar= fun.EliminarFila(tbChequeCobrar, "CodCheque", CodCheque.ToString());
            GrillaChequeCobrar.DataSource = tbChequeCobrar;
            CalcularTotalCheque();
            CalcualarTotalaPagar();
        }

        private void CalcularTotalCheque()
        {
            cFunciones fun = new Clases.cFunciones();
            Double Total = fun.TotalizarColumna(tbChequeCobrar, "Importe");
            txtTotalCheque.Text = fun.SepararDecimales (Total.ToString());
        }

        private void CalcularTotalChequeEmitido()
        {    
            cFunciones fun = new Clases.cFunciones();
            Double Total = fun.TotalizarColumna(tbChequePagar, "Importe");
            txtTotalChequeEmitido.Text = fun.SepararDecimales(Total.ToString());
        }

        private void btnBuscarChequeEmitido_Click(object sender, EventArgs e)
        {
            Principal.CodChequePagar = null;
            FrmBuscarChequeEmitido frm = new FrmBuscarChequeEmitido();
            frm.FormClosing += new FormClosingEventHandler(ContinuarChequeEmitido);
            frm.Show();
        }

        private void ContinuarChequeEmitido(object sender, FormClosingEventArgs e)
        {
            cFunciones fun = new cFunciones();
            if (Principal.CodChequePagar !=null )
            {
                Int32 CodCheque = Convert.ToInt32 (Principal.CodChequePagar);
                cChequesaPagar cheque = new cChequesaPagar();
                DataTable trdo = cheque.GetChequesPagarxCodigo(CodCheque);
                if (trdo.Rows.Count >0)
                {
                    Double Importe = Convert.ToDouble(trdo.Rows[0]["Importe"].ToString());
                    txtImporteChequeEmitido.Text = fun.SepararDecimales(Importe.ToString());
                    txtCodChequeEmitido.Text = Principal.CodChequePagar.ToString ();               
                }
            }
        }

        private void btnAgregarChequeEmitido_Click(object sender, EventArgs e)
        {   
            if (txtCodChequeEmitido.Text == "")
            {
                MessageBox.Show("Debe seleccionar un cheque ");
                return;
            }  
            cFunciones fun = new cFunciones();
            Int32 CodCheque = Convert.ToInt32(txtCodChequeEmitido.Text);
            if (fun.Buscar(tbChequePagar, "CodCheque", CodCheque.ToString()) == true)
            {
                MessageBox.Show("ya se ha ingresado el cheque ");
                return;
            }

            string Val = "";
             
            string NumeroCheque = "";
            Double Importe = 0;
            cChequesaPagar cheque = new cChequesaPagar();
            DataTable trdo = cheque.GetChequesPagarxCodigo(CodCheque);
            if (trdo.Rows.Count > 0)
            {
                NumeroCheque = trdo.Rows[0]["NroCheque"].ToString();
                if (trdo.Rows[0]["Importe"].ToString() != "")
                {
                    Importe = Convert.ToDouble(trdo.Rows[0]["Importe"].ToString());
                }
                 
                Val = CodCheque.ToString() + ";" + NumeroCheque + ";" + fun.SepararDecimales(Importe.ToString());
                tbChequePagar = fun.AgregarFilas(tbChequePagar, Val);
                GrillaChequePagar.DataSource = tbChequePagar;
                txtCodChequeEmitido.Text = "";
                txtImporteChequeEmitido.Text = "";
                CalcularTotalCheque();
                fun.AnchoColumnas(GrillaChequePagar, "0;50;50");
                CalcularTotalChequeEmitido();
                CalcualarTotalaPagar();
            }
        }

        private void btnQuitarChequeEmitido_Click(object sender, EventArgs e)
        {   
            if (GrillaChequePagar.CurrentRow  == null )
            {
                MessageBox.Show("Debe seleccionar un registro ");
                return;
            }
              
            Int32 CodCheque = Convert.ToInt32(GrillaChequePagar.CurrentRow.Cells[0].Value);
            cFunciones fun = new cFunciones();
            tbChequePagar = fun.EliminarFila(tbChequePagar, "CodCheque", CodCheque.ToString());
            GrillaChequePagar.DataSource = tbChequePagar;
            CalcularTotalChequeEmitido();
            CalcualarTotalaPagar();
        }

        private void CalcualarTotalaPagar()
        {
            Double Efectivo = 0, Tranferencia = 0;
            Double Total = 0, TotalEntrega = 0, Electronico = 0;
            Double TotalCheoque = 0;
            Double TotalChequePagar = 0;           
            cFunciones fun = new cFunciones();  cPagoProveedor pago = new Clases.cPagoProveedor();                       

            if (txtEfectivo.Text != "")
            {
                Efectivo = fun.ToDouble(txtEfectivo.Text);
            }

            if (txtTranferencia.Text != "")
            {
                Tranferencia = fun.ToDouble(txtTranferencia.Text);
            }

            if (txtElectronico.Text != "")
            {
                Electronico = fun.ToDouble(txtElectronico.Text);
            }

            if (txtTotal.Text != "")
            {
                Total = fun.ToDouble(txtTotal.Text);
            }

            if (txtTotalCheque.Text != "")
            {
                TotalCheoque = fun.ToDouble(txtTotalCheque.Text);
            }

            if (txtTotalChequeEmitido.Text != "")
            {
                TotalChequePagar = fun.ToDouble(txtTotalChequeEmitido.Text);
            }
      
            TotalEntrega = Efectivo + Tranferencia + Electronico + TotalCheoque + TotalChequePagar;
            txtTotalaPagar.Text = fun.SepararDecimales(TotalEntrega.ToString());
        }

        private void btnAgregarCheque_Click(object sender, EventArgs e)
        {
            //cero para saber que va a llegar desde
            //orden de pago
            Principal.CodChequePagar = 0;
           
            FrmRegistrarChequePagar frm = new FrmRegistrarChequePagar();
            frm.FormClosing += new FormClosingEventHandler(ContinuarChequeEmitido);
            frm.ShowDialog();

        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            cReporte reporte = new Clases.cReporte();
            cFunciones fun = new Clases.cFunciones();
            Double Efectivo = 0, Tranferencia = 0, Electronico = 0;
            Double TotalCheoque = 0;
            Double TotalChequeEmitido = 0;
            Int32 CodOrden = 0;

            if (txtEfectivo.Text != "")
                Efectivo = fun.ToDouble(txtEfectivo.Text);
            
            if (txtTranferencia.Text != "")            
                Tranferencia = fun.ToDouble(txtTranferencia.Text);
            
            if (txtElectronico.Text != "")            
                Electronico = fun.ToDouble(txtElectronico.Text);

            if (txtTotalCheque.Text != "")            
                TotalCheoque = fun.ToDouble(txtTotalCheque.Text);

            if (txtTotalChequeEmitido.Text != "")
                TotalChequeEmitido = fun.ToDouble(txtTotalChequeEmitido.Text);


            cOrdenPago Orden = new cOrdenPago();
            CodOrden = Orden.GetMaxOrden();
            //le sum o uno ya que es el proximo a ejecutar
            CodOrden = CodOrden + 1;

            reporte.Borrar();
            string Descripcion = "Orden de Pago Nro " + CodOrden.ToString () + " " + dpFecha.Value.ToShortDateString();
            string Proveedor ="Proveedor " + txtProveedor.Text;
            string DescripcionConcepto ="Concepto " + txtConcepto.Text;
            string Concepto = "";
            string Importe = "";
            string TextoEfectivo = "";
            string TextoTranferencia = "";
            string TextoElectronico = "";
            string TextoTotalCheque = "";
            String TextoChequeEmitido = "";
            
            if (Efectivo > 0)
                TextoEfectivo = txtEfectivo.Text + " Efectivo ";

            if (Tranferencia > 0)
                TextoTranferencia = txtTranferencia.Text +  " Transferencia ";

            if (Electronico > 0)
                TextoElectronico = txtElectronico.Text + " Electronico ";

            if (TotalCheoque > 0)
            {
                TextoTotalCheque = txtTotalCheque.Text + " Cheque Recibido " + " " + GetTextoCheque(1);
                //TextoChequeCobrar = txtTotalCheque.Text + " " + GetTextoCheque(1);
            }

            if (TotalChequeEmitido>0)
            {
                TextoChequeEmitido = txtTotalChequeEmitido.Text  + " Cheque Emitido " + GetTextoCheque(2);
            }

            for (int i = 0; i < Grilla.Rows.Count -1 ; i++)
            {
                Concepto = Grilla.Rows[i].Cells[2].Value.ToString();   
                Importe = Grilla.Rows[i].Cells[3].Value.ToString();
                reporte.Insertar(i, Descripcion, Proveedor, DescripcionConcepto, Concepto, Importe, TextoEfectivo, TextoTranferencia , TextoElectronico , TextoTotalCheque, TextoChequeEmitido, "", "", "", "");
            }

            FrmReporteOrdenPago frm = new FrmReporteOrdenPago();
            frm.Show();

        }

        public string  GetTextoCheque (int NumeroGrilla)
        {
            string Texto = "";
            string Numero = "";
            if (NumeroGrilla ==1)
            {
                for (int i = 0; i < GrillaChequeCobrar.Rows.Count -1 ; i++)
                {
                    Numero = GrillaChequeCobrar.Rows[i].Cells[1].Value.ToString();
                    if (i == 0)
                        Texto = Numero;
                    else
                        Texto = Texto + " " + Numero;
                }
            }

            if (NumeroGrilla == 2)
            {  
                for (int i = 0; i < GrillaChequePagar.Rows.Count - 1; i++)
                {
                    Numero = GrillaChequePagar.Rows[i].Cells[1].Value.ToString();
                    if (i == 0)
                        Texto = Numero;
                    else
                        Texto = Texto + " " + Numero;
                }
            }

            return Texto;
        }
    }
}
