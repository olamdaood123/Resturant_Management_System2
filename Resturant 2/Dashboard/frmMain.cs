using Resturant_2.Dashboard;
using Resturant_2.Dashboard.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resturant_2
{
    public partial class frmMain : Form
    {
        private clsViewBuilder _ViewBuilder;
        public frmMain()
        {
            InitializeComponent();
            _ViewBuilder=new clsViewBuilder(pnlWorkSpace);
            LoadWorkSpace(ctrlSidbarDashboard);
        }
        public static void ClearWorkSpace<T>(T container) where T:Control
        {
            container.Controls.Clear();
        }
      
        public void LoadWorkSpace(ctrlSidbarItem item)
        {
            ClearWorkSpace(pnlWorkSpace);
            
            switch(item.AppSection)
            {
                case clsAppData.enAppSection.Dashboard:
                    {
                       _ViewBuilder.BuildDashBoardView();
                        break;
                    }
                case clsAppData.enAppSection.Pos:
                    {
                        _ViewBuilder.BuildPosView();
                        break;
                    }
                case clsAppData.enAppSection.Order:
                    {
                        _ViewBuilder.BuildOrdersView();
                        break;
                    }
                case clsAppData.enAppSection.ShifeAndCash:
                    {
                        _ViewBuilder.BuildShifAndCachView();
                        break;
                    }
                case clsAppData.enAppSection.Kitchen:
                    {
                        _ViewBuilder.BuildKitchenView();
                        break;
                    }
                case clsAppData.enAppSection.Table:
                    {
                        _ViewBuilder.BuildTablesView();
                        break;
                    }
                case clsAppData.enAppSection.Inquiries:
                    {
                        _ViewBuilder.BuildInqirisesView();
                        break;
                    }
                case clsAppData.enAppSection.Menu:
                    {
                        _ViewBuilder.BuildMenuView();
                        break;
                    }
                case clsAppData.enAppSection.MenuCategories:
                    {
                        _ViewBuilder.BuildMenuCategoriesView();
                        break;
                    }
                case clsAppData.enAppSection.Addons:
                    {
                        _ViewBuilder.BuildAddonsView();
                        break;
                    }
                case clsAppData.enAppSection.Inventory:
                    {
                        _ViewBuilder.BuildInventoryView();
                        break;
                    }
                case clsAppData.enAppSection.Purchases:
                    {
                        _ViewBuilder.BuildPurchasesView();
                        break;
                    }

                case clsAppData.enAppSection.Customers:
                    {
                        _ViewBuilder.BuildCustomersView();
                        break;
                    }

                case clsAppData.enAppSection.Suppliers:
                    {
                        _ViewBuilder.BuildSuppliersView();
                        break;
                    }

                case clsAppData.enAppSection.Expenses:
                    {
                        _ViewBuilder.BuildExpensesView();
                        break;
                    }
                case clsAppData.enAppSection.Assets:
                    {
                        _ViewBuilder.BuildAssetsView();
                        break;
                    }
                case clsAppData.enAppSection.Users:
                    {
                        _ViewBuilder.BuildUsersView();
                        break;
                    }
                case clsAppData.enAppSection.Settings:
                    {
                        _ViewBuilder.BuildSettingsView();
                        break;
                    }
                case clsAppData.enAppSection.Shortcuts:
                    {
                        _ViewBuilder.BuildShortcutsView();
                        break;
                    }




















            }
        }

        private void Clickontrol(object sender, EventArgs e)
        {
            ctrlSidbarItem item = sender as ctrlSidbarItem;
            if (item!=null)
            {
                LoadWorkSpace(item);
            }
         
        
        }

        private void ctrlSidbarItem1_Click(object sender, EventArgs e)
        {
            Clickontrol(sender, e);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            _ViewBuilder.BuildDashBoardView();
        }
    }
    }

