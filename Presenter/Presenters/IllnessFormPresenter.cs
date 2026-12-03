using BusinessLogical;
using Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presenter
{
    /// <summary>
    /// Презентер формы больных
    /// </summary>
    public class IllnessFormPresenter
    {
        private readonly IIllnessForm<Resident> _view;
        private readonly ILogic _logic;
        private readonly IModel<Resident> _model;

        public IllnessFormPresenter(IIllnessForm<Resident> view, ILogic logic)
        {
            _view = view;
            _logic = logic;
            _model = logic as IModel<Resident>;

            // ВАЖНО: Мы убрали подписку на _model.DataChanged, чтобы таблица не сбрасывалась при изменении базы

            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.SearchClicked += OnSearchClicked;
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            // При открытии формы очищаем таблицу
            _view.RedrawForm(new List<ResidentEventArgs>());
        }

        private void OnBackClicked(object sender, EventArgs e) => _view.CloseForm();

        private void OnSearchClicked(object sender, EventArgs e)
        {
            string selectedIllness = _view.SelectedIllness;
            if (string.IsNullOrEmpty(selectedIllness))
            {
                _view.ShowMessage("Выберите болезнь");
                return;
            }

            // Ищем больных только по нажатию кнопки
            List<Resident> sick = _logic.GetIllResidents(selectedIllness);
            List<ResidentEventArgs> sickDto = sick.Select(s => s.ToResidentEventArgs()).ToList();

            if (sickDto.Count == 0)
            {
                _view.ShowMessage("Больных с такой болезнью не найдено");
            }

            _view.RedrawForm(sickDto);
        }
    }
}