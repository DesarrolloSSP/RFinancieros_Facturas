using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RFinancieros_Facturas
{
    public partial class _Default : Page
    {
        static bool _isSqlTypesLoaded = false;

        protected void Page_Load(object sender, EventArgs e)
        {


            if (!Page.IsPostBack)
            {
                redireccionarLogin();
            }

        }


        public void redireccionarLogin()
        {
            HttpContext.Current.Response.Redirect("~/Inicio/Login.aspx");
        }




    }
}