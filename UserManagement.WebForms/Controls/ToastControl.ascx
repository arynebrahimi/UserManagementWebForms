<%@ Control Language="C#"
    AutoEventWireup="true"
    CodeBehind="ToastControl.ascx.cs"
    Inherits="UserManagement.WebForms.Controls.ToastControl" %>

<asp:Panel
    ID="pnlToast"
    runat="server"
    CssClass="toast-message"
    Visible="false">

    <div class="toast-icon">
        <asp:Literal ID="litIcon" runat="server" />
    </div>

    <div class="toast-content">
        <asp:Label
            ID="lblTitle"
            runat="server"
            CssClass="toast-title" />

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="toast-description" />
    </div>

    <button
        type="button"
        class="toast-close"
        aria-label="Close"
        onclick="this.closest('.toast-message').remove();">
        &times;
    </button>

</asp:Panel>
