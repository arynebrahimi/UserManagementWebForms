<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Users.aspx.cs"
    Inherits="UserManagement.WebForms.Users" %>

<%@ Import Namespace="UserManagement.WebForms.Navigation" %>

<%@ Register Src="~/Controls/ToastControl.ascx"
    TagPrefix="uc"
    TagName="ToastControl" %>

<%@ Register Src="~/Controls/TextBoxControl.ascx"
    TagPrefix="uc"
    TagName="TextBoxControl" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Users</title>
    <link href="Content/Site.css" rel="stylesheet" />
</head>

<body class="users-page">
    <form id="form1" runat="server">
        <uc:ToastControl
            ID="toastControl"
            runat="server" />

        <h2>Users List</h2>

        <asp:Button ID="btnLogout" runat="server"
            Text="Logout"
            OnClick="btnLogout_Click" />

        <asp:HyperLink ID="lnkCreate" runat="server"
            Text="Add New User" />
        <asp:HyperLink
            ID="lnkLogs"
            runat="server"
            Text="System Logs"
            Visible="false" />

        <br />
        <br />

        <uc:TextBoxControl
            ID="txtSearch"
            runat="server" />

        <asp:Button ID="btnSearch" runat="server"
            Text="Search"
            OnClick="btnSearch_Click" />

        <asp:Button ID="btnShowAll" runat="server"
            Text="Show All"
            OnClick="btnShowAll_Click" />

        <br />
        <asp:Label ID="lblMessage" runat="server"
            ForeColor="Red" />
        <br />
        <br />

        <asp:GridView ID="gvUsers" runat="server"
            CssClass="users-table"
            AutoGenerateColumns="False"
            DataKeyNames="Id"
            AllowPaging="True"
            AllowCustomPaging="True"
            PageSize="10"
            OnPageIndexChanging="gvUsers_PageIndexChanging"
            OnRowCommand="gvUsers_RowCommand">

            <Columns>

                <asp:BoundField
                    DataField="UserName"
                    HeaderText="Username" />

                <asp:TemplateField HeaderText="Full Name">
                    <ItemTemplate>
                        <%# Eval("Person.FullName") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Email">
                    <ItemTemplate>
                        <%# Eval("Person.Email") %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField
                    DataField="Role"
                    HeaderText="Role" />

                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>

                        <asp:HyperLink
                            runat="server"
                            Text="Edit"
                            NavigateUrl='<%# SamplePageInfo.EditUser.Format(Eval("Id")).Url %>' />

                        &nbsp;

                       

                        <asp:LinkButton runat="server"
                            Text="Delete"
                            CommandName="DeleteUser"
                            CommandArgument='<%# Eval("Id") %>'
                            OnClientClick="return confirm('Delete this user?');" />

                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Registration Date">
                    <ItemTemplate>
                        <%# GetPersianDate(Eval("CreatedAt")) %>
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>

        </asp:GridView>

    </form>
</body>
</html>
