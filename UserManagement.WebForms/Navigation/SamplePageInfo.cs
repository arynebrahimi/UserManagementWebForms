namespace UserManagement.WebForms.Navigation
{
    public static class SamplePageInfo
    {
        private const string BaseUrl = "~/";

        public static readonly PageInfoModel EditUser =
            new PageInfoModel(
                "Edit User",
                BaseUrl + "EditUser.aspx?id={0}",
                "Edit the selected user.");
    }
}
