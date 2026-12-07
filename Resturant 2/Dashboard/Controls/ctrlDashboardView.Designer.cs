namespace Resturant_2.Dashboard.BuildView
{
    partial class ctrlDashboardView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlDashboardView));
            this.flpMainContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSuTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.flpGroup1Cards = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHeader2 = new System.Windows.Forms.Panel();
            this.lblSubTitle2 = new System.Windows.Forms.Label();
            this.lblTitle2 = new System.Windows.Forms.Label();
            this.flpGroup2Cards = new System.Windows.Forms.FlowLayoutPanel();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.ctrlCardActiveOrder = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardTable = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardUnPaidOrder = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCustomerCreadit = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardMenuItem = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardCustomerSuppliers = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardTodaySalary = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardTodayOperatingExpenses = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardTodayPackagingAndServing = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardTodayRawMatierialPuchases = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCArdTodayCollections = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlCardTodayNet = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlStatCard2 = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlStatCard3 = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.ctrlStatCard1 = new Resturant_2.Dashboard.Controls.ctrlStatCard();
            this.flpMainContainer.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.flpGroup1Cards.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.flpGroup2Cards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.SuspendLayout();
            // 
            // flpMainContainer
            // 
            this.flpMainContainer.AutoScroll = true;
            this.flpMainContainer.Controls.Add(this.pnlHeader);
            this.flpMainContainer.Controls.Add(this.flpGroup1Cards);
            this.flpMainContainer.Controls.Add(this.pnlHeader2);
            this.flpMainContainer.Controls.Add(this.flpGroup2Cards);
            this.flpMainContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMainContainer.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMainContainer.Location = new System.Drawing.Point(0, 0);
            this.flpMainContainer.Name = "flpMainContainer";
            this.flpMainContainer.Padding = new System.Windows.Forms.Padding(20);
            this.flpMainContainer.Size = new System.Drawing.Size(1137, 773);
            this.flpMainContainer.TabIndex = 0;
            this.flpMainContainer.WrapContents = false;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSuTitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Location = new System.Drawing.Point(1, 20);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1075, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSuTitle
            // 
            this.lblSuTitle.AutoSize = true;
            this.lblSuTitle.Location = new System.Drawing.Point(929, 38);
            this.lblSuTitle.Name = "lblSuTitle";
            this.lblSuTitle.Size = new System.Drawing.Size(56, 17);
            this.lblSuTitle.TabIndex = 1;
            this.lblSuTitle.Text = "SubTitle";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(929, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(45, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Title";
            // 
            // flpGroup1Cards
            // 
            this.flpGroup1Cards.AllowDrop = true;
            this.flpGroup1Cards.AutoScroll = true;
            this.flpGroup1Cards.AutoSize = true;
            this.flpGroup1Cards.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpGroup1Cards.Controls.Add(this.ctrlCardActiveOrder);
            this.flpGroup1Cards.Controls.Add(this.ctrlCardTable);
            this.flpGroup1Cards.Controls.Add(this.ctrlCardUnPaidOrder);
            this.flpGroup1Cards.Controls.Add(this.ctrlCustomerCreadit);
            this.flpGroup1Cards.Controls.Add(this.ctrlCardMenuItem);
            this.flpGroup1Cards.Controls.Add(this.ctrlCardCustomerSuppliers);
            this.flpGroup1Cards.Location = new System.Drawing.Point(38, 100);
            this.flpGroup1Cards.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.flpGroup1Cards.Name = "flpGroup1Cards";
            this.flpGroup1Cards.Size = new System.Drawing.Size(1038, 324);
            this.flpGroup1Cards.TabIndex = 1;
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblSubTitle2);
            this.pnlHeader2.Controls.Add(this.lblTitle2);
            this.pnlHeader2.Location = new System.Drawing.Point(1, 444);
            this.pnlHeader2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.pnlHeader2.Name = "pnlHeader2";
            this.pnlHeader2.Size = new System.Drawing.Size(1075, 65);
            this.pnlHeader2.TabIndex = 2;
            // 
            // lblSubTitle2
            // 
            this.lblSubTitle2.AutoSize = true;
            this.lblSubTitle2.Location = new System.Drawing.Point(929, 38);
            this.lblSubTitle2.Name = "lblSubTitle2";
            this.lblSubTitle2.Size = new System.Drawing.Size(56, 17);
            this.lblSubTitle2.TabIndex = 1;
            this.lblSubTitle2.Text = "SubTitle";
            // 
            // lblTitle2
            // 
            this.lblTitle2.AutoSize = true;
            this.lblTitle2.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle2.Location = new System.Drawing.Point(929, 10);
            this.lblTitle2.Name = "lblTitle2";
            this.lblTitle2.Size = new System.Drawing.Size(45, 19);
            this.lblTitle2.TabIndex = 0;
            this.lblTitle2.Text = "Title";
            // 
            // flpGroup2Cards
            // 
            this.flpGroup2Cards.AllowDrop = true;
            this.flpGroup2Cards.AutoScroll = true;
            this.flpGroup2Cards.AutoSize = true;
            this.flpGroup2Cards.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpGroup2Cards.Controls.Add(this.ctrlCardTodaySalary);
            this.flpGroup2Cards.Controls.Add(this.ctrlCardTodayOperatingExpenses);
            this.flpGroup2Cards.Controls.Add(this.ctrlCardTodayPackagingAndServing);
            this.flpGroup2Cards.Controls.Add(this.ctrlCardTodayRawMatierialPuchases);
            this.flpGroup2Cards.Controls.Add(this.ctrlCArdTodayCollections);
            this.flpGroup2Cards.Controls.Add(this.ctrlCardTodayNet);
            this.flpGroup2Cards.Location = new System.Drawing.Point(35, 527);
            this.flpGroup2Cards.Name = "flpGroup2Cards";
            this.flpGroup2Cards.Size = new System.Drawing.Size(1038, 324);
            this.flpGroup2Cards.TabIndex = 3;
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // ctrlCardActiveOrder
            // 
            this.ctrlCardActiveOrder.AppSection = Resturant_2.clsAppData.enDashboardSection.ActiveOrder;
            this.ctrlCardActiveOrder.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardActiveOrder.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlCardActiveOrder.IconImage")));
            this.ctrlCardActiveOrder.Location = new System.Drawing.Point(787, 10);
            this.ctrlCardActiveOrder.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardActiveOrder.Name = "ctrlCardActiveOrder";
            this.ctrlCardActiveOrder.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardActiveOrder.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardActiveOrder.SubTitleText = "جديد+تحضير+جاهز";
            this.ctrlCardActiveOrder.TabIndex = 0;
            this.ctrlCardActiveOrder.TitleText = "طلبات نشطه";
            this.ctrlCardActiveOrder.ValueText = "1";
            this.ctrlCardActiveOrder.Load += new System.EventHandler(this.ctrlCardActiveOrder_Load);
            // 
            // ctrlCardTable
            // 
            this.ctrlCardTable.AppSection = Resturant_2.clsAppData.enDashboardSection.Table;
            this.ctrlCardTable.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardTable.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlCardTable.IconImage")));
            this.ctrlCardTable.Location = new System.Drawing.Point(528, 10);
            this.ctrlCardTable.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardTable.Name = "ctrlCardTable";
            this.ctrlCardTable.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardTable.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardTable.SubTitleText = "فاضيه او مشغوله";
            this.ctrlCardTable.TabIndex = 1;
            this.ctrlCardTable.TitleText = "الطاولات";
            this.ctrlCardTable.ValueText = "1";
            // 
            // ctrlCardUnPaidOrder
            // 
            this.ctrlCardUnPaidOrder.AppSection = Resturant_2.clsAppData.enDashboardSection.UnPaidOrders;
            this.ctrlCardUnPaidOrder.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardUnPaidOrder.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlCardUnPaidOrder.IconImage")));
            this.ctrlCardUnPaidOrder.Location = new System.Drawing.Point(269, 10);
            this.ctrlCardUnPaidOrder.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardUnPaidOrder.Name = "ctrlCardUnPaidOrder";
            this.ctrlCardUnPaidOrder.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardUnPaidOrder.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardUnPaidOrder.SubTitleText = "في المطبخ او اتسلمت";
            this.ctrlCardUnPaidOrder.TabIndex = 2;
            this.ctrlCardUnPaidOrder.TitleText = "طلبات غير مدفوعه";
            this.ctrlCardUnPaidOrder.ValueText = "1";
            // 
            // ctrlCustomerCreadit
            // 
            this.ctrlCustomerCreadit.AppSection = Resturant_2.clsAppData.enDashboardSection.CustomerCredit;
            this.ctrlCustomerCreadit.BackColor = System.Drawing.Color.Snow;
            this.ctrlCustomerCreadit.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlCustomerCreadit.IconImage")));
            this.ctrlCustomerCreadit.Location = new System.Drawing.Point(10, 10);
            this.ctrlCustomerCreadit.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCustomerCreadit.Name = "ctrlCustomerCreadit";
            this.ctrlCustomerCreadit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCustomerCreadit.Size = new System.Drawing.Size(239, 141);
            this.ctrlCustomerCreadit.SubTitleText = "طلبات اتسلمت وما اندفعت";
            this.ctrlCustomerCreadit.TabIndex = 3;
            this.ctrlCustomerCreadit.TitleText = "عل العملاء(أجل)";
            this.ctrlCustomerCreadit.ValueText = "1";
            // 
            // ctrlCardMenuItem
            // 
            this.ctrlCardMenuItem.AppSection = Resturant_2.clsAppData.enDashboardSection.MenuItem;
            this.ctrlCardMenuItem.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardMenuItem.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlCardMenuItem.IconImage")));
            this.ctrlCardMenuItem.Location = new System.Drawing.Point(787, 171);
            this.ctrlCardMenuItem.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardMenuItem.Name = "ctrlCardMenuItem";
            this.ctrlCardMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardMenuItem.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardMenuItem.SubTitleText = "فارغ او حسب الحاجه";
            this.ctrlCardMenuItem.TabIndex = 4;
            this.ctrlCardMenuItem.TitleText = "المنيو";
            this.ctrlCardMenuItem.ValueText = "1";
            // 
            // ctrlCardCustomerSuppliers
            // 
            this.ctrlCardCustomerSuppliers.AppSection = Resturant_2.clsAppData.enDashboardSection.CustomerAndSuppliers;
            this.ctrlCardCustomerSuppliers.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardCustomerSuppliers.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlCardCustomerSuppliers.IconImage")));
            this.ctrlCardCustomerSuppliers.Location = new System.Drawing.Point(528, 171);
            this.ctrlCardCustomerSuppliers.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardCustomerSuppliers.Name = "ctrlCardCustomerSuppliers";
            this.ctrlCardCustomerSuppliers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardCustomerSuppliers.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardCustomerSuppliers.SubTitleText = "فارغ";
            this.ctrlCardCustomerSuppliers.TabIndex = 5;
            this.ctrlCardCustomerSuppliers.TitleText = "العملاء و الموردين";
            this.ctrlCardCustomerSuppliers.ValueText = "1";
            // 
            // ctrlCardTodaySalary
            // 
            this.ctrlCardTodaySalary.AppSection = Resturant_2.clsAppData.enDashboardSection.TodaySalary;
            this.ctrlCardTodaySalary.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardTodaySalary.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlCardTodaySalary.IconImage")));
            this.ctrlCardTodaySalary.Location = new System.Drawing.Point(787, 10);
            this.ctrlCardTodaySalary.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardTodaySalary.Name = "ctrlCardTodaySalary";
            this.ctrlCardTodaySalary.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardTodaySalary.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardTodaySalary.SubTitleText = "طلب +قسم";
            this.ctrlCardTodaySalary.TabIndex = 1;
            this.ctrlCardTodaySalary.TitleText = "مبيعات اليوم";
            this.ctrlCardTodaySalary.ValueText = "1";
            // 
            // ctrlCardTodayOperatingExpenses
            // 
            this.ctrlCardTodayOperatingExpenses.AppSection = Resturant_2.clsAppData.enDashboardSection.TodayOperatingExpenses;
            this.ctrlCardTodayOperatingExpenses.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardTodayOperatingExpenses.IconImage = null;
            this.ctrlCardTodayOperatingExpenses.Location = new System.Drawing.Point(528, 10);
            this.ctrlCardTodayOperatingExpenses.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardTodayOperatingExpenses.Name = "ctrlCardTodayOperatingExpenses";
            this.ctrlCardTodayOperatingExpenses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardTodayOperatingExpenses.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardTodayOperatingExpenses.SubTitleText = "عامه + تغليف";
            this.ctrlCardTodayOperatingExpenses.TabIndex = 2;
            this.ctrlCardTodayOperatingExpenses.TitleText = "مصروفات تشغيل اليوم";
            this.ctrlCardTodayOperatingExpenses.ValueText = "1";
            // 
            // ctrlCardTodayPackagingAndServing
            // 
            this.ctrlCardTodayPackagingAndServing.AppSection = Resturant_2.clsAppData.enDashboardSection.TodayPackagingAndServing;
            this.ctrlCardTodayPackagingAndServing.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardTodayPackagingAndServing.IconImage = null;
            this.ctrlCardTodayPackagingAndServing.Location = new System.Drawing.Point(269, 10);
            this.ctrlCardTodayPackagingAndServing.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardTodayPackagingAndServing.Name = "ctrlCardTodayPackagingAndServing";
            this.ctrlCardTodayPackagingAndServing.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardTodayPackagingAndServing.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardTodayPackagingAndServing.SubTitleText = "";
            this.ctrlCardTodayPackagingAndServing.TabIndex = 3;
            this.ctrlCardTodayPackagingAndServing.TitleText = "تغليف وتقديم اليوم";
            this.ctrlCardTodayPackagingAndServing.ValueText = "1";
            // 
            // ctrlCardTodayRawMatierialPuchases
            // 
            this.ctrlCardTodayRawMatierialPuchases.AppSection = Resturant_2.clsAppData.enDashboardSection.TodayRawMatierialPuchases;
            this.ctrlCardTodayRawMatierialPuchases.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardTodayRawMatierialPuchases.IconImage = null;
            this.ctrlCardTodayRawMatierialPuchases.Location = new System.Drawing.Point(10, 10);
            this.ctrlCardTodayRawMatierialPuchases.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardTodayRawMatierialPuchases.Name = "ctrlCardTodayRawMatierialPuchases";
            this.ctrlCardTodayRawMatierialPuchases.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardTodayRawMatierialPuchases.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardTodayRawMatierialPuchases.SubTitleText = "جديد+تحضير+جاهز";
            this.ctrlCardTodayRawMatierialPuchases.TabIndex = 4;
            this.ctrlCardTodayRawMatierialPuchases.TitleText = "خامات اليوم";
            this.ctrlCardTodayRawMatierialPuchases.ValueText = "1";
            // 
            // ctrlCArdTodayCollections
            // 
            this.ctrlCArdTodayCollections.AppSection = Resturant_2.clsAppData.enDashboardSection.TodayCollections;
            this.ctrlCArdTodayCollections.BackColor = System.Drawing.Color.Snow;
            this.ctrlCArdTodayCollections.IconImage = null;
            this.ctrlCArdTodayCollections.Location = new System.Drawing.Point(787, 171);
            this.ctrlCArdTodayCollections.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCArdTodayCollections.Name = "ctrlCArdTodayCollections";
            this.ctrlCArdTodayCollections.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCArdTodayCollections.Size = new System.Drawing.Size(239, 141);
            this.ctrlCArdTodayCollections.SubTitleText = "جديد+تحضير+جاهز";
            this.ctrlCArdTodayCollections.TabIndex = 5;
            this.ctrlCArdTodayCollections.TitleText = "تحصيلات اليوم";
            this.ctrlCArdTodayCollections.ValueText = "1";
            // 
            // ctrlCardTodayNet
            // 
            this.ctrlCardTodayNet.AppSection = Resturant_2.clsAppData.enDashboardSection.TodayNet;
            this.ctrlCardTodayNet.BackColor = System.Drawing.Color.Snow;
            this.ctrlCardTodayNet.IconImage = null;
            this.ctrlCardTodayNet.Location = new System.Drawing.Point(528, 171);
            this.ctrlCardTodayNet.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlCardTodayNet.Name = "ctrlCardTodayNet";
            this.ctrlCardTodayNet.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlCardTodayNet.Size = new System.Drawing.Size(239, 141);
            this.ctrlCardTodayNet.SubTitleText = "جديد+تحضير+جاهز";
            this.ctrlCardTodayNet.TabIndex = 6;
            this.ctrlCardTodayNet.TitleText = "صافي اليوم";
            this.ctrlCardTodayNet.ValueText = "1";
            // 
            // ctrlStatCard2
            // 
            this.ctrlStatCard2.AppSection = Resturant_2.clsAppData.enDashboardSection.None;
            this.ctrlStatCard2.BackColor = System.Drawing.Color.Snow;
            this.ctrlStatCard2.IconImage = ((System.Drawing.Image)(resources.GetObject("ctrlStatCard2.IconImage")));
            this.ctrlStatCard2.Location = new System.Drawing.Point(787, 10);
            this.ctrlStatCard2.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlStatCard2.Name = "ctrlStatCard2";
            this.ctrlStatCard2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlStatCard2.Size = new System.Drawing.Size(239, 141);
            this.ctrlStatCard2.SubTitleText = "جديد+تحضير+جاهز";
            this.ctrlStatCard2.TabIndex = 1;
            this.ctrlStatCard2.TitleText = "طلبات نشطه";
            this.ctrlStatCard2.ValueText = "1";
            // 
            // ctrlStatCard3
            // 
            this.ctrlStatCard3.AppSection = Resturant_2.clsAppData.enDashboardSection.None;
            this.ctrlStatCard3.BackColor = System.Drawing.Color.Snow;
            this.ctrlStatCard3.IconImage = null;
            this.ctrlStatCard3.Location = new System.Drawing.Point(528, 10);
            this.ctrlStatCard3.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlStatCard3.Name = "ctrlStatCard3";
            this.ctrlStatCard3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlStatCard3.Size = new System.Drawing.Size(239, 141);
            this.ctrlStatCard3.SubTitleText = "عامه + تغليف";
            this.ctrlStatCard3.TabIndex = 2;
            this.ctrlStatCard3.TitleText = "مصروفات تشغيل اليوم";
            this.ctrlStatCard3.ValueText = "1";
            // 
            // ctrlStatCard1
            // 
            this.ctrlStatCard1.AppSection = Resturant_2.clsAppData.enDashboardSection.TodayNet;
            this.ctrlStatCard1.BackColor = System.Drawing.Color.Snow;
            this.ctrlStatCard1.IconImage = null;
            this.ctrlStatCard1.Location = new System.Drawing.Point(528, 171);
            this.ctrlStatCard1.Margin = new System.Windows.Forms.Padding(10);
            this.ctrlStatCard1.Name = "ctrlStatCard1";
            this.ctrlStatCard1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ctrlStatCard1.Size = new System.Drawing.Size(239, 141);
            this.ctrlStatCard1.SubTitleText = "جديد+تحضير+جاهز";
            this.ctrlStatCard1.TabIndex = 6;
            this.ctrlStatCard1.TitleText = "صافي اليوم";
            this.ctrlStatCard1.ValueText = "1";
            // 
            // ctrlDashboardView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.Controls.Add(this.flpMainContainer);
            this.Name = "ctrlDashboardView";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(1137, 773);
            this.Load += new System.EventHandler(this.ctrlDashboardView_Load);
            this.flpMainContainer.ResumeLayout(false);
            this.flpMainContainer.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.flpGroup1Cards.ResumeLayout(false);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.flpGroup2Cards.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpMainContainer;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSuTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flpGroup1Cards;
        private Controls.ctrlStatCard ctrlCardActiveOrder;
        private Controls.ctrlStatCard ctrlCardTable;
        private Controls.ctrlStatCard ctrlCardUnPaidOrder;
        private Controls.ctrlStatCard ctrlCustomerCreadit;
        private Controls.ctrlStatCard ctrlCardMenuItem;
        private Controls.ctrlStatCard ctrlCardCustomerSuppliers;
        private System.Windows.Forms.Panel pnlHeader2;
        private System.Windows.Forms.Label lblSubTitle2;
        private System.Windows.Forms.Label lblTitle2;
        private System.Windows.Forms.FlowLayoutPanel flpGroup2Cards;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private Controls.ctrlStatCard ctrlCardTodaySalary;
        private Controls.ctrlStatCard ctrlCardTodayOperatingExpenses;
        private Controls.ctrlStatCard ctrlCardTodayPackagingAndServing;
        private Controls.ctrlStatCard ctrlCardTodayRawMatierialPuchases;
        private Controls.ctrlStatCard ctrlCArdTodayCollections;
        private Controls.ctrlStatCard ctrlCardTodayNet;
        private Controls.ctrlStatCard ctrlStatCard2;
        private Controls.ctrlStatCard ctrlStatCard3;
        private Controls.ctrlStatCard ctrlStatCard1;
    }
}
