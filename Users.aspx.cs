using System;
using TempLoad.Classes;

namespace TempLoad
{
    public partial class Users1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Security();
                Master.MainMenu.Tabs[2].Selected = true;
                Master.TitleOfPage.Text = "Users";
            }
        }
        private void Security()
        {
            if (CommonFunctions.GetTempLoanUser().UserRole != 0 && CommonFunctions.GetTempLoanUser().UserRole != 2)
            {
                Response.Redirect("Reports.aspx");
            }
        }
    }
}