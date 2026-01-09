using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HyperLinkExposicion.Text = "Navegar a 'About' - Generado a las " + DateTime.Now.ToShortTimeString();

                HyperLinkExposicion.NavigateUrl = "~/About.aspx?origen=home";

                HyperLinkExposicion.Target = "_blank";
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Contact.aspx");
        }
    }
}