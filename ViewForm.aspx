<%@ Page Title="" Language="C#" MasterPageFile="~/TempMaster.Master" AutoEventWireup="true"
    CodeBehind="ViewForm.aspx.cs" Inherits="TempLoad.ViewForm" %>

<%@ MasterType VirtualPath="~/TempMaster.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function printloan() {
            var newwindow = window.open("formtoprint.aspx?id=" + $('#TempLoanInstanceId').val(), "_new", "", "");
            newwindow.focus();
        }    

    </script>
    <telerik:RadAjaxManager ID="ram" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="rcbFormStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rtbApprover" />
                    <telerik:AjaxUpdatedControl ControlID="rtbBursar" />
                    <telerik:AjaxUpdatedControl ControlID="rcbFormStatus" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <input type="hidden" id="TempLoanInstanceId" runat="server" clientidmode="Static" />
    <fieldset>
        <legend>View Form</legend>
        <table>
            <tr>
                <td style="text-align: right;">
                    Term:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbTerm" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Last Name:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbLastName" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    First Name:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbFirstName" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Student ID:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbStudentId" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Loan Amount:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbLoanAmount" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Department Account Number:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbDeparmentNumber" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Total Amount Financed:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbTotalAmountFinanced" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Total Finance Charge:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbTotalFinanceCharge" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Total of Payments:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbTotalOfPayments" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    APR:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbApr" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Due in Days Date:
                </td>
                <td>
                    <telerik:RadDatePicker ID="rdpDueIn" runat="server" Enabled="False" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Requester Name:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbRequesterName" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Approver:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbApprover" runat="server" ReadOnly="True" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Bursar:
                </td>
                <td>
                    <telerik:RadTextBox ID="rtbBursar" runat="server" ReadOnly="True" ClientIDMode="Static" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Form Status:
                </td>
                <td>
                    <telerik:RadComboBox ID="rcbFormStatus" runat="server" DataSourceID="FormStatusDS"
                        AutoPostBack="True" DataTextField="FormStatus" DataValueField="FormStatusId"
                        EmptyMessage="No Status Here" OnSelectedIndexChanged="rcbFormStatus_SelectedIndexChanged"
                        OnDataBound="rcbFormStatus_DataBound" />
                    <asp:SqlDataSource ID="FormStatusDS" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
                        SelectCommand="SELECT * FROM [FormStatuses]"></asp:SqlDataSource>
                </td>
            </tr>
            <tr>
                <td style="text-align: right;">
                    Last Updated:
                </td>
                <td>
                    <telerik:RadDatePicker ID="rdpLastUpdated" runat="server" Enabled="False" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <telerik:RadButton ID="rbSave" runat="server" Text="Save" OnClick="rbSave_Click" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <input type="button" id="printagain" runat="server" value="Print" onclick="javascript:printloan();" />
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
