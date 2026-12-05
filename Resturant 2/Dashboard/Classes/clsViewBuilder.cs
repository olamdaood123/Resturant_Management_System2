using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Resturant_2.Dashboard.BuildView;
namespace Resturant_2
{
    public class clsViewBuilder
    {
        private Panel _pnlWorkSpace;
        public clsViewBuilder(Panel pnlWorkSpace)
        {
            _pnlWorkSpace = pnlWorkSpace;
        }
        public void BuildDashBoardView()
        {
           ctrlDashboardView dashboardView = new ctrlDashboardView();
            dashboardView.Dock= DockStyle.Fill;
            _pnlWorkSpace.Controls.Add(dashboardView);
        }
        public void BuildPosView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildOrdersView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildShifAndCachView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildKitchenView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildTablesView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildInqirisesView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildMenuView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildMenuCategoriesView()
        {
            MessageBox.Show("this Ready To Built");

        }
        public void BuildAddonsView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildInventoryView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildPurchasesView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildCustomersView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildSuppliersView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildExpensesView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildAssetsView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildReportsView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildUsersView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildSettingsView()
        {
            MessageBox.Show("this Ready To Built");
        }
        public void BuildShortcutsView()
        {
            MessageBox.Show("this Ready To Built");
        }

    }
}
