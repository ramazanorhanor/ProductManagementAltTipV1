using Autofac;
using Autofac.Integration.Mvc;
using System.Reflection;
using System.Web.Mvc;
using ProductManagement.Models;
using ProductManagement.Repositories;
using ProductManagement.Services;

namespace ProductManagement.App_Start
{
    public class AutofacConfig
    {
        public static void RegisterDependencies()
        {
            var builder = new ContainerBuilder();

            // MVC Controllers'ları kaydet
            builder.RegisterControllers(Assembly.GetExecutingAssembly());

            // DbContext - InstancePerRequest (Her istekte yeni instance)
            builder.RegisterType<NorthwindDbContext>()
                   .AsSelf()
                   .InstancePerRequest();

            // UnitOfWork - InstancePerRequest
            builder.RegisterType<UnitOfWork>()
                   .As<IUnitOfWork>()
                   .InstancePerRequest();

            // Repositories - InstancePerRequest
            builder.RegisterGeneric(typeof(Repository<>))
                   .As(typeof(IRepository<>))
                   .InstancePerRequest();

            // Services - InstancePerRequest
            builder.RegisterType<ProductService>()
                   .As<IProductService>()
                   .InstancePerRequest();

            builder.RegisterType<OrderService>()
                   .As<IOrderService>()
                   .InstancePerRequest();

            // Container oluştur
            var container = builder.Build();

            // MVC Dependency Resolver olarak Autofac'i ayarla
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
        }
    }
}