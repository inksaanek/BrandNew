using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace BusinessLogical
{
    internal class Logic
    {
        public Logic() { }
        public List<Resident> Residents { get; private set; } = new List<Resident>();
        public string ExitMessage { get; private set; }
        public void resetExitMessage() { ExitMessage = ""; }
        public void AddResident(ResidentParams rp)
        {
            Resident resident = new Resident(rp);
            if (resident == null || rp == null)
            {
                ExitMessage = "Ошибка добавления: Null житель";
                return;
            }

            try
            {
                Residents.Add(resident);
                ExitMessage = $"Житель {resident.ResidentParams.FirstName} успешно добавлен";
            }
            catch (Exception ex)
            {
                ExitMessage = $"Ошибка добавления: {ex.Message}";
                return;
            }
        }

        /// <summary>
        /// Удаляет жителя из общего списка и из его комнаты (если есть)
        /// </summary>
        public void RemoveResident(Resident resident)
        {
            if (resident == null)
            {
                ExitMessage = "Ошибка удаления: Null житель";
                return;
            }
            try
            {
                Residents.Remove(resident);
                ExitMessage = $"Житель {resident.ResidentParams.FirstName} успешно удален";
            }
            catch (Exception ex)
            {
                ExitMessage = $"Ошибка удаления: {ex.Message}";
            }
        }
    }
}
