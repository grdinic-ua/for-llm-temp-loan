<%@ Page Title="" Language="C#" MasterPageFile="~/TempMaster.Master" AutoEventWireup="true"
    CodeBehind="Money.aspx.cs" Inherits="TempLoad.Money" %>

<%@ MasterType VirtualPath="~/TempMaster.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <telerik:RadAjaxManager runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="refresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblTotal" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblUsed" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblNet" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="refresh" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadGrid ID="RadGrid1" runat="server" DataSourceID="MoneyDS" GridLines="None"
        AutoGenerateColumns="False" CellSpacing="0" AllowAutomaticDeletes="True" AllowAutomaticInserts="True"
        AllowAutomaticUpdates="True">
        <ClientSettings>
            <Selecting AllowRowSelect="True" />
        </ClientSettings>
        <MasterTableView DataKeyNames="MoneyPoolId" DataSourceID="MoneyDS" InsertItemPageIndexAction="ShowItemOnCurrentPage"
            CommandItemDisplay="TopAndBottom" InsertItemDisplay="Top">
            <CommandItemSettings ExportToPdfText="Export to Pdf"></CommandItemSettings>
            <RowIndicatorColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </RowIndicatorColumn>
            <ExpandCollapseColumn>
                <HeaderStyle Width="20px"></HeaderStyle>
            </ExpandCollapseColumn>
            <Columns>
                <telerik:GridBoundColumn DataField="MoneyAdded" DataType="System.Decimal" FilterControlAltText="Filter MoneyAdded column"
                    HeaderText="$ Added" SortExpression="MoneyAdded" UniqueName="MoneyAdded">
                </telerik:GridBoundColumn>
                <telerik:GridDateTimeColumn DataField="DateOfTransaction" DataType="System.DateTime"
                    FilterControlAltText="Filter DateOfTransaction column" HeaderText="Date Of Transaction"
                    SortExpression="DateOfTransaction" UniqueName="DateOfTransaction" DataFormatString="{0:MM/dd/yyyy}" ReadOnly="True">
                </telerik:GridDateTimeColumn>
            </Columns>
            <EditFormSettings>
                <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                </EditColumn>
            </EditFormSettings>
        </MasterTableView>
        <FilterMenu EnableImageSprites="False">
        </FilterMenu>
    </telerik:RadGrid>
    <asp:SqlDataSource ID="MoneyDS" runat="server" ConflictDetection="CompareAllValues"
        ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>" DeleteCommand="DELETE FROM [MoneyPool] WHERE [MoneyPoolId] = @original_MoneyPoolId AND [MoneyAdded] = @original_MoneyAdded AND [DateOfTransaction] = @original_DateOfTransaction"
        InsertCommand="INSERT INTO [MoneyPool] ([MoneyAdded], [DateOfTransaction]) VALUES (@MoneyAdded, GETDATE())" OldValuesParameterFormatString="original_{0}"
        SelectCommand="SELECT * FROM [MoneyPool] ORDER BY [DateOfTransaction] DESC" UpdateCommand="UPDATE [MoneyPool] SET [MoneyAdded] = @MoneyAdded, [DateOfTransaction] = @DateOfTransaction WHERE [MoneyPoolId] = @original_MoneyPoolId AND [MoneyAdded] = @original_MoneyAdded AND [DateOfTransaction] = @original_DateOfTransaction">
        <DeleteParameters>
            <asp:Parameter Name="original_MoneyPoolId" Type="Int32" />
            <asp:Parameter Name="original_MoneyAdded" Type="Decimal" />
            <asp:Parameter Name="original_DateOfTransaction" Type="DateTime" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="MoneyAdded" Type="Decimal" />
            <asp:Parameter Name="DateOfTransaction" Type="DateTime" />
        </InsertParameters>
        <UpdateParameters>
            <asp:Parameter Name="MoneyAdded" Type="Decimal" />
            <asp:Parameter Name="DateOfTransaction" Type="DateTime" />
            <asp:Parameter Name="original_MoneyPoolId" Type="Int32" />
            <asp:Parameter Name="original_MoneyAdded" Type="Decimal" />
            <asp:Parameter Name="original_DateOfTransaction" Type="DateTime" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <fieldset id="fieldset">
        <legend>Money Tracker</legend>
        Total Money: 
        <asp:Label ID="lblTotal" runat="server" Font-Bold="True" />
        Used Money:
        <asp:Label ID="lblUsed" runat="server" Font-Bold="True" />
        Net:
        <asp:Label ID="lblNet" runat="server" Font-Bold="True" />
        <span style="float:right;">
            <telerik:RadButton ID="refresh" runat="server" ButtonType="LinkButton" Text="Refresh"
                OnClick="refresh_Click">
            </telerik:RadButton>
        </span>
    </fieldset>
</asp:Content>
