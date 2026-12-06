using System;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UserManagement.WebForms.Controls
{
    public partial class TextBoxControl : UserControl
    {
        public bool TrimValue { get; set; } = true;

        public bool IsRequired { get; set; }

        public string ValidationExpression { get; set; }

        public string RequiredErrorMessage { get; set; } = "Required";

        public string InvalidErrorMessage { get; set; } = "Invalid format";

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            valueValidator.Enabled =
                IsRequired ||
                !string.IsNullOrWhiteSpace(ValidationExpression);
        }

        protected void valueValidator_ServerValidate(
            object source,
            ServerValidateEventArgs args)
        {
            string value = (args.Value ?? string.Empty).Trim();

            if (IsRequired && string.IsNullOrWhiteSpace(value))
            {
                valueValidator.ErrorMessage = RequiredErrorMessage;
                args.IsValid = false;
                return;
            }

            if (!string.IsNullOrWhiteSpace(value) &&
                !string.IsNullOrWhiteSpace(ValidationExpression) &&
                !Regex.IsMatch(value, ValidationExpression))
            {
                valueValidator.ErrorMessage = InvalidErrorMessage;
                args.IsValid = false;
                return;
            }

            args.IsValid = true;
        }

        public string GetValue()
        {
            string value = txtValue.Text;

            return TrimValue ? value.Trim() : value;
        }

        public void SetValue(string value)
        {
            txtValue.Text = value ?? string.Empty;
        }
    }
}
