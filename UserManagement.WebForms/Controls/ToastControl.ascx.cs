using System.Web.UI;

namespace UserManagement.WebForms.Controls
{
    public partial class ToastControl : UserControl
    {
        public void ShowSuccess(string message)
        {
            Show("Success", message, "success", "&#10003;");
        }

        public void ShowError(string message)
        {
            Show("Error", message, "error", "&#10006;");
        }

        public void ShowWarning(string message)
        {
            Show("Warning", message, "warning", "&#9888;");
        }
        public void Hide()
        {
            pnlToast.Visible = false;
        }

        private void Show(
            string title,
            string message,
            string type,
            string icon)
        {
            pnlToast.Visible = true;

            pnlToast.CssClass = "toast-message toast-" + type;

            lblTitle.Text = title;

            lblMessage.Text = Server.HtmlEncode(message);

            litIcon.Text = icon;

            string script = $@"
                setTimeout(function() {{
                    var toast = document.getElementById(
                        '{pnlToast.ClientID}');

                    if (toast) {{
                        toast.classList.add('toast-hide');

                        setTimeout(function() {{
                            if (toast.parentNode) {{
                                toast.parentNode.removeChild(toast);
                            }}
                        }}, 300);
                    }}
                }}, 4000);";

            Page.ClientScript.RegisterStartupScript(
                GetType(),
                "Toast_" + pnlToast.ClientID,
                script,
                true);
        }
    }
}
