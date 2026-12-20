namespace UserManagement.WebForms.Navigation
{
    public static class PageInfo
    {
        private const string BaseUrl = "~/";

        public static readonly PageInfoModel Home =
            new PageInfoModel(Glossary.Home, BaseUrl + "Home.aspx");

        public static readonly PageInfoModel Login =
            new PageInfoModel(Glossary.Login, BaseUrl + "Login.aspx");

        public static readonly PageInfoModel Register =
            new PageInfoModel(Glossary.Register, BaseUrl + "Register.aspx");

        public static readonly PageInfoModel Dashboard =
            new PageInfoModel(Glossary.Dashboard, BaseUrl + "Dashboard.aspx");

        public static readonly PageInfoModel Users =
            new PageInfoModel(Glossary.Users, BaseUrl + "Users.aspx");

        public static readonly PageInfoModel Logs =
            new PageInfoModel(Glossary.Logs, BaseUrl + "Logs.aspx");

        public static readonly PageInfoModel Profile =
            new PageInfoModel(Glossary.Profile, BaseUrl + "Profile.aspx");

        public static readonly PageInfoModel About =
            new PageInfoModel(Glossary.About, BaseUrl + "About.aspx");

        public static readonly PageInfoModel Contact =
            new PageInfoModel(Glossary.Contact, BaseUrl + "Contact.aspx");

        public static readonly PageInfoModel Error =
            new PageInfoModel(Glossary.Error, BaseUrl + "ErrorPage.aspx");
    }
}
