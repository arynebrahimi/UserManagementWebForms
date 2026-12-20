namespace UserManagement.WebForms.Navigation
{
    public static class PageInfo
    {
        private const string BaseUrl = "~/";

        public static readonly PageInfoModel Home =
            new PageInfoModel("Home", BaseUrl + "Home.aspx", "Application home page.");

        public static readonly PageInfoModel Login =
            new PageInfoModel("Login", BaseUrl + "Login.aspx", "Sign in to your account.");

        public static readonly PageInfoModel Register =
            new PageInfoModel("Register", BaseUrl + "Register.aspx", "Create a new account.");

        public static readonly PageInfoModel Dashboard =
            new PageInfoModel("Dashboard", BaseUrl + "Dashboard.aspx", "User dashboard.");

        public static readonly PageInfoModel Users =
            new PageInfoModel("Users", BaseUrl + "Users.aspx", "Manage users.");

        public static readonly PageInfoModel Logs =
            new PageInfoModel("Logs", BaseUrl + "Logs.aspx", "View system logs.");

        public static readonly PageInfoModel Profile =
            new PageInfoModel("Profile", BaseUrl + "Profile.aspx", "Manage your profile.");

        public static readonly PageInfoModel About =
            new PageInfoModel("About", BaseUrl + "About.aspx", "About this application.");

        public static readonly PageInfoModel Contact =
            new PageInfoModel("Contact", BaseUrl + "Contact.aspx", "Contact information.");

        public static readonly PageInfoModel Error =
            new PageInfoModel("Error", BaseUrl + "ErrorPage.aspx", "Application error page.");
    }
}
