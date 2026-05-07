using Castle.MicroKernel.Registration;
using Castle.MicroKernel.Resolvers.SpecializedResolvers;
using Castle.Windsor;
using Homework.Logging;

namespace Homework
{
    internal static class Program
    {
        private static IWindsorContainer _container;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            _container = new WindsorContainer();

            _container.Kernel.Resolver.AddSubResolver(new CollectionResolver(_container.Kernel, true));

            _container.Install(new WindsorConfig());

            Application.Run(_container.Resolve<Main>());

            _container.Dispose();
        }
    }
}