using Model;

namespace BusinessLogical
{
    /// <summary>
    /// Стратегия обновления баланса
    /// </summary>
    public class BalanceUpdater : IResidentUpdater
    {
        public string Update(Resident resident, object value)
        {
            int newBalance = (int)value;
            string message = $"Успешно изменен баланс {resident.ResidentParams.FirstName} на {newBalance}";
            resident.ResidentParams.Balance = newBalance;
            return message;
        }
    }
}