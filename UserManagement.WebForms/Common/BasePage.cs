using System;
using System.Web.UI;
using UserManagement.WebForms.Controls;

namespace UserManagement.WebForms.Common
{
    public class BasePage : Page
    {
        private const string ToastMessageKey = "ToastMessage";
        private const string ToastTypeKey = "ToastType";
        protected void ShowToast(string message, string type)
        {
            GetToastControl()?.ShowToast(message, type);
        }

        protected void RedirectWithSuccess(
            string url,
            string message)
        {
            Session[ToastMessageKey] = message;
            Session[ToastTypeKey] = "Success";

            Response.Redirect(ResolveUrl(url), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void RedirectWithError(
            string url,
            string message)
        {
            Session[ToastMessageKey] = message;
            Session[ToastTypeKey] = "Error";

            Response.Redirect(ResolveUrl(url), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (Response.IsRequestBeingRedirected)
                return;

            string message =
                Session[ToastMessageKey] as string;

            string type =
                Session[ToastTypeKey] as string;

            if (string.IsNullOrWhiteSpace(message))
                return;

            Session.Remove(ToastMessageKey);
            Session.Remove(ToastTypeKey);

            switch (type)
            {
                case "Success":
                    ShowToast(message, "success");
                    break;

                case "Error":
                    ShowToast(message, "error");
                    break;

                case "Warning":
                    ShowToast(message, "warning");
                    break;
            }
        }

        private ToastControl GetToastControl()
        {
            return FindControlRecursive(this, "toastControl")
                as ToastControl;
        }

        private Control FindControlRecursive(
            Control root,
            string id)
        {
            if (root == null)
                return null;

            if (root.ID == id)
                return root;

            foreach (Control child in root.Controls)
            {
                Control result =
                    FindControlRecursive(child, id);

                if (result != null)
                    return result;
            }

            return null;
        }
    }
}
