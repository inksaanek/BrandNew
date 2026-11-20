using DataAccessLayer;
using Model;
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

            Bind<ILogic>().To<Logic>().InSingletonScope();
        }
    }
}
