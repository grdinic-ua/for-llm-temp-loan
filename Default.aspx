<%@ Page Title="" Language="C#" MasterPageFile="~/TempMaster.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="TempLoad.Default" %>

<%@ MasterType VirtualPath="~/TempMaster.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.3.2/jquery.min.js"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            $('#cbApproval').click(function () {
                if (this.checked) {

                } else {
                    alert("By unchecking this box you will be responsible for authorizing this temporary loan.");
                }
            });
        });

        //        var jQuery = window.jQuery = window.$ = $telerik.$;
        //        (function ($) {
        //            $(document).ready(function () {
        //                if ($('#TempLoanInstanceId').val().length > 0) {
        //                    printloan();
        //                }
        //            });
        //        })($telerik.$);
        function printloan() {
            var newwindow = window.open("formtoprint.aspx?id=" + $('#TempLoanInstanceId').val(), "_new", "", "");
            newwindow.focus();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    APPLICATION AND PROMISSORY NOTE FOR TEMPORARY LOAN
    <fieldset id="dataentry" runat="server">
        <legend>Fill in required information</legend>
        <input type="hidden" id="TempLoanInstanceId" runat="server" clientidmode="Static" />
        <table>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Term:
                </td>
                <td>
                    <telerik:RadComboBox ID="Term" runat="server" DataSourceID="SqlDataSource1" DataTextField="Term"
                        DataValueField="Term" AppendDataBoundItems="true" EmptyMessage="Select a term"
                        CssClass="red-border" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="Term"
                        Display="None" ErrorMessage="You must enter a Term"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Last Name:
                </td>
                <td>
                    <telerik:RadTextBox ID="LastName" runat="server" EmptyMessage="Enter Last Name" Width="125px"
                        BorderColor="Red" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="LastName"
                        Display="None" ErrorMessage="You must enter a last name"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    First Name:
                </td>
                <td>
                    <telerik:RadTextBox ID="FirstName" runat="server" EmptyMessage="Enter First Name"
                        Width="125px" BorderColor="Red" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="FirstName"
                        Display="None" ErrorMessage="You must enter a first name"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Student ID:
                </td>
                <td>
                    <telerik:RadTextBox ID="StudentId" runat="server" EmptyMessage="Enter Student Id"
                        Width="125px" BorderColor="Red" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="StudentId"
                        Display="None" ErrorMessage="You must enter a student id"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Department Account Number:
                </td>
                <td>
                    <telerik:RadComboBox ID="DeptAccountNumberDropDown" runat="server" DataSourceID="DepartmentAccounts"
                        DataTextField="Account" DataValueField="Account" Width="500px" Filter="Contains"
                        AutoPostBack="true" MarkFirstMatch="true" AppendDataBoundItems="true" EnableItemCaching="true"
                        EnableAutomaticLoadOnDemand="true" OnSelectedIndexChanged="DeptAccountNumberDropDown_SelectedIndexChanged"
                        CausesValidation="false" CssClass="red-border" />
                    <asp:SqlDataSource ID="DepartmentAccounts" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
                        SelectCommand="SELECT TOP (1) '' + '' AS Account UNION SELECT AccountNumber + ' ' + AccountName AS Account FROM DepartmentAccounts AS DepartmentAccounts_1 ORDER BY account" OnSelecting="DepartmentAccounts_Selecting">
                    </asp:SqlDataSource>
                    <telerik:RadMaskedTextBox ID="DepartmentAccountNumber" runat="server" Culture="en-US"
                        EmptyMessage="Enter Dept Account Number" Width="150px" Mask="###############"
                        PromptChar=" " Visible="False">
                    </telerik:RadMaskedTextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="DeptAccountNumberDropDown"
                        Display="None" ErrorMessage="You must enter a department account number"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Loan Amount:
                </td>
                <td>
                    <telerik:RadNumericTextBox ID="LoanAmount" runat="server" MaxLength="5" Culture="en-US"
                        Type="Currency" EmptyMessage="Enter loan amount" Width="150px" BorderColor="Red" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="LoanAmount"
                        Display="None" ErrorMessage="You must enter a loan amount"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Approval Needed:
                </td>
                <td>
                    <input id="cbApproval" runat="server" type="checkbox" checked="checked" clientidmode="Static" />
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Interest Rate:
                </td>
                <td>
                    <telerik:RadTextBox ID="InterestFee" runat="server">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Application Fee:
                </td>
                <td>
                    <telerik:RadTextBox ID="AppFee" runat="server" ReadOnly="true">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Total Amount Financed:
                </td>
                <td>
                    <telerik:RadTextBox ID="TotalAmountFinanced" runat="server" ReadOnly="true">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Due in ? Days:
                </td>
                <td>
                    <telerik:RadComboBox ID="DueDays" runat="server" EmptyMessage="Amount of days" CssClass="red-border">
                        <Items>
                            <telerik:RadComboBoxItem Text="30 Days" Value="30" />
                            <telerik:RadComboBoxItem Text="60 Days" Value="60" />
                            <telerik:RadComboBoxItem Text="90 Days" Value="90" />
                        </Items>
                    </telerik:RadComboBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    APR Forumula:
                </td>
                <td>
                    <telerik:RadTextBox ID="APR" runat="server" ReadOnly="true">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Total Financed Charged:
                </td>
                <td>
                    <telerik:RadTextBox ID="TotalFinancedCharged" runat="server" ReadOnly="true">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Total of Payments:
                </td>
                <td>
                    <telerik:RadTextBox ID="TotalOfPayments" runat="server" ReadOnly="true">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Requester Name:
                </td>
                <td>
                    <telerik:RadTextBox ID="RequesterName" runat="server" ReadOnly="False">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Approver Phone:
                </td>
                <td>
                    <telerik:RadTextBox ID="Phone" runat="server" ReadOnly="False">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Approver Name:
                </td>
                <td>
                    <telerik:RadTextBox ID="ApproverName" runat="server" ReadOnly="False">
                    </telerik:RadTextBox>
                </td>
            </tr>
            <tr>
                <td style="text-align: right; vertical-align: top;">
                    Date Created:
                </td>
                <td>
                    <telerik:RadDatePicker ID="rdpCreatedDate" runat="server" Enabled="False" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="Button1" runat="server" Text="Process Loan" CausesValidation="true"
                        OnClick="Button1_Click" />
                    <asp:Label ID="lblIsAvailable" runat="server" ForeColor="Red" />
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                        ShowSummary="False" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <input type="button" id="printagain" runat="server" value="Open Loan Document"
                        onclick="javascript: printloan();" />
                </td>
            </tr>
        </table>
    </fieldset>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
        SelectCommand="SELECT * FROM [AvailableTerms] WHERE IsActive = 1"></asp:SqlDataSource>
 
</asp:Content>
