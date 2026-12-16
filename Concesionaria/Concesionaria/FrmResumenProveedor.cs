using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Concesionaria.Clases;

namespace Concesionaria
{
    public partial class FrmResumenProveedor : FrmBase 
    {
        public FrmResumenProveedor()
        {
            InitializeComponent();
        }

        private void FrmResumenProveedor_Load(object sender, EventArgs e)
        {
            DateTime Hoy = DateTime.Now;
            dpFecha.Value = Hoy.AddDays(7);
            Buscar();
        }

        private void Buscar ()
        {
            cFunciones fun = new cFunciones();
            Double Total = 0;
            string Proveedor = "";
            int Obligatorio = 0;
            if (chkObligatorio.Checked == true)
                Obligatorio = 1;
            if (txtProveedor.Text != "")
                Proveedor = txtProveedor.Text;
            cDeudaProveedor Deuda = new Clases.cDeudaProveedor();
            DataTable trdo = Deuda.GetResumenDeudaProveedor(dpFecha.Value, Proveedor,Obligatorio);
            Total = fun.TotalizarColumna(trdo, "Saldo");
            trdo = fun.TablaaMiles(trdo, "Saldo");
            trdo = fun.TablaaFechas(trdo, "Vto");
            Grilla.DataSource = trdo;
            fun.AnchoColumnas(Grilla, "0;25;50;25");
           // Grilla.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            Grilla.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            txtTotal.Text = fun.SepararDecimales(Total.ToString());
        }

        private void btnBuscarCompra_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void btnAbrirCompra_Click(object sender, EventArgs e)
        {
            if (Grilla.CurrentRow ==null)
            {
                MessageBox.Show("Debe seleccionar un elemento para continuar ");
                return;
            }

            Int32 CodProveedor = Convert.ToInt32(Grilla.CurrentRow.Cells[0].Value);
            Principal.CodProveedor = CodProveedor;
            FrmDetalleDeudaProveedor frm = new FrmDetalleDeudaProveedor();
            frm.Show();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            string Vencimiento = "";
            string Nombre = "";
            string Saldo = "";
            string FechaReporte = "Fecha " + DateTime.Now.ToShortDateString();
            cReporte reporte = new Clases.cReporte();
            reporte.Borrar();
            for (int i = 0; i  < Grilla.Rows.Count -1 ; i ++)
            {
                Vencimiento = Grilla.Rows[i].Cells[1].Value.ToString();
                Nombre = Grilla.Rows[i].Cells[2].Value.ToString();
                Saldo = Grilla.Rows[i].Cells[3].Value.ToString();
                reporte.Insertar(i + 1, Vencimiento, Nombre, Saldo, FechaReporte, "", "", "", "", "", "", "", "", "", "");
            }
            FrmReporteResumen frm = new FrmReporteResumen();
            frm.Show();
        }
    }
}
