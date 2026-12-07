using BusinessLayer;
using Resturant_2.Dashboard.BuildView;
using Resturant_2.Dashboard.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using Resturant_2.Dashboard.Controls;

namespace Resturant_2.Dashboard.BuildView
{
    public partial class ctrlDashboardView : UserControl
    {
        private Dictionary<ctrlStatCard, Func<string>> _CardLoaders;
        private void _InitializeCardLoader()
        {
            if (_CardLoaders == null)
            {
               
                _CardLoaders=new Dictionary<ctrlStatCard, Func<string>>();
                _CardLoaders.Add(ctrlCardActiveOrder,()=>clsOrders.GetActiveOrderCount().ToString());
            }
        }
        private void _RefreshDashboard()
        {
            if (_CardLoaders == null)
            {
                return;
            } 
           
            foreach(var item in _CardLoaders)
                {
                    item.Key.ValueText = item.Value.Invoke();
                }
            
        }
      




        private void StatCard_ItemSelected(object sender,clsStatCardSelectedEventArgs e)
        {
         switch(e.AppSection)
            {
                case clsAppData.enDashboardSection.ActiveOrder:
                    {
                        using (frmActiveOrderScreen frm = new frmActiveOrderScreen())
                        {
                            frm.ShowDialog();
                        }
                        break;
                    }
                case clsAppData.enDashboardSection.Table:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.UnPaidOrders:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.CustomerCredit:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.MenuItem:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.CustomerAndSuppliers:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.TodaySalary:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.TodayOperatingExpenses:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.TodayPackagingAndServing:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.TodayRawMatierialPuchases:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.TodayCollections:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                case clsAppData.enDashboardSection.TodayNet:
                    {
                        MessageBox.Show($"Title : {e.TitleText},Selection {e.AppSection}");
                        break;
                    }
                default:break;
            }
            _RefreshDashboard();
        }
        private void _SubscriberToCardEvents()
        {
            ctrlCardActiveOrder.OnItemSelected += StatCard_ItemSelected;
            ctrlCardTable.OnItemSelected += StatCard_ItemSelected;
            ctrlCardUnPaidOrder.OnItemSelected += StatCard_ItemSelected;
            ctrlCustomerCreadit.OnItemSelected += StatCard_ItemSelected;
            ctrlCardMenuItem.OnItemSelected += StatCard_ItemSelected;
            ctrlCardCustomerSuppliers.OnItemSelected += StatCard_ItemSelected;

            ctrlCardTodaySalary.OnItemSelected += StatCard_ItemSelected;
            ctrlCardTodayOperatingExpenses.OnItemSelected += StatCard_ItemSelected;
            ctrlCardTodayPackagingAndServing.OnItemSelected += StatCard_ItemSelected;
            ctrlCardTodayRawMatierialPuchases.OnItemSelected += StatCard_ItemSelected;
            ctrlCArdTodayCollections.OnItemSelected += StatCard_ItemSelected;
            ctrlCardTodayNet.OnItemSelected += StatCard_ItemSelected;

        }
        public ctrlDashboardView()
        {
            InitializeComponent();
            _SubscriberToCardEvents();
            _InitializeCardLoader();
        }

        private void ctrlDashboardView_Load(object sender, EventArgs e)
        {
            _RefreshDashboard();
        }

        private void ctrlCardActiveOrder_Load(object sender, EventArgs e)
        {

        }
    }
}
