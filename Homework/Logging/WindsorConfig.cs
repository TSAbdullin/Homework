using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using Homework.Interfaces;
using Homework.Services;
using System;

namespace Homework.Logging
{
    internal class WindsorConfig : IWindsorInstaller
    {
        /// <summary>
        /// Выполняет регистрацию зависимостей
        /// </summary>
        public void Install(IWindsorContainer container, IConfigurationStore store)
        {
            container.Register(
                Component.For<ILoggerService>()
                    .ImplementedBy<NLogUILogger>()
                    .LifestyleSingleton(),

                Component.For<INotificationService>()
                    .ImplementedBy<EmailService>()
                    .Named("emailService")
                    .LifestyleTransient(),

                Component.For<INotificationService>()
                    .ImplementedBy<SmsService>()
                    .Named("smsService")
                    .LifestyleTransient(),

                Component.For<INotificationService>()
                    .ImplementedBy<PushNotificationService>()
                    .Named("pushNotificationService")
                    .LifestyleTransient(),

                Component.For<Main>()
                    .LifestyleTransient()
            );
        }
    }
}