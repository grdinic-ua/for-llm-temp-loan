<%@ Page Title="" Language="C#" MasterPageFile="~/TempMaster.Master" AutoEventWireup="true"
    CodeBehind="Terms.aspx.cs" Inherits="TempLoad.Terms" %>

<%@ MasterType VirtualPath="~/TempMaster.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <fieldset id="termentry" runat="server">
        <legend>Term Administration</legend>
        <telerik:RadGrid runat="server" CellSpacing="0" DataSourceID="TermsDS" GridLines="None"
            AllowAutomaticDeletes="True" AllowAutomaticInserts="True" AllowAutomaticUpdates="True">
            <ClientSettings>
                <Selecting AllowRowSelect="True" />
            </ClientSettings>
            <MasterTableView AutoGenerateColumns="False" DataKeyNames="AvailableTermId" DataSourceID="TermsDS"
                CommandItemDisplay="Top">
                <CommandItemSettings ExportToPdfText="Export to PDF"></CommandItemSettings>
                <RowIndicatorColumn Visible="True" FilterControlAltText="Filter RowIndicator column">
                    <HeaderStyle Width="20px"></HeaderStyle>
                </RowIndicatorColumn>
                <ExpandCollapseColumn Visible="True" FilterControlAltText="Filter ExpandColumn column">
                    <HeaderStyle Width="20px"></HeaderStyle>
                </ExpandCollapseColumn>
                <Columns>
                    <telerik:GridEditCommandColumn UniqueName="EditCommandColumn" ButtonType="LinkButton" >
                        <ItemStyle Width="100px"></ItemStyle>
                    </telerik:GridEditCommandColumn>
                    <telerik:GridBoundColumn DataField="Term" FilterControlAltText="Filter Term column"
                        HeaderText="Term" SortExpression="Term" UniqueName="Term">
                    </telerik:GridBoundColumn>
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
        <asp:SqlDataSource ID="TermsDS" runat="server" ConnectionString="<%$ ConnectionStrings:TempLoanConnectionString %>"
            DeleteCommand="DELETE FROM [AvailableTerms] WHERE [AvailableTermId] = @AvailableTermId"
            InsertCommand="INSERT INTO [AvailableTerms] ([Term], [IsActive]) VALUES (@Term, @IsActive)"
            SelectCommand="SELECT * FROM [AvailableTerms]" UpdateCommand="UPDATE [AvailableTerms] SET [Term] = @Term, [IsActive] = @IsActive WHERE [AvailableTermId] = @AvailableTermId">
            <DeleteParameters>
                <asp:Parameter Name="AvailableTermId" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Term" Type="String" />
                <asp:Parameter Name="IsActive" Type="Boolean" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="Term" Type="String" />
                <asp:Parameter Name="IsActive" Type="Boolean" />
                <asp:Parameter Name="AvailableTermId" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
    </fieldset>
</asp:Content>
