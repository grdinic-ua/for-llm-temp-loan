using System;
using System.Data;
using System.Web.UI;
using TempLoad.Classes;
using TempLoan.Data;

namespace TempLoad
{
    public partial class Money : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Security();
            if (!Page.IsPostBack)
            {
                Master.MainMenu.Tabs[1].Selected = true;
                if (!Page.IsPostBack)
                {
                    SetUpMoneyTracker();
                }
            }
        }
        private void SetUpMoneyTracker()
        {
            TempLoanDB db = new TempLoanDB();
            DataSet ds = db.spGetMoneyTotals().ExecuteDataSet();
            if (ds != null)
            {
                lblTotal.Text = "$" + ds.Tables[0].Rows[0][0].ToString();
                lblUsed.Text = "$" + ds.Tables[0].Rows[0][1].ToString();
                lblNet.Text = "$" + ds.Tables[0].Rows[0][2].ToString();
            }
        }
        private void Security()
        {
            if (CommonFunctions.GetTempLoanUser().UserRole != 0)
            {
                Response.Redirect("Reports.aspx");
            }
        }
        protected void refresh_Click(object sender, EventArgs e)
        {
            SetUpMoneyTracker();
        }
    }
}