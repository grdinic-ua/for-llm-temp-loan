using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using TempLoad.Classes;
using TempLoan.Data;

namespace TempLoad
{
    public partial class Default : Page
    {
        private readonly TempLoanDB db = new TempLoanDB();
        protected void Page_Load(object sender, EventArgs e)
        {
            Security();
            if (!Page.IsPostBack)
            {
                Master.MainMenu.Tabs[0].Selected = true;
                rdpCreatedDate.SelectedDate = DateTime.Now;
                printagain.Disabled = true;
                SystemVariable sysdata = db.spGetSystemVariables().ExecuteTypedList<SystemVariable>().FirstOrDefault();
                if (sysdata != null)
                {
                    InterestFee.Text = sysdata.InterestRate.ToString();
                    AppFee.Text = sysdata.AppFee.ToString();
                }
                TempLoanUser user = CommonFunctions.GetTempLoanUser();
                if (user != null)
                {
                    RequesterName.Text = user.NameForForm;
                    RequesterName.Enabled = false;
                }
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            //Response.Redirect("FormToPrint.aspx?id=" + TempLoanInstanceId.Text);
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            int isStillAvailable = db.spIsMoneyAvailable(decimal.Parse(LoanAmount.Text)).ExecuteScalar<int>();
            if (isStillAvailable == 1)
            {
                decimal interestrate = decimal.Parse(InterestFee.Text);
                decimal loanamount = decimal.Parse(LoanAmount.Text);
                decimal applicationfee = decimal.Parse(AppFee.Text);
                decimal totalamountfinancied = decimal.Round(loanamount + applicationfee, 2);
                decimal interestforumla = decimal.Round((interestrate / 12) + 1, 3, MidpointRounding.AwayFromZero);
                decimal totalofpayments = decimal.Round(totalamountfinancied * interestforumla, 2,
                                                        MidpointRounding.AwayFromZero);
                decimal totalfinancedcharged = decimal.Round(totalofpayments - loanamount, 2,
                                                             MidpointRounding.AwayFromZero);
                decimal apr =
                    decimal.Round(
                        (((totalofpayments - loanamount) / loanamount) * decimal.Parse("12")) * decimal.Parse("100"), 1);
                TotalAmountFinanced.Text = totalamountfinancied.ToString();
                //InterestForumla.Text = interestforumla.ToString();
                TotalOfPayments.Text = totalofpayments.ToString();
                TotalFinancedCharged.Text = totalfinancedcharged.ToString();
                APR.Text = apr.ToString() + "%";
                //string termloaninstanceid;
                DataSet ds;
                if (cbApproval.Checked)
                {
                    ds =
                    db.spInsertTempLoanInstance(Term.Text, FirstName.Text, LastName.Text, StudentId.Text,
                                                    DeptAccountNumberDropDown.SelectedValue,
                                                    decimal.Parse(InterestFee.Text), loanamount, applicationfee,
                                                    totalamountfinancied, interestrate, interestforumla, totalofpayments,
                                                    totalfinancedcharged, ApproverName.Text, Phone.Text, apr,
                                                    GetDueInDays(), RequesterName.Text, 2).ExecuteDataSet();
                }
                else
                {
                    if (ApproverName.Text != "")
                    {
                        ds =
                        db.spInsertTempLoanInstance(Term.Text, FirstName.Text, LastName.Text, StudentId.Text,
                                                    DeptAccountNumberDropDown.SelectedValue,
                                                    decimal.Parse(InterestFee.Text), loanamount, applicationfee,
                                                    totalamountfinancied, interestrate, interestforumla, totalofpayments,
                                                    totalfinancedcharged, ApproverName.Text, Phone.Text, apr,
                                                    GetDueInDays(), RequesterName.Text, 1).ExecuteDataSet();
                    }
                    else
                    {
                        ds =
                        db.spInsertTempLoanInstance(Term.Text, FirstName.Text, LastName.Text, StudentId.Text,
                                                    DeptAccountNumberDropDown.SelectedValue,
                                                    decimal.Parse(InterestFee.Text), loanamount, applicationfee,
                                                    totalamountfinancied, interestrate, interestforumla, totalofpayments,
                                                    totalfinancedcharged, CommonFunctions.GetTempLoanUser().NameForForm, Phone.Text, apr,
                                                    GetDueInDays(), RequesterName.Text, 1).ExecuteDataSet();
                    }

                }
                if (ds != null)
                {
                    //termloaninstanceid = ds.Tables[0].Rows[0][0].ToString();
                    TempLoanInstanceId.Value = ds.Tables[0].Rows[0][0].ToString();
                    Button1.Enabled = false;
                    printagain.Disabled = false;
                }
            }
            else
            {
                lblIsAvailable.Text = "There is no more money available for loans at this time.";
            }
        }
        protected void DeptAccountNumberDropDown_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DataTable dataTable =
                db.GetInterestRateForDepartmentText(DeptAccountNumberDropDown.SelectedValue).ExecuteDataSet().
                    Tables[0];
            if (DeptAccountNumberDropDown.SelectedValue.IndexOf("Mgr Approval") > 0)
            {
                AppFee.Text = "0.00";
            }
            else if (DeptAccountNumberDropDown.SelectedValue.Contains("$25")) //added 12/16/14 by Chris Ray
            {

                AppFee.Text = "25.00";
            }
            else if (DeptAccountNumberDropDown.SelectedValue.Contains("$0")) //added 12/16/14 by Chris Ray
                AppFee.Text = "0.00";
            else
            {
                AppFee.Text = "25.00";
            }
            InterestFee.Text = dataTable.Rows[0][0].ToString();
        }
        private DateTime GetDueInDays()
        {
            switch (DueDays.SelectedValue)
            {
                case "30":
                    return DateTime.Now.AddDays(30);
                case "60":
                    return DateTime.Now.AddDays(60);
                case "90":
                    return DateTime.Now.AddDays(90);
            }
            return DateTime.Now;
        }
        private void Security()
        {
            if (CommonFunctions.GetTempLoanUser() != null && CommonFunctions.GetTempLoanUser().UserRole == 2)
            {
                Response.Redirect("Reports.aspx");
            }
        }

        protected void DepartmentAccounts_Selecting(object sender, System.Web.UI.WebControls.SqlDataSourceSelectingEventArgs e)
        {

        }
    }
}