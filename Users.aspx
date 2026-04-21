<%@ Page Title="" Language="C#" MasterPageFile="~/TempMaster.Master" AutoEventWireup="true"
    CodeBehind="Users.aspx.cs" Inherits="TempLoad.Users1" %>

<%@ MasterType VirtualPath="~/TempMaster.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <fieldset>
        <legend>Users</legend>
        <telerik:RadGrid ID="Users" runat="server" CellSpacing="0" DataSourceID="UsersDS"
            GridLines="None" AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowAutomaticUpdates="True"
            AllowFilteringByColumn="True" AllowPaging="True" PageSize="15">
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView AutoGenerateColumns="False" DataKeyNames="TempLoanUserId" DataSourceID="UsersDS"
                CommandItemDisplay="Top">
                <CommandItemSettings ExportToPdfText="Export to PDF"></CommandItemSettings>
                <RowIndicatorColumn Visible="True" FilterControlAltText="Filter RowIndicator column">
                    <HeaderStyle Width="20px"></HeaderStyle>
                </RowIndicatorColumn>
                <ExpandCollapseColumn Visible="True" FilterControlAltText="Filter ExpandColumn column">
                    <HeaderStyle Width="20px"></HeaderStyle>
                </ExpandCollapseColumn>
                <Columns>
                    <telerik:GridEditCommandColumn UniqueName="EditCommandColumn">
                        <ItemStyle Width="75px"></ItemStyle>
                    </telerik:GridEditCommandColumn>
                    <%--<telerik:GridButtonColumn CommandName="Delete" Text="Delete">
                        <ItemStyle Width="75px"></ItemStyle>
                    </telerik:GridButtonColumn>--%>
                    <telerik:GridBoundColumn DataField="WebAuthId" FilterControlAltText="Filter WebAuthId column"
                        HeaderText="Net Id" SortExpression="WebAuthId" UniqueName="WebAuthId">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="NameForForm" FilterControlAltText="Filter NameForForm column"
                        HeaderText="Name For Form" SortExpression="NameForForm" UniqueName="NameForForm">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="PhoneForForm" FilterControlAltText="Filter PhoneForForm column"
                        HeaderText="Phone" SortExpression="PhoneForForm" UniqueName="PhoneForForm">
                    </telerik:GridBoundColumn>
                    <telerik:GridDropDownColumn UniqueName="UserRole" HeaderText="User Role" DataSourceID="UserRoles"
                        DataField="UserRole" ListTextField="UserRoleDesc" ListValueField="UserType">
                    </telerik:GridDropDownColumn>
                    <telerik:GridCheckBoxColumn DataField="IsActive" DataType="System.Boolean" FilterControlAltText="Filter IsActive column"
                        HeaderText="IsActive" SortExpression="IsActive" UniqueName="IsActive">
                    </telerik:GridCheckBoxColumn>
                </Columns>
                <EditFormSettings>
                    <EditColumn FilterControlAltText="Filter EditCommandColumn column">
                    </EditColumn>
                </EditFormSettings>
            </MasterTableView>
            <FilterMenu EnableImageSprites="False">
            </FilterMenu>
        </telerik:RadGrid>
        <asp:SqlDataSource ID="UsersDS" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
            DeleteCommand="DELETE FROM [TempLoanUsers] WHERE [TempLoanUserId] = @TempLoanUserId"
            InsertCommand="INSERT INTO [TempLoanUsers] ([WebAuthId], [NameForForm], [PhoneForForm], [UserRole], [IsActive]) VALUES (@WebAuthId, @NameForForm, @PhoneForForm, @UserRole, @IsActive)"
            UpdateCommand="UPDATE [TempLoanUsers] SET [WebAuthId] = @WebAuthId, [NameForForm] = @NameForForm, [PhoneForForm] = @PhoneForForm, [UserRole] = @UserRole, [IsActive] = @IsActive WHERE [TempLoanUserId] = @TempLoanUserId"
            SelectCommand="SELECT * FROM [TempLoanUsers] ORDER BY [WebAuthId]">
            <DeleteParameters>
                <asp:Parameter Name="TempLoanUserId" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="WebAuthId" Type="String" />
                <asp:Parameter Name="NameForForm" Type="String" />
                <asp:Parameter Name="PhoneForForm" Type="String" />
                <asp:Parameter Name="UserRole" Type="Int32" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="WebAuthId" Type="String" />
                <asp:Parameter Name="NameForForm" Type="String" />
                <asp:Parameter Name="PhoneForForm" Type="String" />
                <asp:Parameter Name="UserRole" Type="Int32" />
                <asp:Parameter Name="TempLoanUserId" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="UserRoles" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
            SelectCommand="select 0 as UserType, 'Admin' UserRoleDesc
                       union
                       select 1 as UserType, 'Approver' UserRoleDesc
                       union
                       select 2 as UserType, 'Bursar' UserRoleDesc
                       union 
                       select 3 as UserType, 'User' UserRoleDesc" />
    </fieldset>
</asp:Content>
