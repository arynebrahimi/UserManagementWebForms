namespace UserManagement.WebForms.Navigation
{
    public class PageInfoModel
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public string Description { get; set; }

        public PageInfoModel() { }

        public PageInfoModel(string url)
        {
            Url = url;
        }

        public PageInfoModel(string title, string url, string description = null)
        {
            Title = title;
            Url = url;
            Description = description;
        }

        public PageInfoModel Format(params object[] args)
        {
            return new PageInfoModel(Title, string.Format(Url, args), Description);
        }

        public static implicit operator string(PageInfoModel page)
        {
            return page?.Url ?? "";
        }

        public override string ToString()
        {
            return Url ?? "";
        }
    }
}