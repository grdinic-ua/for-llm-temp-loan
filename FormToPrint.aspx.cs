
using PdfSharp.Pdf;
using PdfSharp.Pdf.AcroForms;
using PdfSharp.Pdf.IO;
using System;
using System.IO;
using System.Linq;
using System.Web;
using TempLoad.Classes;
using TempLoan.Data;
using Microsoft.Extensions.Logging;

namespace TempLoad
{
    public partial class FormToPrint : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            string P_InputStream = Server.MapPath("~/Content/APPLICATION_AND_PROMISSORY_NOTE_FOR_TEMPORARY_LOAN.pdf");
            try
            {
                PdfDocument PDFDoc = PdfReader.Open(P_InputStream, PdfDocumentOpenMode.Modify);
                PdfAcroForm PDFForm = PDFDoc.AcroForm;

                if (PDFForm.Elements.ContainsKey("/NeedAppearances"))
                {
                    PDFForm.Elements["/NeedAppearances"] = new PdfBoolean(true);
                }
                else
                {
                    PDFForm.Elements.Add("/NeedAppearances", new PdfBoolean(true));
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    TempLoanDB db = new TempLoanDB();
                    TempLoanInstance rows = db.spGetTempLoanInstance(int.Parse(CommonFunctions.GetRequestQueryString("id"))).ExecuteTypedList<TempLoanInstance>().FirstOrDefault();
                    if (rows != null)
                    {

                        PDFForm.Fields["LastName"].Value = new PdfString(rows.LastName);
                        PDFForm.Fields["FirstName"].Value = new PdfString(rows.FirstName);
                        PDFForm.Fields["StudentId"].Value = new PdfString(rows.StudentId);
                        PDFForm.Fields["LoanAmount"].Value = new PdfString(rows.LoanAmount.ToString());
                        PDFForm.Fields["DeptAcctNo"].Value = new PdfString(rows.DepartmentAccountNumber);
                        PDFForm.Fields["Term"].Value = new PdfString(rows.Term);
                        PDFForm.Fields["Term_2"].Value = new PdfString(rows.Term);
                        PDFForm.Fields["ApproverName"].Value = new PdfString(rows.ApproverName);
                        PDFForm.Fields["ApproverPhoneNumber"].Value = new PdfString(rows.ApproverPhone);
                        PDFForm.Fields["APR"].Value = new PdfString(rows.APR.ToString() + "%");
                        PDFForm.Fields["ApplicationFee"].Value = new PdfString(rows.AppFee.ToString());
                        PDFForm.Fields["DueDate"].Value = new PdfString(DateTime.Today.AddDays(30).ToShortDateString());
                        PDFForm.Fields["TotalFinanceCharge"].Value = new PdfString(rows.TotalFinanceCharges.ToString());
                        PDFForm.Fields["TotalAmountFinanced"].Value = new PdfString((rows.LoanAmount + rows.AppFee).ToString());
                        PDFForm.Fields["TotalOfPayments"].Value = new PdfString(rows.TotalOfPayments.ToString());
                        PDFForm.Fields["InterestRate"].Value = new PdfString((rows.InterestFee * 100).ToString().Substring(0, 1));
                        PDFForm.Fields["AmountRequested"].Value = new PdfString(rows.LoanAmount.ToString());
                    }

                    PDFDoc.Save(ms, false);
                    DownloadAsPDF(ms);                    
                }

                #region LUIS' LEGACY CODE - updated by CB - 8/7/2018
                /*using (MemoryStream ms = new MemoryStream())
                {
                    TempLoanDB db = new TempLoanDB();
                    TempLoanInstance rows = db.spGetTempLoanInstance(int.Parse(CommonFunctions.GetRequestQueryString("id"))).ExecuteTypedList<TempLoanInstance>().FirstOrDefault();
                    if (rows != null)
                    {

                        document.AcroForm.Fields["LastName"].Value = new PdfString(rows.LastName);
                        document.AcroForm.Fields["FirstName"].Value = new PdfString(rows.FirstName);
                        document.AcroForm.Fields["StudentId"].Value = new PdfString(rows.StudentId);
                        document.AcroForm.Fields["LoanAmount"].Value = new PdfString(rows.LoanAmount.ToString());
                        document.AcroForm.Fields["DeptAcctNo"].Value = new PdfString(rows.DepartmentAccountNumber); 
                        document.AcroForm.Fields["Term"].Value = new PdfString(rows.Term);
                        document.AcroForm.Fields["Term_2"].Value = new PdfString(rows.Term);
                        document.AcroForm.Fields["ApproverName"].Value = new PdfString(rows.ApproverName);
                        document.AcroForm.Fields["ApproverPhoneNumber"].Value = new PdfString(rows.ApproverPhone);
                        document.AcroForm.Fields["APR"].Value = new PdfString(rows.APR.ToString() + "%");
                        document.AcroForm.Fields["ApplicationFee"].Value = new PdfString(rows.AppFee.ToString());
                        document.AcroForm.Fields["DueDate"].Value = new PdfString(DateTime.Today.AddDays(30).ToShortDateString());
                        document.AcroForm.Fields["TotalFinanceCharge"].Value = new PdfString(rows.TotalFinanceCharges.ToString());
                        document.AcroForm.Fields["TotalAmountFinanced"].Value = new PdfString((rows.LoanAmount + rows.AppFee).ToString());
                        document.AcroForm.Fields["TotalOfPayments"].Value = new PdfString(rows.TotalOfPayments.ToString());
                        document.AcroForm.Fields["InterestRate"].Value = new PdfString((rows.InterestFee * 100).ToString().Substring(0, 1));
                        document.AcroForm.Fields["AmountRequested"].Value = new PdfString(rows.LoanAmount.ToString());
                    }

                    //stamper.Close();
                    document.Save(ms, false);
                    DownloadAsPDF(ms);
                }*/
                #endregion
            }
            catch (Exception ex)
            {
                //Response.Write("<h1>An exception has been thrown!</h1>");
                //Response.Write("<br/>");
                //Response.Write(ex.StackTrace);

                if (!(ex is System.Threading.ThreadAbortException))
                    Response.Redirect("~/Content/APPLICATION_AND_PROMISSORY_NOTE_FOR_TEMPORARY_LOAN.pdf");
            }


        }

        /// <summary>
        /// Downloads as pdf. From http://simpledotnetsolutions.wordpress.com/2012/04/08/itextsharp-few-c-examples/
        /// Updated to use more modern download technique, which was causing errors - CB - 8/7/2018
        /// </summary>
        /// <param name="ms"></param>
        private void DownloadAsPDF(MemoryStream ms)
        {
            byte[] PDFFileBytes = ms.ToArray();

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AppendHeader("Content-Disposition", "attachment;filename=APPLICATION_AND_PROMISSORY_NOTE_FOR_TEMPORARY_LOAN.pdf");
            Response.AppendHeader("Content-Length", PDFFileBytes.Length.ToString());
            Response.BinaryWrite(PDFFileBytes);
            Response.Flush();
            Response.Close();
            ms.Close();
            HttpContext.Current.ApplicationInstance.CompleteRequest();         
        }
    }
}