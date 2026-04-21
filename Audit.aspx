<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Audit.aspx.cs" Inherits="TempLoad.Audit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
    </telerik:RadStyleSheetManager>
    <div>
        <img src="images/form_img_1.jpg" /><asp:Label ID="lblUserName" runat="server"></asp:Label><telerik:RadScriptManager
            ID="RadScriptManager1" runat="server">
        </telerik:RadScriptManager>
        <telerik:RadTabStrip ID="RadTabStrip1" runat="server" SelectedIndex="1" CausesValidation="False">
            <Tabs>
                <telerik:RadTab runat="server" NavigateUrl="default.aspx" Text="Enter new loan">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="~/Money.aspx" Text="Enter Money" Selected="True">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="~/Users.aspx" Text="Users">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="~/Report.aspx" Text="Report">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="~/Audit.aspx" Text="Audit">
                </telerik:RadTab>
            </Tabs>
        </telerik:RadTabStrip>
    </div>
    </form>
</body>
</html>
