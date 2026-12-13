<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Logs.aspx.cs"
    Inherits="UserManagement.WebForms.Logs" %>

<%@ Register Src="~/Controls/ToastControl.ascx"
    TagPrefix="uc"
    TagName="ToastControl" %>

<%@ Register Src="~/Controls/TextBoxControl.ascx"
    TagPrefix="uc"
    TagName="TextBoxControl" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>System Logs</title>
    <link href="Content/Site.css" rel="stylesheet" />
</head>

<body class="users-page logs-page">

    <form id="form1" runat="server">
        <uc:ToastControl
    ID="toastControl"
    runat="server" />

        <h2>System Logs</h2>

        <asp:HyperLink runat="server"
            NavigateUrl="Users.aspx"
            Text="Back to Users" />

        <br />
        <br />

        <uc:TextBoxControl
            ID="txtSearch"
            runat="server" />

        <asp:DropDownList
            ID="ddlLevel"
            runat="server">

            <asp:ListItem Text="All Levels" Value="" />
            <asp:ListItem Text="Information" />
            <asp:ListItem Text="Warning" />
            <asp:ListItem Text="Error" />
            <asp:ListItem Text="Critical" />

        </asp:DropDownList>

        <asp:Button
            ID="btnSearch"
            runat="server"
            Text="Search"
            OnClick="btnSearch_Click" />

        <asp:Button
            ID="btnShowAll"
            runat="server"
            Text="Show All"
            OnClick="btnShowAll_Click" />

        <br />
        <br />

        <asp:Label
            ID="lblMessage"
            runat="server"
            ForeColor="Red" />

        <asp:GridView
            ID="gvLogs"
            runat="server"
            CssClass="logs-table"
            AutoGenerateColumns="false"
            AllowPaging="true"
            AllowCustomPaging="true"
            PageSize="10"
            EmptyDataText="No logs found."
            OnPageIndexChanging="gvLogs_PageIndexChanging">

            <Columns>

                <asp:BoundField
                    DataField="Id"
                    HeaderText="ID" />

                <asp:BoundField
                    DataField="Level"
                    HeaderText="Level" />

                <asp:BoundField
                    DataField="Message"
                    HeaderText="Message"
                    HtmlEncode="true" />

                <asp:BoundField
                    DataField="ExceptionType"
                    HeaderText="Exception Type"
                    HtmlEncode="true" />

                <asp:BoundField
                    DataField="Source"
                    HeaderText="Source"
                    HtmlEncode="true" />

                <asp:BoundField
                    DataField="UserName"
                    HeaderText="User"
                    HtmlEncode="true" />

                <asp:TemplateField HeaderText="Date (UTC)">
                    <ItemTemplate>
                        <%#: GetPersianDate(Eval("CreatedAt")) %>
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>

        </asp:GridView>

    </form>

</body>
</html>
