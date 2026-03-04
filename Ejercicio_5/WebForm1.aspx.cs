using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ejercicio_5
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cuvCategory_ServerValidate(object source, ServerValidateEventArgs args)
        {

            if (args.Value == "Clothing" | args.Value == "Footwear" |
                args.Value == "Accessories")
            {
                args.IsValid = true;
            }
            else
            {
                args.IsValid = false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string nose = txtCategory.Text;
        }
    }
}