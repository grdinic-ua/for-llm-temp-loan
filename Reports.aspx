<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="TempLoad.Reports" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
    </telerik:RadStyleSheetManager>
    <div>
        <img src="images/form_img_1.jpg" alt="none" />
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
            <Scripts>
                <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.Core.js" />
                <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQuery.js" />
                <asp:ScriptReference Assembly="Telerik.Web.UI" Name="Telerik.Web.UI.Common.jQueryInclude.js" />
            </Scripts>
        </telerik:RadScriptManager>
        <div style="text-align: right;">
            Logged in as:
            <asp:Label ID="lblUserName" runat="server" Font-Bold="True" Font-Size="12"></asp:Label>
        </div>
        <telerik:RadTabStrip ID="MainMenu" runat="server" SelectedIndex="3" CausesValidation="False">
            <Tabs>
                <telerik:RadTab runat="server" NavigateUrl="default.aspx" Text="Enter new loan">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="~/Money.aspx" Text="Enter Money">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="~/Users.aspx" Text="Users">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="~/Reports.aspx" Text="Report">
                </telerik:RadTab>
                <telerik:RadTab runat="server" NavigateUrl="Terms.aspx" Text="Term Administration">
                </telerik:RadTab>
            </Tabs>
        </telerik:RadTabStrip>
        <div>
            <telerik:RadTabStrip ID="rts" runat="server" MultiPageID="rmp">
                <Tabs>
                    <telerik:RadTab Text="Pending" Selected="True" />
                    <telerik:RadTab Text="Show All" />
                    <telerik:RadTab Text="Past Terms" />
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rmp" runat="server">
                <telerik:RadPageView ID="Pending" runat="server" Selected="True">
                    <!-- PENDING LOANS -->
                    <telerik:RadGrid ID="RadGrid1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1"
                        GridLines="None" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True"
                        CellSpacing="0">
                        <GroupingSettings CaseSensitive="False" />
                        <MasterTableView DataKeyNames="TermLoanInstanceId" DataSourceID="SqlDataSource1">
                            <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                            <RowIndicatorColumn FilterControlAltText="Filter RowIndicator column" Visible="True">
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn FilterControlAltText="Filter ExpandColumn column" Visible="True">
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridHyperLinkColumn Text="View/Edit" HeaderText="View/Edit" DataNavigateUrlFormatString="ViewForm.aspx?id={0}"
                                    DataNavigateUrlFields="TermLoanInstanceId" />
                                <telerik:GridBoundColumn DataField="Term" HeaderText="Term" SortExpression="Term"
                                    UniqueName="Term">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LastName" HeaderText="Last Name" SortExpression="LastName"
                                    UniqueName="LastName">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="FirstName" HeaderText="First Name" SortExpression="FirstName"
                                    UniqueName="FirstName">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="StudentId" HeaderText="Student ID" SortExpression="StudentId"
                                    UniqueName="StudentId">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LoanAmount" DataType="System.Decimal" HeaderText="Loan Amount"
                                    SortExpression="LoanAmount" UniqueName="LoanAmount">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="DepartmentAccountNumber" HeaderText="Department Account Number"
                                    SortExpression="DepartmentAccountNumber" UniqueName="DepartmentAccountNumber">
                                </telerik:GridBoundColumn>
                                <telerik:GridDateTimeColumn DataField="DueIn30DaysDate" DataType="System.DateTime"
                                    AllowFiltering="False" HeaderText="Due Date" SortExpression="DueIn30DaysDate"
                                    UniqueName="DueIn30DaysDate" DataFormatString="{0:d}">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="RequesterName" FilterControlAltText="Filter RequesterName column"
                                    HeaderText="Requester Name" SortExpression="RequesterName" UniqueName="RequesterName">
                                </telerik:GridBoundColumn>
                                <telerik:GridDateTimeColumn DataField="DateUpdated" UniqueName="DateUpdated" DataType="System.DateTime"
                                    AllowFiltering="False" DataFormatString="{0:d}" HeaderText="Date Updated">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="FormStatus" HeaderText="Form Status" SortExpression="FormStatus"
                                    UniqueName="FormStatus">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ApproverName" FilterControlAltText="Filter ApproverName column"
                                    HeaderText="Approver Name" SortExpression="ApproverName" UniqueName="ApproverName">
                                </telerik:GridBoundColumn>
                            </Columns>
                            <EditFormSettings>
                                <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                </EditColumn>
                            </EditFormSettings>
                        </MasterTableView>
                        <FilterMenu EnableImageSprites="False">
                        </FilterMenu>
                    </telerik:RadGrid>
                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
                        OldValuesParameterFormatString="original_{0}" SelectCommand="SELECT [TermLoanInstanceId], [Term], [LastName], [FirstName], [StudentId], [LoanAmount], [DepartmentAccountNumber], [TotalAmountFinanced], [TotalFinanceCharges], [TotalOfPayments], [APR], [DueIn30DaysDate], [RequesterName], [DateUpdated], [ApproverName], dbo.GetStatusFromStatusId(FormStatusId) AS FormStatus FROM [TempLoanInstances] WHERE ([FormStatusId] = @FormStatusId)">
                        <SelectParameters>
                            <asp:Parameter DefaultValue="2" Name="FormStatusId" Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>
                </telerik:RadPageView>
                <telerik:RadPageView ID="ShowAll" runat="server">
                    <!-- ALL LOANS -->
                    <telerik:RadGrid ID="RadGrid2" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource2"
                        GridLines="None" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True"
                        CellSpacing="0">
                        <GroupingSettings CaseSensitive="False" />
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                        <MasterTableView DataKeyNames="TermLoanInstanceId" DataSourceID="SqlDataSource2">
                            <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                            <RowIndicatorColumn FilterControlAltText="Filter RowIndicator column" Visible="True">
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn FilterControlAltText="Filter ExpandColumn column" Visible="True">
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridHyperLinkColumn Text="View/Edit" HeaderText="View/Edit" DataNavigateUrlFormatString="ViewForm.aspx?id={0}"
                                    DataNavigateUrlFields="TermLoanInstanceId" />
                                <telerik:GridBoundColumn DataField="Term" HeaderText="Term" SortExpression="Term"
                                    UniqueName="Term">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LastName" HeaderText="Last Name" SortExpression="LastName"
                                    UniqueName="LastName">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="FirstName" HeaderText="First Name" SortExpression="FirstName"
                                    UniqueName="FirstName">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="StudentId" HeaderText="Student ID" SortExpression="StudentId"
                                    UniqueName="StudentId">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LoanAmount" DataType="System.Decimal" HeaderText="Loan Amount"
                                    SortExpression="LoanAmount" UniqueName="LoanAmount">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="DepartmentAccountNumber" HeaderText="Department Account Number"
                                    SortExpression="DepartmentAccountNumber" UniqueName="DepartmentAccountNumber">
                                </telerik:GridBoundColumn>
                                <telerik:GridDateTimeColumn DataField="DueIn30DaysDate" DataType="System.DateTime"
                                    AllowFiltering="False" HeaderText="Due Date" SortExpression="DueIn30DaysDate"
                                    UniqueName="DueIn30DaysDate" DataFormatString="{0:d}">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="RequesterName" FilterControlAltText="Filter RequesterName column"
                                    HeaderText="Requester Name" SortExpression="RequesterName" UniqueName="RequesterName">
                                </telerik:GridBoundColumn>
                                <telerik:GridDateTimeColumn DataField="DateUpdated" UniqueName="DateUpdated" DataType="System.DateTime"
                                    AllowFiltering="False" DataFormatString="{0:d}" HeaderText="Date Updated">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="FormStatus" HeaderText="Form Status" SortExpression="FormStatus"
                                    UniqueName="FormStatus">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ApproverName" FilterControlAltText="Filter ApproverName column"
                                    HeaderText="Approver Name" SortExpression="ApproverName" UniqueName="ApproverName">
                                </telerik:GridBoundColumn>
                            </Columns>
                            <EditFormSettings>
                                <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                </EditColumn>
                            </EditFormSettings>
                        </MasterTableView>
                        <FilterMenu EnableImageSprites="False">
                        </FilterMenu>
                    </telerik:RadGrid>
                    <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
                        OldValuesParameterFormatString="original_{0}" SelectCommand="GetCurrentTermLoans"
                        SelectCommandType="StoredProcedure"></asp:SqlDataSource>
                </telerik:RadPageView>
                <telerik:RadPageView ID="PastTerms" runat="server">
                    <!-- PAST TERM LOANS GRID -->
                    <telerik:RadGrid ID="RadGrid3" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource3"
                        GridLines="None" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True"
                        CellSpacing="0">
                        <GroupingSettings CaseSensitive="False" />
                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                        <MasterTableView DataKeyNames="TermLoanInstanceId" DataSourceID="SqlDataSource3">
                            <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
                            <RowIndicatorColumn FilterControlAltText="Filter RowIndicator column" Visible="True">
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn FilterControlAltText="Filter ExpandColumn column" Visible="True">
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridHyperLinkColumn Text="View/Edit" HeaderText="View/Edit" DataNavigateUrlFormatString="ViewForm.aspx?id={0}"
                                    DataNavigateUrlFields="TermLoanInstanceId" />
                                <telerik:GridBoundColumn DataField="Term" HeaderText="Term" SortExpression="Term"
                                    UniqueName="Term">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LastName" HeaderText="Last Name" SortExpression="LastName"
                                    UniqueName="LastName">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="FirstName" HeaderText="First Name" SortExpression="FirstName"
                                    UniqueName="FirstName">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="StudentId" HeaderText="Student ID" SortExpression="StudentId"
                                    UniqueName="StudentId">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="LoanAmount" DataType="System.Decimal" HeaderText="Loan Amount"
                                    SortExpression="LoanAmount" UniqueName="LoanAmount">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="DepartmentAccountNumber" HeaderText="Department Account Number"
                                    SortExpression="DepartmentAccountNumber" UniqueName="DepartmentAccountNumber">
                                </telerik:GridBoundColumn>
                                <telerik:GridDateTimeColumn DataField="DueIn30DaysDate" DataType="System.DateTime"
                                    AllowFiltering="False" HeaderText="Due Date" SortExpression="DueIn30DaysDate"
                                    UniqueName="DueIn30DaysDate" DataFormatString="{0:d}">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="RequesterName" FilterControlAltText="Filter RequesterName column"
                                    HeaderText="Requester Name" SortExpression="RequesterName" UniqueName="RequesterName">
                                </telerik:GridBoundColumn>
                                <telerik:GridDateTimeColumn DataField="DateUpdated" UniqueName="DateUpdated" DataType="System.DateTime"
                                    AllowFiltering="False" DataFormatString="{0:d}" HeaderText="Date Updated">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="FormStatus" HeaderText="Form Status" SortExpression="FormStatus"
                                    UniqueName="FormStatus">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="ApproverName" FilterControlAltText="Filter ApproverName column"
                                    HeaderText="Approver Name" SortExpression="ApproverName" UniqueName="ApproverName">
                                </telerik:GridBoundColumn>
                            </Columns>
                            <EditFormSettings>
                                <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                                </EditColumn>
                            </EditFormSettings>
                        </MasterTableView>
                        <FilterMenu EnableImageSprites="False">
                        </FilterMenu>
                    </telerik:RadGrid>
                    <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
                        SelectCommand="spGetPastTermsLoanInstances" SelectCommandType="StoredProcedure">
                    </asp:SqlDataSource>
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
    </div>
    </form>
</body>
</html>
