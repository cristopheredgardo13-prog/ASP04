using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP_4_20253446
{
    public partial class CategoryUseArraySessionVariables : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnLookup_Click(object sender, EventArgs e)
        {
            // Recuperar el array de la session variable
            String[] strCategoryArray = Session["strCategoryArray"] as String[];

            if (strCategoryArray == null)
            {
                lblCategory.Text = "Error: Array not found in session.";
                return;
            }

            int i32Index;
            if (int.TryParse(txtIndex.Text, out i32Index)
                && i32Index >= 0
                && i32Index < strCategoryArray.Length)
            {
                lblCategory.Text = strCategoryArray[i32Index];
            }
            else
            {
                lblCategory.Text = "Invalid index. Enter a number between 0 and 4.";
            }
        }
    }
}