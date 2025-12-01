using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GradeSystem
{
    public partial class GradeSystem : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int mark=Convert.ToInt32(TextBox1.Text);
            if(mark>=90 && mark<=100)
            {
                TextBox2.Text = "A";
            }
            else if(mark>=80 && mark<=89)
            {
                TextBox2.Text = "b";
            }
            else if(mark>=70 && mark<=79)
            { TextBox2.Text = "c";
            }
            else if(mark<69 && mark>=0)
            { TextBox2.Text = "fail";
            }
            else
            {
                TextBox2.Text = "invalid";
            }

        }
    }
}