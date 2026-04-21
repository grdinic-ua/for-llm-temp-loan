using System;
using TempLoad.Classes;

namespace TempLoad
{
    public partial class Terms : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Security();
            if (!Page.IsPostBack)
            {
                Master.MainMenu.Tabs[4].Selected = true;
            }
        }
        private void Security()
        {
            if (CommonFunctions.GetTempLoanUser().UserRole != 0)
            {
                Response.Redirect("Reports.aspx");
            }
        }
    }
}