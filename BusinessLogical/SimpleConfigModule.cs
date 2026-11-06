using DataAccessLayer;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
namespace BusinessLogical
{
    /// <summary>
    /// Конфигурация зависимостей через модуль Ninject
    /// </summary>
    public class SimpleConfigModule : Ninject.Modules.NinjectModule
    {
        public override void Load()
        {
            Bind<IRepository<Resident>>().To<EntityRepository>().InSingletonScope();

            Bind<IResidentService>().To<ResidentService>().InSingletonScope();
            Bind<IHealthService>().To<HealthService>().InSingletonScope();
            Bind<IWarningService>().To<WarningService>().InSingletonScope();
            Bind<IPaymentService>().To<PaymentService>().InSingletonScope();

            Bind<IResidentFacade>().To<Logic>().InSingletonScope();
            Bind<IHealthFacade>().To<Logic>().InSingletonScope();
            Bind<IWarningFacade>().To<Logic>().InSingletonScope();
            Bind<IPaymentFacade>().To<Logic>().InSingletonScope();
        }
    }
}
