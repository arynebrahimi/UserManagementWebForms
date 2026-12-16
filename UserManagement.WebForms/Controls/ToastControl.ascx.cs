using System;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace UserManagement.WebForms.Controls
{
    public partial class ToastControl : UserControl
    {
        public void ShowToast(string message, string type)
        {
            type = (type ?? string.Empty).ToLowerInvariant();

            if (type != "success" &&
                type != "error" &&
                type != "warning")
            {
                throw new ArgumentException(
                    "Invalid toast type.", nameof(type));
            }

            var serializer = new JavaScriptSerializer();

            string safeMessage = serializer.Serialize(
                message ?? string.Empty);

            string safeType = serializer.Serialize(type);

            string script = string.Format(
                "showToast({0}, {1});",
                safeMessage,
                safeType);

            Page.ClientScript.RegisterStartupScript(
                GetType(),
                "Toast_" + Guid.NewGuid().ToString("N"),
                script,
                true);
        }
    }
}