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
    public partial class FrmBuscarChequeEmitido : FrmBase 
    {
        public FrmBuscarChequeEmitido()
        {
            InitializeComponent();
        }

        private void FrmBuscarChequeEmitido_Load(object sender, EventArgs e)
        {
            Buscar();
        }

        private void Buscar ()
        {
            cFunciones fun = new cFunciones();
            cChequesaPagar cheque = new cChequesaPagar();
            DataTable trdo = cheque.GetCheques();
            trdo = fun.TablaaMiles(trdo, "Importe");
            Grilla.DataSource = trdo;
            fun.AnchoColumnas(Grilla, "0;40;30;30");
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (Grilla.CurrentRow ==null)
            {
                MessageBox.Show("Debe seleccionar un registro ");
                return; 
            }
            Int32 CodCheque = Convert.ToInt32(Grilla.CurrentRow.Cells[0].Value);
            Principal.CodChequePagar = CodCheque;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Principal.CodChequePagar = null;
            this.Close();
        }
    }
}
