using System;
using System.Web.UI;
using Unity;
using UserManagement.WebForms.Controls;

namespace UserManagement.WebForms.Common
{
    public class BasePage : Page
    {
        private const string ToastMessageKey = "ToastMessage";
        private const string ToastTypeKey = "ToastType";

        [Dependency]
        public ErrorHandler ErrorHandler { get; set; }

        protected bool Execute(
            ApplicationOperation operation,
            string successMessage = null)
        {
            bool succeeded = ErrorHandler.Execute(operation);

            if (succeeded)
            {
                if (!string.IsNullOrWhiteSpace(successMessage))
                    ShowSuccess(successMessage);
            }
            else
            {
                ShowError("An unexpected error occurred.");
            }

            return succeeded;
        }
        protected override void OnLoad(EventArgs e)
        {
            GetToastControl()?.Hide();

            base.OnLoad(e);
        }

        protected void ShowSuccess(string message)
        {
            GetToastControl()?.ShowSuccess(message);
        }

        protected void ShowError(string message)
        {
            GetToastControl()?.ShowError(message);
        }

        protected void ShowWarning(string message)
        {
            GetToastControl()?.ShowWarning(message);
        }

        protected void RedirectWithSuccess(
            string url,
            string message)
        {
            Session[ToastMessageKey] = message;
            Session[ToastTypeKey] = "Success";

            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void RedirectWithError(
            string url,
            string message)
        {
            Session[ToastMessageKey] = message;
            Session[ToastTypeKey] = "Error";

            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }


        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (Response.IsRequestBeingRedirected)
                return;

            string message = Session[ToastMessageKey] as string;
            string type = Session[ToastTypeKey] as string;

            if (string.IsNullOrWhiteSpace(message))
                return;

            Session.Remove(ToastMessageKey);
            Session.Remove(ToastTypeKey);

            switch (type)
            {
                case "Success":
                    ShowSuccess(message);
                    break;

                case "Error":
                    ShowError(message);
                    break;

                case "Warning":
                    ShowWarning(message);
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
                Control result = FindControlRecursive(child, id);

                if (result != null)
                    return result;
            }

            return null;
        }
    }
}
