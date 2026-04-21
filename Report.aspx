<%@ Page Title="" Language="C#" MasterPageFile="~/TempMaster.Master" AutoEventWireup="true"
    CodeBehind="Report.aspx.cs" Inherits="TempLoad.Report1" %>

<%@ MasterType VirtualPath="~/TempMaster.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <telerik:RadTabStrip ID="rts" runat="server" MultiPageID="rmp">
            <Tabs>
                <telerik:RadTab Text="Pending" Selected="True" />
                <telerik:RadTab Text="Show All" />
            </Tabs>
        </telerik:RadTabStrip>
        <telerik:RadMultiPage ID="rmp" runat="server">
            <telerik:RadPageView ID="Pending" runat="server" Selected="True">
                <asp:Button ID="Button1" runat="server" Text="Export To Excel" OnClick="Button1_Click" />
                <telerik:RadGrid ID="RadGrid1" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource1"
                    GridLines="None" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True"
                    Height="550px" Width="945px" CellSpacing="0">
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
                            <%--<telerik:GridBoundColumn DataField="TotalAmountFinanced" DataType="System.Decimal"
                                HeaderText="TotalAmountFinanced" SortExpression="TotalAmountFinanced" UniqueName="TotalAmountFinanced">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalFinanceCharges" DataType="System.Decimal"
                                HeaderText="TotalFinanceCharges" SortExpression="TotalFinanceCharges" UniqueName="TotalFinanceCharges">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalOfPayments" DataType="System.Decimal" HeaderText="TotalOfPayments"
                                SortExpression="TotalOfPayments" UniqueName="TotalOfPayments">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="APR" DataType="System.Decimal" HeaderText="APR"
                                SortExpression="APR" UniqueName="APR">
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridDateTimeColumn DataField="DueIn30DaysDate" DataType="System.DateTime"
                                HeaderText="Due Date" SortExpression="DueIn30DaysDate" UniqueName="DueIn30DaysDate"
                                DataFormatString="{0:d}">
                            </telerik:GridDateTimeColumn>
                            <telerik:GridBoundColumn DataField="RequesterName" FilterControlAltText="Filter RequesterName column"
                                HeaderText="Requester Name" SortExpression="RequesterName" UniqueName="RequesterName">
                            </telerik:GridBoundColumn>
                            <telerik:GridDateTimeColumn DataField="DateUpdated" UniqueName="DateUpdated" DataType="System.DateTime"
                                DataFormatString="{0:d}" HeaderText="Date Updated">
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
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True">
                        </Scrolling>
                    </ClientSettings>
                </telerik:RadGrid>
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
                    OldValuesParameterFormatString="original_{0}" SelectCommand="SELECT [TermLoanInstanceId], [Term], [LastName], [FirstName], [StudentId], [LoanAmount], [DepartmentAccountNumber], [TotalAmountFinanced], [TotalFinanceCharges], [TotalOfPayments], [APR], [DueIn30DaysDate], [RequesterName], [DateUpdated], [ApproverName], dbo.GetStatusFromStatusId(FormStatusId) AS FormStatus FROM [TempLoanInstances] WHERE ([FormStatusId] = @FormStatusId)">
                    <SelectParameters>
                        <asp:Parameter DefaultValue="2" Name="FormStatusId" Type="Int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </telerik:RadPageView>
            <telerik:RadPageView ID="ShowAll" runat="server">
                <asp:Button ID="Button2" runat="server" Text="Export To Excel" OnClick="Button2_Click" />
                <telerik:RadGrid ID="RadGrid2" runat="server" AutoGenerateColumns="False" DataSourceID="SqlDataSource2"
                    GridLines="None" AllowFilteringByColumn="True" AllowPaging="True" AllowSorting="True"
                    Height="550px" Width="945px" CellSpacing="0">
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
                            <%--<telerik:GridBoundColumn DataField="TotalAmountFinanced" DataType="System.Decimal"
                                HeaderText="TotalAmountFinanced" SortExpression="TotalAmountFinanced" UniqueName="TotalAmountFinanced">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalFinanceCharges" DataType="System.Decimal"
                                HeaderText="TotalFinanceCharges" SortExpression="TotalFinanceCharges" UniqueName="TotalFinanceCharges">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="TotalOfPayments" DataType="System.Decimal" HeaderText="TotalOfPayments"
                                SortExpression="TotalOfPayments" UniqueName="TotalOfPayments">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="APR" DataType="System.Decimal" HeaderText="APR"
                                SortExpression="APR" UniqueName="APR">
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridDateTimeColumn DataField="DueIn30DaysDate" DataType="System.DateTime"
                                HeaderText="Due Date" SortExpression="DueIn30DaysDate" UniqueName="DueIn30DaysDate"
                                DataFormatString="{0:d}">
                            </telerik:GridDateTimeColumn>
                            <telerik:GridBoundColumn DataField="RequesterName" FilterControlAltText="Filter RequesterName column"
                                HeaderText="Requester Name" SortExpression="RequesterName" UniqueName="RequesterName">
                            </telerik:GridBoundColumn>
                            <telerik:GridDateTimeColumn DataField="DateUpdated" UniqueName="DateUpdated" DataType="System.DateTime"
                                DataFormatString="{0:d}" HeaderText="Date Updated">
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
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True">
                        </Scrolling>
                    </ClientSettings>
                </telerik:RadGrid>
                <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
                    OldValuesParameterFormatString="original_{0}" SelectCommand="SELECT [TermLoanInstanceId], [Term], [LastName], [FirstName], [StudentId], [LoanAmount], [DepartmentAccountNumber], [TotalAmountFinanced], [TotalFinanceCharges], [TotalOfPayments], [APR], [DueIn30DaysDate], [RequesterName], [DateUpdated], [ApproverName], dbo.GetStatusFromStatusId(FormStatusId) AS FormStatus FROM [TempLoanInstances]">
                </asp:SqlDataSource>
            </telerik:RadPageView>
        </telerik:RadMultiPage>
    </div>
</asp:Content>
