using System;
using System.Configuration;
using System.Web.Security;
using TempLoad.Classes;
using TempLoan.Data;

namespace TempLoad
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (ConfigurationManager.AppSettings["REDIRECTURL"] == "TempLoan")
            {
                FormsAuthentication.SetAuthCookie(ConfigurationManager.AppSettings["LocalUser"], true);
                FormsAuthentication.RedirectFromLoginPage(ConfigurationManager.AppSettings["LocalUser"], false);
            }
            else
            {
                try
                {
                    EMSG.ApplicationBlocks.WebAuthResponse WAR = EMSG.ApplicationBlocks.WebAuthOperations.ValidateTicket(
                                       System.Web.HttpContext.Current.Request,
                                       System.Web.HttpContext.Current.Response,
                                       Request.Url.GetLeftPart(UriPartial.Path),
                                       System.Configuration.ConfigurationManager.AppSettings["ApplicationName"]
                                       );

                    CommonFunctions.SetSession("Webauthid", WAR.NetID);

                    TempLoanUser user = CommonFunctions.GetTempLoanUser(WAR.NetID);
                    if (user != null)
                    {
                        if (user.UserRole == 3)
                        {
                            CommonFunctions.SetSession("RedirectAccordingToRole", "True");
                        }
                    }
                    FormsAuthentication.RedirectFromLoginPage(WAR.NetID, false);
                }
                catch (Exception ex)
                {

                }

            }
        }
    }
}