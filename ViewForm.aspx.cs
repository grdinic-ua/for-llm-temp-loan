using System;
using System.Linq;
using TempLoad.Classes;
using TempLoan.Data;

namespace TempLoad
{
    public partial class ViewForm : System.Web.UI.Page
    {
        private readonly TempLoanDB db = new TempLoanDB();
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.MainMenu.Tabs[3].Selected = true;
            if (!Page.IsPostBack)
            {
                SetUserPermission();
                if (HasFormId())
                {
                    TempLoanInstance form = GetFormWithId();
                    TempLoanInstanceId.Value = form.TermLoanInstanceId.ToString();
                    try
                    {
                        DrawForm(form);
                    }
                    catch (Exception)
                    {
                        DrawBackupForm(form);
                    }
                }
            }
        }

        #region Methods
        private void DrawBackupForm(TempLoanInstance form)
        {
            rtbTerm.Text = form.Term;
            rtbLastName.Text = form.LastName;
            rtbFirstName.Text = form.FirstName;
            rtbStudentId.Text = form.StudentId;
            rtbLoanAmount.Text = form.LoanAmount.ToString();
            rtbDeparmentNumber.Text = form.DepartmentAccountNumber;
            rtbTotalAmountFinanced.Text = form.TotalAmountFinanced.ToString();
            rtbTotalFinanceCharge.Text = form.TotalFinanceCharges.ToString();
            rtbTotalOfPayments.Text = form.TotalOfPayments.ToString();
            rtbApr.Text = form.APR.ToString();
            rtbRequesterName.Text = form.RequesterName;
            rtbApprover.Text = form.ApproverName;
            //rcbFormStatus.SelectedValue = form.FormStatusId.ToString();
            rdpLastUpdated.SelectedDate = form.DateSubmitted;
            if (!string.IsNullOrEmpty(form.Bursar))
            {
                rtbBursar.Text = form.Bursar;
            }
            if (form.FormStatusId >= 3)
            {
                printagain.Visible = false;
                rcbFormStatus.Enabled = false;
            }
        }

        private void DrawForm(TempLoanInstance form)
        {
            rtbTerm.Text = form.Term;
            rtbLastName.Text = form.LastName;
            rtbFirstName.Text = form.FirstName;
            rtbStudentId.Text = form.StudentId;
            rtbLoanAmount.Text = form.LoanAmount.ToString();
            rtbDeparmentNumber.Text = form.DepartmentAccountNumber;
            rtbTotalAmountFinanced.Text = form.TotalAmountFinanced.ToString();
            rtbTotalFinanceCharge.Text = form.TotalFinanceCharges.ToString();
            rtbTotalOfPayments.Text = form.TotalOfPayments.ToString();
            rtbApr.Text = form.APR.ToString();
            rdpDueIn.SelectedDate = form.DueIn30DaysDate;
            rtbRequesterName.Text = form.RequesterName;
            rtbApprover.Text = form.ApproverName;
            rcbFormStatus.SelectedValue = form.FormStatusId.ToString();
            rdpLastUpdated.SelectedDate = form.DateSubmitted;
            if (!string.IsNullOrEmpty(form.Bursar))
            {
                rtbBursar.Text = form.Bursar;
            }
            if (form.FormStatusId >= 3)
            {
                printagain.Visible = false;
                rcbFormStatus.Enabled = false;
            }
        }

        private TempLoanInstance GetFormWithId()
        {
            return db.spGetTempLoanInstance(int.Parse(CommonFunctions.GetRequestQueryString("id"))).ExecuteTypedList
                <TempLoanInstance>().FirstOrDefault();
        }

        private static bool HasFormId()
        {
            return !string.IsNullOrEmpty(CommonFunctions.GetRequestQueryString("id"));
        }
        private void SetUserPermission()
        {
            TempLoanUser user = CommonFunctions.GetTempLoanUser();
            switch (user.UserRole)
            {
                case 0:
                    break;
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    rbSave.Enabled = false;
                    break;
            }

        }
        #endregion

        protected void rbSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(CommonFunctions.GetRequestQueryString("id")))
            {
                TempLoanInstance temploan = GetFormWithId();
                if (temploan != null && temploan.FormStatusId < 3)
                {
                    db.UpdateTempLoanStatus(temploan.TermLoanInstanceId, int.Parse(rcbFormStatus.SelectedValue), rtbApprover.Text, rtbBursar.Text).Execute();
                }
                Response.Redirect("Reports.aspx");
            }
        }
        protected void rcbFormStatus_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (rcbFormStatus.SelectedIndex == (int)FormStatuses.Approved || rcbFormStatus.SelectedIndex == (int)FormStatuses.Denied)
            {
                TempLoanUser user = CommonFunctions.GetTempLoanUser();
                rtbApprover.Text = user.NameForForm;
            }
            else if (rcbFormStatus.SelectedIndex == (int)FormStatuses.Issued || rcbFormStatus.SelectedIndex == (int)FormStatuses.Canceled)
            {
                rtbBursar.Text = CommonFunctions.GetTempLoanUser().NameForForm;
            }
        }
        protected void rcbFormStatus_DataBound(object sender, EventArgs e)
        {
            if (CommonFunctions.GetTempLoanUser().UserRole == 0 || CommonFunctions.GetTempLoanUser().UserRole == 1)
            {
                rcbFormStatus.Items[1].Enabled = false;
                rcbFormStatus.Items[2].Enabled = false;
                rcbFormStatus.Items[4].Enabled = false;
            }
            else if (CommonFunctions.GetTempLoanUser().UserRole == 2)
            {
                rcbFormStatus.Items[0].Enabled = false;
                rcbFormStatus.Items[1].Enabled = false;
                rcbFormStatus.Items[3].Enabled = false;
            }
            else
            {
                rcbFormStatus.Items[0].Enabled = false;
                rcbFormStatus.Items[1].Enabled = false;
                rcbFormStatus.Items[2].Enabled = false;
                rcbFormStatus.Items[3].Enabled = false;
                rcbFormStatus.Items[4].Enabled = false;
            }
        }

        private enum FormStatuses
        {
            Approved = 0,
            Pending = 1,
            Issued = 2,
            Denied = 3,
            Canceled = 4
        }
    }
}