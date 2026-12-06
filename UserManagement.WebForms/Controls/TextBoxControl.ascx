<%@ Control Language="C#" AutoEventWireup="true"
    CodeBehind="TextBoxControl.ascx.cs"
    Inherits="UserManagement.WebForms.Controls.TextBoxControl" %>

<asp:TextBox ID="txtValue" runat="server" />

<asp:CustomValidator
    ID="valueValidator"
    runat="server"
    ControlToValidate="txtValue"
    OnServerValidate="valueValidator_ServerValidate"
    ValidateEmptyText="true"
    Display="Dynamic"
    ForeColor="Red" />
