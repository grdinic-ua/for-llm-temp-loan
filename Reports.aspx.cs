using System;
using System.Web;
using TempLoad.Classes;

namespace TempLoad
{
    public partial class Reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (CommonFunctions.GetTempLoanUser().UserRole == 3)
            {
                if (CommonFunctions.GetSession("RedirectAccordingToRole") == "True")
                {
                    CommonFunctions.SetSession("RedirectAccordingToRole", "False");
                    Response.Redirect("Default.aspx");
                }
            }
            if (!Page.IsPostBack)
            {
                SetUserPermissions();
                lblUserName.Text = CommonFunctions.GetTempLoanUser().WebAuthId;
            }
        }
        private void SetUserPermissions()
        {
            if (CommonFunctions.GetTempLoanUser() != null)
            {
                if (CommonFunctions.GetTempLoanUser().UserRole == 0)
                {
                    //Can see all
                }
                else if (CommonFunctions.GetTempLoanUser().UserRole == 1)
                {
                    MainMenu.Tabs[1].Enabled = false;
                    MainMenu.Tabs[2].Enabled = false;
                    MainMenu.Tabs[4].Enabled = false;
                }
                else if (CommonFunctions.GetTempLoanUser().UserRole == 2)
                {
                    MainMenu.Tabs[0].Enabled = false;
                    MainMenu.Tabs[2].Enabled = false;
                    MainMenu.Tabs[1].Enabled = false;
                    MainMenu.Tabs[4].Enabled = false;
                    rts.Tabs[1].Selected = true;
                    ShowAll.Selected = true;
                }
                else if (CommonFunctions.GetTempLoanUser().UserRole == 3)
                {
                    MainMenu.Tabs[1].Enabled = false;
                    MainMenu.Tabs[2].Enabled = false;
                    MainMenu.Tabs[4].Enabled = false;
                }
                else
                {
                    MainMenu.Tabs[0].Enabled = false;
                    MainMenu.Tabs[1].Enabled = false;
                    MainMenu.Tabs[2].Enabled = false;
                    MainMenu.Tabs[3].Enabled = false;
                    MainMenu.Tabs[4].Enabled = false;
                }
            }
            else
            {
                Response.Write("You are not authorized to user this application. Your current netid is " +
                               HttpContext.Current.User.Identity.Name + " and you are authenticated " +
                               HttpContext.Current.User.Identity.IsAuthenticated.ToString());
                Response.End();
            }
        }
    }
}