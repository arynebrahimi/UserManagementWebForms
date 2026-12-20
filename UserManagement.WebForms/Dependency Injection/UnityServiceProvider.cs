using System;
using System.Web.UI;
using Unity;

namespace UserManagement.WebForms.DependencyInjection
{
    public class UnityServiceProvider : IServiceProvider
    {
        private readonly IUnityContainer _container;

        public UnityServiceProvider(IUnityContainer container)
        {
            _container = container ??
                throw new ArgumentNullException(nameof(container));
        }

        public object GetService(Type serviceType)
        {
            if (serviceType == null)
                return null;

            // WebForms Page Property Injection
            if (typeof(Page).IsAssignableFrom(serviceType))
            {
                var page = Activator.CreateInstance(serviceType);

                return _container.BuildUp(serviceType, page);
            }

            return _container.Resolve(serviceType);
        }
    }
}
