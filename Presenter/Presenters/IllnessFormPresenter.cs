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

            _model.DataChanged += OnDataChanged;
            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.SearchClicked += OnSearchClicked;
        }

        private void OnDataChanged(IEnumerable<Resident> data)
        {
            _view.RedrawForm(data.Select(r => r.ToResidentEventArgs()).ToList());
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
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
            List<Resident> sick = _logic.GetIllResidents(selectedIllness);
            List<ResidentEventArgs> sickDto = sick.Select(s => s.ToResidentEventArgs()).ToList();
            if (sickDto.Count == 0)
            {
                _view.ShowMessage("Нарушителей не найдено");
            }
            _view.RedrawForm(sickDto);
        }
    }
}