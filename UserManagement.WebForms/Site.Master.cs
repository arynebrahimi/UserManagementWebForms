using System;
using System.Web.UI;
using UserManagement.WebForms.Navigation;

namespace UserManagement.WebForms
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lnkBrandHome.HRef = ResolveUrl(PageInfo.Home.Url);
            lnkHome.HRef = ResolveUrl(PageInfo.Home.Url);
            lnkAbout.HRef = ResolveUrl(PageInfo.About.Url);
            lnkContact.HRef = ResolveUrl(PageInfo.Contact.Url);
        }
    }
}