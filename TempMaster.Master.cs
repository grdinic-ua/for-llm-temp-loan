using System;
using System.Web;
using System.Web.UI.WebControls;
using TempLoad.Classes;
using TempLoan.Data;

namespace TempLoad
{
    public partial class TempMaster : System.Web.UI.MasterPage
    {
        public Literal TitleOfPage
        {
            get { return pageTitle; }
        }
        public Telerik.Web.UI.RadTabStrip MainMenu
        {
            get { return TabStripMenu; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SetUserPermissions();
                GetUserName();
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
                    MainMenu.Tabs[1].Enabled = false;
                    MainMenu.Tabs[2].Enabled = false;
                    MainMenu.Tabs[4].Enabled = false;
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
        private void GetUserName()
        {
            TempLoanUser user = CommonFunctions.GetTempLoanUser();
            lblUserName.Text = user.WebAuthId;
            lblPhone.Text = user.PhoneForForm;
            lblRole.Text = GetUserRole(user.UserRole);
        }
        private string GetUserRole(int userrole)
        {
            switch (userrole)
            {
                case (int)CommonFunctions.UserRoles.Admin:
                    return "Admin";
                case (int)CommonFunctions.UserRoles.Approver:
                    return "Approver";
                case (int)CommonFunctions.UserRoles.Bursar:
                    return "Bursar";
                case (int)CommonFunctions.UserRoles.User:
                    return "User";
            }
            return "";
        }
    }
}