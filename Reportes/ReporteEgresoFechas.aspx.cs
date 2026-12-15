using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
using Microsoft.Reporting.WebForms;

namespace RFinancieros_Facturas.Reportes
{
    public partial class ReporteEgresoFechas : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                //ProbarConexion();
            }

        }



        protected void btnVerReporte_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            try
            {
                string rfc = txtRfc.Text.Trim();
                string estatus = ddlEstatus.SelectedItem?.Text?.Trim();

                DateTime fechai = DateTime.Parse(txtFechaInicio.Text);
                DateTime fechaf = DateTime.Parse(txtFechaFin.Text);

                // PRUEBA TEMPORAL
                //ProbarProcedimiento(rfc, estatus, fechai, fechaf);
                GenerarExcelEgresos(rfc, estatus, fechai, fechaf);

                lblError.Text = "Reporte generado exitosamente";
                lblError.ForeColor = System.Drawing.Color.Green;

            }

            catch (System.Threading.ThreadAbortException)
            {

            }
            catch (Exception ex)
            {
                lblError.Text = "Error al generar Excel: " + ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }



        }


        private void GenerarExcelEgresos(string rfc, string estatus, DateTime fechai, DateTime fechaf)
        {

            DataTable dt = ObtenerEgresos(rfc, estatus, fechai, fechaf);

            if (dt.Rows.Count == 0)
            {
                lblError.Text = "No se encontraron registros.";
                lblError.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Listado de Egresos");

                // Encabezado
                ws.Cell(1, 1).Value = "LISTADO DE EGRESOS";
                ws.Range(1, 1, 1, dt.Columns.Count).Merge();

                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(1, 1).Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                // Información del reporte
                ws.Cell(2, 1).Value = "RFC:";
                ws.Cell(2, 2).Value = rfc;

                ws.Cell(3, 1).Value = "Estatus:";
                ws.Cell(3, 2).Value = estatus;

                ws.Cell(4, 1).Value = "Periodo:";
                ws.Cell(4, 2).Value = fechai.ToString("dd/MM/yyyy")
                                    + " al "
                                    + fechaf.ToString("dd/MM/yyyy");

                // Insertar datos
                int filaEncabezado = 6;

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    ws.Cell(filaEncabezado, i + 1).Value = dt.Columns[i].ColumnName;
                }

                var encabezados = ws.Range(
                    filaEncabezado, 1,
                    filaEncabezado, dt.Columns.Count);

                encabezados.Style.Font.Bold = true;
                encabezados.Style.Fill.BackgroundColor = XLColor.LightBlue;
                encabezados.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                // Datos
                ws.Cell(filaEncabezado + 1, 1).InsertData(dt);

                // Ajustar columnas
                ws.Columns().AdjustToContents();

                
                // Descargar Excel
                using (var ms = new MemoryStream())
                {
                    workbook.SaveAs(ms);

                    byte[] archivo = ms.ToArray();

                    Response.Clear();
                    Response.ClearContent();
                    Response.ClearHeaders();

                    Response.Buffer = true;
                    Response.Charset = "";

                    Response.ContentType =
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    Response.AddHeader(
                        "Content-Disposition",
                        "attachment; filename=ListadoEgresos.xlsx");

                    Response.AddHeader(
                        "Content-Length",
                        archivo.Length.ToString());

                    Response.BinaryWrite(archivo);
                    Response.Flush();

                    Response.End();
                }
            }
        }



        private DataTable ObtenerEgresos(string rfc, string estatus, DateTime fechai, DateTime fechaf)
        {
            DataTable dt = new DataTable();

            string connectionString =
                ConfigurationManager.ConnectionStrings["dbFacturasFinancieros"].ConnectionString;

            Stopwatch sw = Stopwatch.StartNew();

            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sel_egreso_fechas", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;

                cmd.Parameters.Add("@fechai", SqlDbType.Date).Value = fechai;
                cmd.Parameters.Add("@fechaf", SqlDbType.Date).Value = fechaf;
                cmd.Parameters.Add("@rfce", SqlDbType.VarChar, 13).Value = rfc;
                cmd.Parameters.Add("@estatus", SqlDbType.VarChar, 20).Value = estatus;

                cn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Debug.WriteLine("ExecuteReader: " + sw.ElapsedMilliseconds + " ms");

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
                    }

                    int contador = 0;

                    long tiempoLectura = 0;
                    long tiempoInsercion = 0;

                    dt.BeginLoadData();

                    while (true)
                    {
                        Stopwatch reloj = Stopwatch.StartNew();

                        bool hayRegistro = reader.Read();

                        tiempoLectura += reloj.ElapsedMilliseconds;

                        if (!hayRegistro)
                            break;

                        reloj.Restart();

                        object[] valores = new object[reader.FieldCount];

                        reader.GetValues(valores);
                        dt.Rows.Add(valores);

                        tiempoInsercion += reloj.ElapsedMilliseconds;

                        contador++;

                        if (contador % 1000 == 0)
                        {
                            Debug.WriteLine(
                                $"Registros: {contador} | " +
                                $"Lectura: {tiempoLectura} ms | " +
                                $"Inserción: {tiempoInsercion} ms | " +
                                $"Total: {sw.ElapsedMilliseconds} ms");
                        }
                    }

                    dt.EndLoadData();

                    Debug.WriteLine("Total registros: " + contador);
                    Debug.WriteLine("Tiempo total: " + sw.ElapsedMilliseconds + " ms");
                }
            }

            return dt;
        }

        private void ProbarConexion()
        {
            string cs = ConfigurationManager
                .ConnectionStrings["connectionStore"]
                .ConnectionString;

            Stopwatch sw = Stopwatch.StartNew();

            using (SqlConnection cn = new SqlConnection(cs))
            {
                cn.Open();

                Debug.WriteLine(
                    "1. Apertura conexión: " +
                    sw.ElapsedMilliseconds + " ms");

                Stopwatch consulta = Stopwatch.StartNew();

                string sql = @"
            SELECT
                @@SERVERNAME AS Servidor,
                DB_NAME() AS BaseDatos,
                SUSER_SNAME() AS Usuario,
                @@SPID AS SPID;
        ";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.CommandTimeout = 30;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        Debug.WriteLine(
                            "2. ExecuteReader: " +
                            consulta.ElapsedMilliseconds + " ms");

                        if (reader.Read())
                        {
                            Debug.WriteLine("Servidor: " + reader["Servidor"]);
                            Debug.WriteLine("Base de datos: " + reader["BaseDatos"]);
                            Debug.WriteLine("Usuario: " + reader["Usuario"]);
                            Debug.WriteLine("SPID: " + reader["SPID"]);
                        }

                        Debug.WriteLine(
                            "3. Lectura resultado: " +
                            consulta.ElapsedMilliseconds + " ms");
                    }
                }

                Debug.WriteLine(
                    "4. Tiempo total: " +
                    sw.ElapsedMilliseconds + " ms");
            }
        }

        private void ProbarProcedimiento(string rfc, string estatus, DateTime fechai, DateTime fechaf)
        {
            string cs = ConfigurationManager
                .ConnectionStrings["connectionStore"].ConnectionString;

            Stopwatch sw = Stopwatch.StartNew();

            using (SqlConnection cn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sel_egreso_fechas", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;

                cmd.Parameters.Add("@fechai", SqlDbType.Date).Value = fechai;
                cmd.Parameters.Add("@fechaf", SqlDbType.Date).Value = fechaf;
                cmd.Parameters.Add("@rfce", SqlDbType.VarChar, 13).Value = rfc;
                cmd.Parameters.Add("@estatus", SqlDbType.VarChar, 20).Value = estatus;

                cn.Open();

                Debug.WriteLine("Conexión: " + sw.ElapsedMilliseconds + " ms");

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Debug.WriteLine("ExecuteReader: " + sw.ElapsedMilliseconds + " ms");

                    int registros = 0;

                    while (reader.Read())
                    {
                        registros++;

                        if (registros == 1 || registros % 1000 == 0)
                        {
                            Debug.WriteLine(
                                "Registros: " + registros +
                                " | Tiempo: " + sw.ElapsedMilliseconds + " ms");
                        }
                    }

                    Debug.WriteLine("Total registros: " + registros);
                    Debug.WriteLine("Tiempo final: " + sw.ElapsedMilliseconds + " ms");
                }
            }
        }




    }
}