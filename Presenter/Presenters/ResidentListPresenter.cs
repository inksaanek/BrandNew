using BusinessLogical;
using Model;
using Presenter.IViews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    public class ResidentListPresenter
    {
        private readonly IResidentListForm<Resident> _view;
        private readonly Logic _logic;

        public ResidentListPresenter(IResidentListForm<Resident> view, Logic logic)
        {
            _view = view;
            _logic = logic;

            _view.FormLoad += OnFormLoad;
            _view.BackClicked += OnBackClicked;
            _view.AddClicked += OnAddClicked;
            _view.DeleteClicked += OnDeleteClicked;
        }

        private void OnFormLoad(object sender, EventArgs e) { }
        private void OnBackClicked(object sender, EventArgs e) { }
        private void OnAddClicked(object sender, EventArgs e) { }
        private void OnDeleteClicked(object sender, EventArgs e) { }
    }
}
