using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace Concesionaria.Clases
{
    public class cDeudaProveedor
    {
        public Int32 Insertar(Int32 CodCuentaProveedor, string COncepto,
            DateTime Fecha, DateTime FechaVto, Double Importe, string Observacion, Int32? CodStock, Int32? CodTipoDeuda, Int32? CodTipoPersonal, int CodEmpleado, int Obligatorio)
        {
            string sql = "Insert into DeudaProveedor(";
            sql = sql + "CodCuentaProveedor,COncepto,Fecha,FechaVto,Importe,Observacion,Saldo,CodStock,CodTipoDeuda,CodTipoPersonal,CodEmpleado,Obligatorio)";
            sql = sql + " values(" + CodCuentaProveedor.ToString();
            sql = sql + "," + "'" + COncepto + "'";
            sql = sql + "," + "'" + Fecha.ToShortDateString() + "'";
            sql = sql + "," + "'" + FechaVto.ToShortDateString() + "'";
            sql = sql + "," + Importe.ToString().Replace(",", ".");
            sql = sql + "," + "'" + Observacion + "'";
            sql = sql + "," + Importe.ToString().Replace(",", ".");
            if (CodStock != null)
                sql = sql + "," + CodStock.ToString();
            else
                sql = sql + ",null";
            if (CodTipoDeuda != null)
                sql = sql + "," + CodTipoDeuda.ToString();
            else
                sql = sql + ",null";
            if (CodTipoPersonal != null)
                sql = sql + "," + CodTipoPersonal.ToString();
            else
                sql = sql + ",null";
            sql = sql + "," + CodEmpleado.ToString();
            sql = sql + "," + Obligatorio.ToString();
            sql = sql + ")";
            return cDb.EjecutarEscalar(sql);
        }

        public DataTable GetDeuda(DateTime FechaDesde, DateTime FechaHasta, string Proveedor, string Concepto)
        {
            string sql = "select d.CodDeuda,p.Nombre as Proveedor,c.Nombre as Cuenta,d.Concepto,d.Importe,d.Saldo,d.CodPago,d.CodCuentaProveedor ";
            sql = sql + " from CuentaProveedor c,Proveedor p,DeudaProveedor d";
            sql = sql + " where c.CodProveedor=p.CodProveedor";
            sql = sql + " and d.CodCuentaProveedor=c.CodCuenta ";
            sql = sql + " and d.Fecha>=" + "'" + FechaDesde.ToShortDateString() + "'";
            sql = sql + " and d.Fecha<=" + "'" + FechaHasta.ToShortDateString() + "'";
            if (Proveedor != "")
                sql = sql + " and p.Nombre like " + "'%" + Proveedor + "%'";
            if (Concepto != "")
                sql = sql + " and d.Concepto like " + "'%" + Concepto + "%'";
            sql = sql + " order by CodDeuda Desc ";
            return cDb.ExecuteDataTable(sql);
        }

        public void ActualizarSaldo(SqlConnection con, SqlTransaction Transaccion, Int32 CodDeuda, Double Importe, Int32 CodPago)
        {
            string sql = "update DeudaProveedor ";
            sql = sql + " set Saldo = Saldo -" + Importe.ToString().Replace(",", ".");
            sql = sql + ", CodPago =" + CodPago.ToString();
            sql = sql + " where CodDeuda =" + CodDeuda.ToString();
            cDb.EjecutarNonQueryTransaccion(con, Transaccion, sql);

        }

        public void Anular(SqlConnection con, SqlTransaction Transaccion, Int32 CodPago)
        {
            string sql = " update DeudaProveedor ";
            sql = sql + " set Saldo = Importe ";
            sql = sql + " , CodPago = null ";
            sql = sql + " where CodPago=" + CodPago.ToString();
            cDb.EjecutarNonQueryTransaccion(con, Transaccion, sql);
        }

        public void Borrrar(Int32 CodDeuda)
        {
            string sql = "delete from DeudaProveedor ";
            sql = sql + " where CodDeuda=" + CodDeuda.ToString();
            cDb.ExecutarNonQuery(sql);

        }

        public DataTable GetDeudaxCodigo(Int32 CodDeuda)
        {
            string sql = "select d.*,c.Nombre as Cuenta ,p.Nombre as Proveedor   ";
            sql = sql + " from DeudaProveedor d, CuentaProveedor c , Proveedor p";
            sql = sql + " where d.CodCuentaProveedor=c.CodCuenta";
            sql = sql + " and c.CodProveedor=p.CodProveedor ";
            sql = sql + " and CodDeuda=" + CodDeuda.ToString();
            DataTable trdo = cDb.ExecuteDataTable(sql);
            return trdo;
        }

        public DataTable GetDeudaxCodPago(Int32 CodPago)
        {
            string sql = "select Concepto,Importe,Saldo ";
            sql = sql + " from DeudaProveedor ";
            sql = sql + " where CodPago=" + CodPago.ToString();
            return cDb.ExecuteDataTable(sql);
        }

        public DataTable GetDeudaxCodStock(Int32 CodStock)
        {
            string sql = "select p.Nombre as Proveedor,c.Nombre as Cuenta, ";
            sql = sql + " d.Concepto,d.Importe";
            sql = sql + " from DeudaProveedor d,CuentaProveedor c, Proveedor p";
            sql = sql + " where d.CodCuentaProveedor=c.CodCuenta ";
            sql = sql + " and p.CodProveedor = c.CodProveedor ";
            sql = sql + " and d.CodStock=" + CodStock.ToString();
            return cDb.ExecuteDataTable(sql);
        }

        public DataTable GetVencimientos(DateTime FechaVto)
        {
            string sql = "";
            sql = "select d.CodDeuda ,c.Nombre ,";
            sql = sql + " (select p.Nombre from Proveedor p where p.CodProveedor=c.CodProveedor) as Proveedor ";
            sql = sql + " ,(select td.Nombre from TipoDeuda td where td.CodTipoDeuda=d.CodTipoDeuda) as tipo ";
            sql = sql + " ,(select tp.Nombre from TipoPersonal tp where tp.CodTipoPersonal=d.CodTipoPersonal) as Caract ";
            sql = sql + ",d.Fecha,d.FechaVto,d.Importe ,d.Saldo , d.Obligatorio ";
            sql = sql + " from DeudaProveedor d,CuentaProveedor c ";
            sql = sql + " where c.CodCuenta= d.CodCuentaProveedor ";
            sql = sql + " and FechaVto<=" + "'" + FechaVto + "'";
            sql = sql + " and d.Saldo >0 ";
            sql = sql + " order by d.CodDeuda desc ";
            return cDb.ExecuteDataTable(sql);
        }
        public DataTable GetDeudaResumida(DateTime FechaDesde, DateTime FechaHasta)
        {
            string sql = "select d.CodCuentaProveedor, p.Nombre as Proveedor,";
            sql = sql + " c.Nombre as Cuenta ,";
            sql = sql + " sum(d.Importe),sum(d.Saldo)  ";
            sql = sql + " from CuentaProveedor c,Proveedor p,DeudaProveedor d ";
            sql = sql + " where c.CodProveedor=p.CodProveedor ";
            sql = sql + " and d.CodCuentaProveedor=c.CodCuenta  ";
            sql = sql + " and d.Fecha>=" + "'" + FechaDesde.ToShortDateString() + "'";
            sql = sql + " and d.Fecha<=" + "'" + FechaHasta.ToShortDateString() + "'";
            sql = sql + " group by d.CodCuentaProveedor,p.Nombre,c.Nombre";
            return cDb.ExecuteDataTable(sql);
        }

        public DataTable GetDeudaDiarias(DateTime FechaDesde, DateTime FechaHasta, string Proveedor, string Concepto, int Obligatorio, string Cuenta)
        {
            string sql = "select distinct d.CodDeuda,d.FechaVto, p.Nombre as Proveedor,c.Nombre as Cuenta,d.Concepto,d.Importe,d.Saldo,d.CodPago,d.CodCuentaProveedor ";
            sql = sql + " from CuentaProveedor c,Proveedor p,DeudaProveedor d";
            sql = sql + " where c.CodProveedor=p.CodProveedor";
            sql = sql + " and d.CodCuentaProveedor=c.CodCuenta ";
            sql = sql + " and d.Fecha>=" + "'" + FechaDesde.ToShortDateString() + "'";
            sql = sql + " and d.Fecha<=" + "'" + FechaHasta.ToShortDateString() + "'";
            sql = sql + " and d.Saldo >0 ";
            if (Obligatorio == 1)
            {
                sql = sql + " and d.Obligatorio =1 ";
            }
            if (Proveedor != "")
                sql = sql + " and p.Nombre like " + "'%" + Proveedor + "%'";
            if (Concepto != "")
                sql = sql + " and d.Concepto like " + "'%" + Concepto + "%'";

            if (Cuenta != "")
                sql = sql + " and c.Nombre like " + "'%" + Cuenta + "%'";

            sql = sql + " union ";
            sql = sql + "select distinct d.CodDeuda,d.FechaVto, p.Nombre as Proveedor,c.Nombre as Cuenta,d.Concepto,d.Importe,d.Saldo,d.CodPago,d.CodCuentaProveedor ";
            sql = sql + " from CuentaProveedor c,Proveedor p,DeudaProveedor d";
            sql = sql + " where c.CodProveedor=p.CodProveedor";
            sql = sql + " and d.CodCuentaProveedor=c.CodCuenta ";
            sql = sql + " and d.Saldo >0 ";
            if (Proveedor != "")
                sql = sql + " and p.Nombre like " + "'%" + Proveedor + "%'";
            if (Concepto != "")
                sql = sql + " and d.Concepto like " + "'%" + Concepto + "%'";
            if (Obligatorio == 1)
            {
                sql = sql + " and d.Obligatorio =1 ";
            }

            if (Cuenta != "")
                sql = sql + " and c.Nombre like " + "'%" + Cuenta + "%'";

            sql = sql + " order by d.FechaVto  ";
            return cDb.ExecuteDataTable(sql);
        }

        public DataTable GetResumenDeudaProveedor(DateTime Fecha, string Proveedor, int Obligatorio)
        {
            string sql = "";
            sql = "select p.CodProveedor , ";
            sql = sql + " (select min(dd.FechaVto) from DeudaProveedor dd , CuentaProveedor  cc ";
            sql = sql + " where dd.CodCuentaProveedor = cc.CodCuenta and cc.CodProveedor =p.CodProveedor  ";
            sql = sql + " and dd.Saldo >0) as Vto ";
            sql = sql + " ,p.Nombre, sum (d.saldo) as Saldo ";
            sql = sql + " from DeudaProveedor d, CuentaProveedor c , proveedor p ";
            sql = sql + " where d.CodCuentaProveedor = c.CodCuenta ";
            sql = sql + " and c.CodProveedor = p.CodProveedor ";
            sql = sql + " and d.FechaVto <=" + "'" + Fecha.ToShortDateString() + "'";
            if (Proveedor !="")
            {
                sql = sql + " and p.Nombre like " + "'%" + Proveedor + "%'";
            }

            if (Obligatorio ==1)
            {
                sql = sql + " and d.Obligatorio=1 ";
            }
            sql = sql + " group by p.CodProveedor ,p.Nombre ";
            sql = sql + " having sum (d.saldo)  >0 ";
            sql = sql + " order by vto ";
           // sql = sql + " order by p.Nombre ";
           return cDb.ExecuteDataTable(sql);
        }

        public DataTable GetDeudaxCodProveedor(Int32 CodProveedor, Int32? CodCuenta)
        {
            string sql = "select d.CodDeuda,c.Nombre as Cuenta,d.Concepto,d.Importe,d.Saldo ";
            sql = sql + " from CuentaProveedor c,Proveedor p,DeudaProveedor d";
            sql = sql + " where c.CodProveedor=p.CodProveedor";
            sql = sql + " and d.CodCuentaProveedor=c.CodCuenta ";
            sql = sql + " and c.CodProveedor =" + CodProveedor.ToString();
            sql = sql + " and d.Saldo >0" ;
            if (CodCuenta !=null)
            {
                sql = sql + " and c.CodCuenta = " + CodCuenta.ToString();
            }
            sql = sql + " order by CodDeuda Desc ";
            return cDb.ExecuteDataTable(sql);
        }

        public DataTable GetDeudasVarias(string Listado)
        {
            string sql = "select d.CodDeuda,c.Nombre as Cuenta,d.Concepto,d.Importe,d.Saldo ";
            sql = sql + " from CuentaProveedor c,Proveedor p,DeudaProveedor d";
            sql = sql + " where c.CodProveedor=p.CodProveedor";
            sql = sql + " and d.CodCuentaProveedor=c.CodCuenta ";
            sql = sql + " and d.CodDeuda in " + Listado;
          
            sql = sql + " order by CodDeuda Desc ";
            return cDb.ExecuteDataTable(sql);
        }
    }
}
