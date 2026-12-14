using ClosedXML.Excel;
using OfficeOpenXml;
using RFinancieros_Facturas.Datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WebGrease.Activities;

namespace RFinancieros_Facturas
{
    public partial class ExportarDatos : System.Web.UI.Page
    {
        dbFacturasFinancierosEntities ctx = new dbFacturasFinancierosEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.IsInRole("Administrador"))
            {
                FormsAuthentication.SignOut();
                Session.Abandon();
                Response.Redirect(Request.RawUrl, false);
                Response.Redirect("~Inicio/Login.aspx");
            }
            if (!IsPostBack)
            {
                DateTime dt = DateTime.Now;
                tbfechaini.Text = String.Format("{0:yyyy-MM-dd}", dt);
                tbfechafin.Text = String.Format("{0:yyyy-MM-dd}", dt);
            }
        }          


        protected void BtnExportar_Click(object sender, EventArgs e)
        {
            Server.ScriptTimeout = 300;

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Facturas");

                    var informe = ctx.sel_facturas_fecha(
                        Convert.ToDateTime(tbfechaini.Text),
                        Convert.ToDateTime(tbfechafin.Text)
                    ).ToList();

                    if (!informe.Any())
                    {
                        
                        worksheet.Cell(1, 1).Value = "Sin datos disponibles";
                    }
                    else
                    {
                        var properties = informe.First().GetType().GetProperties();

                        // Encabezados
                        for (int i = 0; i < properties.Length; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = properties[i].Name;
                        }

                        int row = 2;
                        foreach (var item in informe)
                        {
                            for (int col = 0; col < properties.Length; col++)
                            {
                                try
                                {
                                    var value = properties[col].GetValue(item);
                                    if (value == null)
                                    {
                                        worksheet.Cell(row, col + 1).Value = "";
                                    }
                                    else if (value is DateTime dt)
                                    {
                                        worksheet.Cell(row, col + 1).Value = dt.ToString("yyyy-MM-dd");
                                    }
                                    else if (value is IConvertible)
                                    {
                                        string str = value.ToString();
                                        // Limpia caracteres inválidos
                                        str = new string(str.Where(c => !char.IsControl(c) || c == '\n' || c == '\r').ToArray());
                                        worksheet.Cell(row, col + 1).Value = str;
                                    }
                                    else
                                    {
                                        worksheet.Cell(row, col + 1).Value = "[Objeto no serializable]";
                                    }
                                }
                                catch
                                {
                                    worksheet.Cell(row, col + 1).Value = "Error";
                                }
                            }
                            row++;
                        }

                        worksheet.Columns().AdjustToContents();
                    }

                    using (var memoryStream = new MemoryStream())
                    {
                        workbook.SaveAs(memoryStream);
                        memoryStream.Position = 0;

                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment;filename=Facturas.xlsx");
                        Response.BinaryWrite(memoryStream.ToArray());
                        Response.Flush();
                        Response.End(); 
                    }
                }
            }
            catch (ThreadAbortException)
            {
                
            }
            catch (Exception ex)
            {
                
                // lblError.Text = "Error al exportar: " + ex.Message;
            }


        }

    }


}