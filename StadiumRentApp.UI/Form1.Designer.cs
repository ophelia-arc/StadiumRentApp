namespace StadiumRentApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabMain;

        // Vərəq 1: Bron və Kirayə
        private System.Windows.Forms.TabPage tabBookings;
        private System.Windows.Forms.Label lb1;
        private System.Windows.Forms.Label lb2;
        private System.Windows.Forms.Label lb3;
        private System.Windows.Forms.Label lb4;
        private System.Windows.Forms.Label lb5;
        private System.Windows.Forms.Label lbSearch;
        private System.Windows.Forms.ComboBox cmbStadium;
        private System.Windows.Forms.ComboBox cmbTimeSlot;
        private System.Windows.Forms.DateTimePicker dtpBookingDate;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Label lblAutoPrice;
        private System.Windows.Forms.Button btnAddBooking;
        private System.Windows.Forms.Button btnDeleteBooking;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvBookings;

        // Vərəq 2: Saat Tarifləri (YALNIZ BAXIŞ - Read Only)
        private System.Windows.Forms.TabPage tabPrices;
        private System.Windows.Forms.Label lp1;
        private System.Windows.Forms.ComboBox cmbPriceStadium;
        private System.Windows.Forms.DataGridView dgvPrices;

        // Vərəq 3: Hesabatlar (Dashboard + KPI Kartlar + Qrafiklər)
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.Panel cardStadiums;
        private System.Windows.Forms.Panel cardBookings;
        private System.Windows.Forms.Panel cardToday;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lc1;
        private System.Windows.Forms.Label lc2;
        private System.Windows.Forms.Label lc3;
        private System.Windows.Forms.Label lc4;
        private System.Windows.Forms.Label lblRepTotalStadiums;
        private System.Windows.Forms.Label lblRepTotalBookings;
        private System.Windows.Forms.Label lblRepTodayBookings;
        private System.Windows.Forms.Label lblRepTotalRevenue;
        private System.Windows.Forms.Button btnRefreshReport;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMonthly;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStadiums;
        private System.Windows.Forms.DataGridView dgvReport;

        // Vərəq 4: Admin Panel (Stadionlar + Saat Qiymət Yeniləmə)
        private System.Windows.Forms.TabPage tabAdmin;
        private System.Windows.Forms.Label la1;
        private System.Windows.Forms.Label la2;
        private System.Windows.Forms.Label la3;
        private System.Windows.Forms.Label la4;
        private System.Windows.Forms.TextBox txtStName;
        private System.Windows.Forms.TextBox txtStDistrict;
        private System.Windows.Forms.ComboBox cmbStFieldType;
        private System.Windows.Forms.TextBox txtStBasePrice;
        private System.Windows.Forms.Button btnAddStadium;
        private System.Windows.Forms.Button btnUpdateStadium;
        private System.Windows.Forms.Button btnDeleteStadium;
        private System.Windows.Forms.DataGridView dgvStadiums;

        private System.Windows.Forms.GroupBox grpAdminPrices;
        private System.Windows.Forms.Label lap1;
        private System.Windows.Forms.Label lap2;
        private System.Windows.Forms.ComboBox cmbAdminPriceStadium;
        private System.Windows.Forms.TextBox txtNewSlotPrice;
        private System.Windows.Forms.Button btnUpdatePrice;
        private System.Windows.Forms.DataGridView dgvAdminPrices;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabBookings = new System.Windows.Forms.TabPage();
            this.lb1 = new System.Windows.Forms.Label();
            this.cmbStadium = new System.Windows.Forms.ComboBox();
            this.lb2 = new System.Windows.Forms.Label();
            this.cmbTimeSlot = new System.Windows.Forms.ComboBox();
            this.lb3 = new System.Windows.Forms.Label();
            this.dtpBookingDate = new System.Windows.Forms.DateTimePicker();
            this.lb4 = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lb5 = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.lblAutoPrice = new System.Windows.Forms.Label();
            this.btnAddBooking = new System.Windows.Forms.Button();
            this.btnDeleteBooking = new System.Windows.Forms.Button();
            this.lbSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.tabPrices = new System.Windows.Forms.TabPage();
            this.lp1 = new System.Windows.Forms.Label();
            this.cmbPriceStadium = new System.Windows.Forms.ComboBox();
            this.dgvPrices = new System.Windows.Forms.DataGridView();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.cardStadiums = new System.Windows.Forms.Panel();
            this.lc1 = new System.Windows.Forms.Label();
            this.lblRepTotalStadiums = new System.Windows.Forms.Label();
            this.cardBookings = new System.Windows.Forms.Panel();
            this.lc2 = new System.Windows.Forms.Label();
            this.lblRepTotalBookings = new System.Windows.Forms.Label();
            this.cardToday = new System.Windows.Forms.Panel();
            this.lc3 = new System.Windows.Forms.Label();
            this.lblRepTodayBookings = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.lc4 = new System.Windows.Forms.Label();
            this.lblRepTotalRevenue = new System.Windows.Forms.Label();
            this.btnRefreshReport = new System.Windows.Forms.Button();
            this.chartMonthly = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartStadiums = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.la1 = new System.Windows.Forms.Label();
            this.txtStName = new System.Windows.Forms.TextBox();
            this.la2 = new System.Windows.Forms.Label();
            this.txtStDistrict = new System.Windows.Forms.TextBox();
            this.la3 = new System.Windows.Forms.Label();
            this.cmbStFieldType = new System.Windows.Forms.ComboBox();
            this.la4 = new System.Windows.Forms.Label();
            this.txtStBasePrice = new System.Windows.Forms.TextBox();
            this.btnAddStadium = new System.Windows.Forms.Button();
            this.btnUpdateStadium = new System.Windows.Forms.Button();
            this.btnDeleteStadium = new System.Windows.Forms.Button();
            this.dgvStadiums = new System.Windows.Forms.DataGridView();
            this.grpAdminPrices = new System.Windows.Forms.GroupBox();
            this.lap1 = new System.Windows.Forms.Label();
            this.cmbAdminPriceStadium = new System.Windows.Forms.ComboBox();
            this.lap2 = new System.Windows.Forms.Label();
            this.txtNewSlotPrice = new System.Windows.Forms.TextBox();
            this.btnUpdatePrice = new System.Windows.Forms.Button();
            this.dgvAdminPrices = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.tabPrices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrices)).BeginInit();
            this.tabReports.SuspendLayout();
            this.cardStadiums.SuspendLayout();
            this.cardBookings.SuspendLayout();
            this.cardToday.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartStadiums)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.tabAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStadiums)).BeginInit();
            this.grpAdminPrices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminPrices)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1020, 68);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(222, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "STADIUM RENT APP";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabBookings);
            this.tabMain.Controls.Add(this.tabPrices);
            this.tabMain.Controls.Add(this.tabReports);
            this.tabMain.Controls.Add(this.tabAdmin);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 68);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1020, 612);
            this.tabMain.TabIndex = 0;
            // 
            // tabBookings
            // 
            this.tabBookings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tabBookings.Controls.Add(this.lb1);
            this.tabBookings.Controls.Add(this.cmbStadium);
            this.tabBookings.Controls.Add(this.lb2);
            this.tabBookings.Controls.Add(this.cmbTimeSlot);
            this.tabBookings.Controls.Add(this.lb3);
            this.tabBookings.Controls.Add(this.dtpBookingDate);
            this.tabBookings.Controls.Add(this.lb4);
            this.tabBookings.Controls.Add(this.txtCustomerName);
            this.tabBookings.Controls.Add(this.lb5);
            this.tabBookings.Controls.Add(this.txtCustomerPhone);
            this.tabBookings.Controls.Add(this.lblAutoPrice);
            this.tabBookings.Controls.Add(this.btnAddBooking);
            this.tabBookings.Controls.Add(this.btnDeleteBooking);
            this.tabBookings.Controls.Add(this.lbSearch);
            this.tabBookings.Controls.Add(this.txtSearch);
            this.tabBookings.Controls.Add(this.dgvBookings);
            this.tabBookings.ForeColor = System.Drawing.Color.White;
            this.tabBookings.Location = new System.Drawing.Point(4, 26);
            this.tabBookings.Name = "tabBookings";
            this.tabBookings.Size = new System.Drawing.Size(1012, 582);
            this.tabBookings.TabIndex = 0;
            this.tabBookings.Text = "1. Bron və Kirayə";
            // 
            // lb1
            // 
            this.lb1.AutoSize = true;
            this.lb1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lb1.Location = new System.Drawing.Point(20, 22);
            this.lb1.Name = "lb1";
            this.lb1.Size = new System.Drawing.Size(55, 17);
            this.lb1.TabIndex = 0;
            this.lb1.Text = "Stadion:";
            // 
            // cmbStadium
            // 
            this.cmbStadium.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStadium.Location = new System.Drawing.Point(95, 19);
            this.cmbStadium.Name = "cmbStadium";
            this.cmbStadium.Size = new System.Drawing.Size(230, 25);
            this.cmbStadium.TabIndex = 1;
            this.cmbStadium.SelectedIndexChanged += new System.EventHandler(this.BookingSelection_Changed);
            // 
            // lb2
            // 
            this.lb2.AutoSize = true;
            this.lb2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lb2.Location = new System.Drawing.Point(345, 22);
            this.lb2.Name = "lb2";
            this.lb2.Size = new System.Drawing.Size(36, 17);
            this.lb2.TabIndex = 2;
            this.lb2.Text = "Saat:";
            // 
            // cmbTimeSlot
            // 
            this.cmbTimeSlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTimeSlot.Location = new System.Drawing.Point(395, 19);
            this.cmbTimeSlot.Name = "cmbTimeSlot";
            this.cmbTimeSlot.Size = new System.Drawing.Size(220, 25);
            this.cmbTimeSlot.TabIndex = 3;
            this.cmbTimeSlot.SelectedIndexChanged += new System.EventHandler(this.BookingSelection_Changed);
            // 
            // lb3
            // 
            this.lb3.AutoSize = true;
            this.lb3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lb3.Location = new System.Drawing.Point(635, 22);
            this.lb3.Name = "lb3";
            this.lb3.Size = new System.Drawing.Size(38, 17);
            this.lb3.TabIndex = 4;
            this.lb3.Text = "Tarix:";
            // 
            // dtpBookingDate
            // 
            this.dtpBookingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBookingDate.Location = new System.Drawing.Point(685, 19);
            this.dtpBookingDate.Name = "dtpBookingDate";
            this.dtpBookingDate.Size = new System.Drawing.Size(150, 24);
            this.dtpBookingDate.TabIndex = 5;
            // 
            // lb4
            // 
            this.lb4.AutoSize = true;
            this.lb4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lb4.Location = new System.Drawing.Point(20, 60);
            this.lb4.Name = "lb4";
            this.lb4.Size = new System.Drawing.Size(55, 17);
            this.lb4.TabIndex = 6;
            this.lb4.Text = "Müştəri:";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(95, 57);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(230, 24);
            this.txtCustomerName.TabIndex = 7;
            // 
            // lb5
            // 
            this.lb5.AutoSize = true;
            this.lb5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lb5.Location = new System.Drawing.Point(338, 60);
            this.lb5.Name = "lb5";
            this.lb5.Size = new System.Drawing.Size(53, 17);
            this.lb5.TabIndex = 8;
            this.lb5.Text = "Telefon:";
            // 
            // txtCustomerPhone
            // 
            this.txtCustomerPhone.Location = new System.Drawing.Point(395, 57);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.Size = new System.Drawing.Size(220, 24);
            this.txtCustomerPhone.TabIndex = 9;
            // 
            // lblAutoPrice
            // 
            this.lblAutoPrice.AutoSize = true;
            this.lblAutoPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblAutoPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(211)))), ((int)(((byte)(153)))));
            this.lblAutoPrice.Location = new System.Drawing.Point(635, 60);
            this.lblAutoPrice.Name = "lblAutoPrice";
            this.lblAutoPrice.Size = new System.Drawing.Size(180, 19);
            this.lblAutoPrice.TabIndex = 10;
            this.lblAutoPrice.Text = "Avtomatik qiymət: 0 AZN";
            // 
            // btnAddBooking
            // 
            this.btnAddBooking.Location = new System.Drawing.Point(20, 98);
            this.btnAddBooking.Name = "btnAddBooking";
            this.btnAddBooking.Size = new System.Drawing.Size(130, 32);
            this.btnAddBooking.TabIndex = 11;
            this.btnAddBooking.Text = "Bron Et";
            this.btnAddBooking.Click += new System.EventHandler(this.btnAddBooking_Click);
            // 
            // btnDeleteBooking
            // 
            this.btnDeleteBooking.Location = new System.Drawing.Point(160, 98);
            this.btnDeleteBooking.Name = "btnDeleteBooking";
            this.btnDeleteBooking.Size = new System.Drawing.Size(130, 32);
            this.btnDeleteBooking.TabIndex = 12;
            this.btnDeleteBooking.Text = "Seçiləni Sil";
            this.btnDeleteBooking.Click += new System.EventHandler(this.btnDeleteBooking_Click);
            // 
            // lbSearch
            // 
            this.lbSearch.AutoSize = true;
            this.lbSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lbSearch.Location = new System.Drawing.Point(600, 105);
            this.lbSearch.Name = "lbSearch";
            this.lbSearch.Size = new System.Drawing.Size(50, 17);
            this.lbSearch.TabIndex = 13;
            this.lbSearch.Text = "Axtarış:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(665, 102);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(310, 24);
            this.txtSearch.TabIndex = 14;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // dgvBookings
            // 
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.Location = new System.Drawing.Point(20, 144);
            this.dgvBookings.MultiSelect = false;
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Size = new System.Drawing.Size(955, 420);
            this.dgvBookings.TabIndex = 15;
            // 
            // tabPrices
            // 
            this.tabPrices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tabPrices.Controls.Add(this.lp1);
            this.tabPrices.Controls.Add(this.cmbPriceStadium);
            this.tabPrices.Controls.Add(this.dgvPrices);
            this.tabPrices.ForeColor = System.Drawing.Color.White;
            this.tabPrices.Location = new System.Drawing.Point(4, 26);
            this.tabPrices.Name = "tabPrices";
            this.tabPrices.Size = new System.Drawing.Size(1012, 582);
            this.tabPrices.TabIndex = 1;
            this.tabPrices.Text = "2. Saat Tarifləri";
            // 
            // lp1
            // 
            this.lp1.AutoSize = true;
            this.lp1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lp1.Location = new System.Drawing.Point(20, 22);
            this.lp1.Name = "lp1";
            this.lp1.Size = new System.Drawing.Size(88, 17);
            this.lp1.TabIndex = 0;
            this.lp1.Text = "Stadion seçin:";
            // 
            // cmbPriceStadium
            // 
            this.cmbPriceStadium.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriceStadium.Location = new System.Drawing.Point(125, 19);
            this.cmbPriceStadium.Name = "cmbPriceStadium";
            this.cmbPriceStadium.Size = new System.Drawing.Size(280, 25);
            this.cmbPriceStadium.TabIndex = 1;
            this.cmbPriceStadium.SelectedIndexChanged += new System.EventHandler(this.cmbPriceStadium_SelectedIndexChanged);
            // 
            // dgvPrices
            // 
            this.dgvPrices.AllowUserToAddRows = false;
            this.dgvPrices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrices.Location = new System.Drawing.Point(20, 62);
            this.dgvPrices.MultiSelect = false;
            this.dgvPrices.Name = "dgvPrices";
            this.dgvPrices.ReadOnly = true;
            this.dgvPrices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrices.Size = new System.Drawing.Size(955, 502);
            this.dgvPrices.TabIndex = 3;
            // 
            // tabReports
            // 
            this.tabReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tabReports.Controls.Add(this.cardStadiums);
            this.tabReports.Controls.Add(this.cardBookings);
            this.tabReports.Controls.Add(this.cardToday);
            this.tabReports.Controls.Add(this.cardRevenue);
            this.tabReports.Controls.Add(this.btnRefreshReport);
            this.tabReports.Controls.Add(this.chartMonthly);
            this.tabReports.Controls.Add(this.chartStadiums);
            this.tabReports.Controls.Add(this.dgvReport);
            this.tabReports.ForeColor = System.Drawing.Color.White;
            this.tabReports.Location = new System.Drawing.Point(4, 26);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(1012, 582);
            this.tabReports.TabIndex = 2;
            this.tabReports.Text = "3. Hesabatlar (Dashboard)";
            // 
            // cardStadiums
            // 
            this.cardStadiums.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cardStadiums.Controls.Add(this.lc1);
            this.cardStadiums.Controls.Add(this.lblRepTotalStadiums);
            this.cardStadiums.Location = new System.Drawing.Point(20, 14);
            this.cardStadiums.Name = "cardStadiums";
            this.cardStadiums.Size = new System.Drawing.Size(195, 68);
            this.cardStadiums.TabIndex = 0;
            // 
            // lc1
            // 
            this.lc1.AutoSize = true;
            this.lc1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lc1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lc1.Location = new System.Drawing.Point(14, 12);
            this.lc1.Name = "lc1";
            this.lc1.Size = new System.Drawing.Size(98, 13);
            this.lc1.TabIndex = 0;
            this.lc1.Text = "ÜMUMİ STADİON";
            // 
            // lblRepTotalStadiums
            // 
            this.lblRepTotalStadiums.AutoSize = true;
            this.lblRepTotalStadiums.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblRepTotalStadiums.ForeColor = System.Drawing.Color.White;
            this.lblRepTotalStadiums.Location = new System.Drawing.Point(14, 30);
            this.lblRepTotalStadiums.Name = "lblRepTotalStadiums";
            this.lblRepTotalStadiums.Size = new System.Drawing.Size(24, 28);
            this.lblRepTotalStadiums.TabIndex = 1;
            this.lblRepTotalStadiums.Text = "0";
            // 
            // cardBookings
            // 
            this.cardBookings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cardBookings.Controls.Add(this.lc2);
            this.cardBookings.Controls.Add(this.lblRepTotalBookings);
            this.cardBookings.Location = new System.Drawing.Point(230, 14);
            this.cardBookings.Name = "cardBookings";
            this.cardBookings.Size = new System.Drawing.Size(195, 68);
            this.cardBookings.TabIndex = 1;
            // 
            // lc2
            // 
            this.lc2.AutoSize = true;
            this.lc2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lc2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lc2.Location = new System.Drawing.Point(14, 12);
            this.lc2.Name = "lc2";
            this.lc2.Size = new System.Drawing.Size(82, 13);
            this.lc2.TabIndex = 0;
            this.lc2.Text = "ÜMUMİ BRON";
            // 
            // lblRepTotalBookings
            // 
            this.lblRepTotalBookings.AutoSize = true;
            this.lblRepTotalBookings.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblRepTotalBookings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.lblRepTotalBookings.Location = new System.Drawing.Point(14, 30);
            this.lblRepTotalBookings.Name = "lblRepTotalBookings";
            this.lblRepTotalBookings.Size = new System.Drawing.Size(24, 28);
            this.lblRepTotalBookings.TabIndex = 1;
            this.lblRepTotalBookings.Text = "0";
            // 
            // cardToday
            // 
            this.cardToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cardToday.Controls.Add(this.lc3);
            this.cardToday.Controls.Add(this.lblRepTodayBookings);
            this.cardToday.Location = new System.Drawing.Point(440, 14);
            this.cardToday.Name = "cardToday";
            this.cardToday.Size = new System.Drawing.Size(195, 68);
            this.cardToday.TabIndex = 2;
            // 
            // lc3
            // 
            this.lc3.AutoSize = true;
            this.lc3.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lc3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lc3.Location = new System.Drawing.Point(14, 12);
            this.lc3.Name = "lc3";
            this.lc3.Size = new System.Drawing.Size(96, 13);
            this.lc3.TabIndex = 0;
            this.lc3.Text = "BUGÜNKÜ BRON";
            // 
            // lblRepTodayBookings
            // 
            this.lblRepTodayBookings.AutoSize = true;
            this.lblRepTodayBookings.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblRepTodayBookings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(204)))), ((int)(((byte)(21)))));
            this.lblRepTodayBookings.Location = new System.Drawing.Point(14, 30);
            this.lblRepTodayBookings.Name = "lblRepTodayBookings";
            this.lblRepTodayBookings.Size = new System.Drawing.Size(24, 28);
            this.lblRepTodayBookings.TabIndex = 1;
            this.lblRepTodayBookings.Text = "0";
            // 
            // cardRevenue
            // 
            this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.cardRevenue.Controls.Add(this.lc4);
            this.cardRevenue.Controls.Add(this.lblRepTotalRevenue);
            this.cardRevenue.Location = new System.Drawing.Point(650, 14);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(210, 68);
            this.cardRevenue.TabIndex = 3;
            // 
            // lc4
            // 
            this.lc4.AutoSize = true;
            this.lc4.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lc4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lc4.Location = new System.Drawing.Point(14, 12);
            this.lc4.Name = "lc4";
            this.lc4.Size = new System.Drawing.Size(83, 13);
            this.lc4.TabIndex = 0;
            this.lc4.Text = "ÜMUMİ GƏLİR";
            // 
            // lblRepTotalRevenue
            // 
            this.lblRepTotalRevenue.AutoSize = true;
            this.lblRepTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblRepTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(211)))), ((int)(((byte)(153)))));
            this.lblRepTotalRevenue.Location = new System.Drawing.Point(14, 30);
            this.lblRepTotalRevenue.Name = "lblRepTotalRevenue";
            this.lblRepTotalRevenue.Size = new System.Drawing.Size(72, 28);
            this.lblRepTotalRevenue.TabIndex = 1;
            this.lblRepTotalRevenue.Text = "0 AZN";
            // 
            // btnRefreshReport
            // 
            this.btnRefreshReport.Location = new System.Drawing.Point(875, 28);
            this.btnRefreshReport.Name = "btnRefreshReport";
            this.btnRefreshReport.Size = new System.Drawing.Size(100, 38);
            this.btnRefreshReport.TabIndex = 4;
            this.btnRefreshReport.Text = "Yenilə";
            this.btnRefreshReport.Click += new System.EventHandler(this.btnRefreshReport_Click);
            // 
            // chartMonthly
            // 
            this.chartMonthly.Location = new System.Drawing.Point(20, 96);
            this.chartMonthly.Name = "chartMonthly";
            this.chartMonthly.Size = new System.Drawing.Size(470, 240);
            this.chartMonthly.TabIndex = 5;
            // 
            // chartStadiums
            // 
            this.chartStadiums.Location = new System.Drawing.Point(505, 96);
            this.chartStadiums.Name = "chartStadiums";
            this.chartStadiums.Size = new System.Drawing.Size(470, 240);
            this.chartStadiums.TabIndex = 6;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.Location = new System.Drawing.Point(20, 348);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(955, 216);
            this.dgvReport.TabIndex = 7;
            // 
            // tabAdmin
            // 
            this.tabAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tabAdmin.Controls.Add(this.la1);
            this.tabAdmin.Controls.Add(this.txtStName);
            this.tabAdmin.Controls.Add(this.la2);
            this.tabAdmin.Controls.Add(this.txtStDistrict);
            this.tabAdmin.Controls.Add(this.la3);
            this.tabAdmin.Controls.Add(this.cmbStFieldType);
            this.tabAdmin.Controls.Add(this.la4);
            this.tabAdmin.Controls.Add(this.txtStBasePrice);
            this.tabAdmin.Controls.Add(this.btnAddStadium);
            this.tabAdmin.Controls.Add(this.btnUpdateStadium);
            this.tabAdmin.Controls.Add(this.btnDeleteStadium);
            this.tabAdmin.Controls.Add(this.dgvStadiums);
            this.tabAdmin.Controls.Add(this.grpAdminPrices);
            this.tabAdmin.ForeColor = System.Drawing.Color.White;
            this.tabAdmin.Location = new System.Drawing.Point(4, 26);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Size = new System.Drawing.Size(1012, 582);
            this.tabAdmin.TabIndex = 3;
            this.tabAdmin.Text = "4. Admin Panel";
            // 
            // la1
            // 
            this.la1.AutoSize = true;
            this.la1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.la1.Location = new System.Drawing.Point(20, 18);
            this.la1.Name = "la1";
            this.la1.Size = new System.Drawing.Size(78, 17);
            this.la1.TabIndex = 0;
            this.la1.Text = "Stadion Adı:";
            // 
            // txtStName
            // 
            this.txtStName.Location = new System.Drawing.Point(108, 15);
            this.txtStName.Name = "txtStName";
            this.txtStName.Size = new System.Drawing.Size(200, 24);
            this.txtStName.TabIndex = 1;
            // 
            // la2
            // 
            this.la2.AutoSize = true;
            this.la2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.la2.Location = new System.Drawing.Point(325, 18);
            this.la2.Name = "la2";
            this.la2.Size = new System.Drawing.Size(47, 17);
            this.la2.TabIndex = 2;
            this.la2.Text = "Rayon:";
            // 
            // txtStDistrict
            // 
            this.txtStDistrict.Location = new System.Drawing.Point(378, 15);
            this.txtStDistrict.Name = "txtStDistrict";
            this.txtStDistrict.Size = new System.Drawing.Size(140, 24);
            this.txtStDistrict.TabIndex = 3;
            // 
            // la3
            // 
            this.la3.AutoSize = true;
            this.la3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.la3.Location = new System.Drawing.Point(535, 18);
            this.la3.Name = "la3";
            this.la3.Size = new System.Drawing.Size(35, 17);
            this.la3.TabIndex = 4;
            this.la3.Text = "Növ:";
            // 
            // cmbStFieldType
            // 
            this.cmbStFieldType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStFieldType.Items.AddRange(new object[] {
            "Örtülü (Qapalı)",
            "Açıq Hava"});
            this.cmbStFieldType.Location = new System.Drawing.Point(578, 15);
            this.cmbStFieldType.Name = "cmbStFieldType";
            this.cmbStFieldType.Size = new System.Drawing.Size(140, 25);
            this.cmbStFieldType.TabIndex = 5;
            // 
            // la4
            // 
            this.la4.AutoSize = true;
            this.la4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.la4.Location = new System.Drawing.Point(735, 18);
            this.la4.Name = "la4";
            this.la4.Size = new System.Drawing.Size(83, 17);
            this.la4.TabIndex = 6;
            this.la4.Text = "Baza Qiymət:";
            // 
            // txtStBasePrice
            // 
            this.txtStBasePrice.Location = new System.Drawing.Point(828, 15);
            this.txtStBasePrice.Name = "txtStBasePrice";
            this.txtStBasePrice.Size = new System.Drawing.Size(145, 24);
            this.txtStBasePrice.TabIndex = 7;
            // 
            // btnAddStadium
            // 
            this.btnAddStadium.Location = new System.Drawing.Point(20, 50);
            this.btnAddStadium.Name = "btnAddStadium";
            this.btnAddStadium.Size = new System.Drawing.Size(170, 30);
            this.btnAddStadium.TabIndex = 8;
            this.btnAddStadium.Text = "Yeni Stadion Əlavə Et";
            this.btnAddStadium.Click += new System.EventHandler(this.btnAddStadium_Click);
            // 
            // btnUpdateStadium
            // 
            this.btnUpdateStadium.Location = new System.Drawing.Point(200, 50);
            this.btnUpdateStadium.Name = "btnUpdateStadium";
            this.btnUpdateStadium.Size = new System.Drawing.Size(135, 30);
            this.btnUpdateStadium.TabIndex = 9;
            this.btnUpdateStadium.Text = "Seçiləni Yenilə";
            this.btnUpdateStadium.Click += new System.EventHandler(this.btnUpdateStadium_Click);
            // 
            // btnDeleteStadium
            // 
            this.btnDeleteStadium.Location = new System.Drawing.Point(345, 50);
            this.btnDeleteStadium.Name = "btnDeleteStadium";
            this.btnDeleteStadium.Size = new System.Drawing.Size(125, 30);
            this.btnDeleteStadium.TabIndex = 10;
            this.btnDeleteStadium.Text = "Seçiləni Sil";
            this.btnDeleteStadium.Click += new System.EventHandler(this.btnDeleteStadium_Click);
            // 
            // dgvStadiums
            // 
            this.dgvStadiums.AllowUserToAddRows = false;
            this.dgvStadiums.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStadiums.Location = new System.Drawing.Point(20, 90);
            this.dgvStadiums.MultiSelect = false;
            this.dgvStadiums.Name = "dgvStadiums";
            this.dgvStadiums.ReadOnly = true;
            this.dgvStadiums.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStadiums.Size = new System.Drawing.Size(955, 200);
            this.dgvStadiums.TabIndex = 11;
            this.dgvStadiums.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStadiums_CellClick);
            // 
            // grpAdminPrices
            // 
            this.grpAdminPrices.Controls.Add(this.lap1);
            this.grpAdminPrices.Controls.Add(this.cmbAdminPriceStadium);
            this.grpAdminPrices.Controls.Add(this.lap2);
            this.grpAdminPrices.Controls.Add(this.txtNewSlotPrice);
            this.grpAdminPrices.Controls.Add(this.btnUpdatePrice);
            this.grpAdminPrices.Controls.Add(this.dgvAdminPrices);
            this.grpAdminPrices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(211)))), ((int)(((byte)(153)))));
            this.grpAdminPrices.Location = new System.Drawing.Point(20, 302);
            this.grpAdminPrices.Name = "grpAdminPrices";
            this.grpAdminPrices.Size = new System.Drawing.Size(955, 262);
            this.grpAdminPrices.TabIndex = 12;
            this.grpAdminPrices.TabStop = false;
            this.grpAdminPrices.Text = "Saat Tariflərinin Yenilənməsi (Admin)";
            // 
            // lap1
            // 
            this.lap1.AutoSize = true;
            this.lap1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lap1.Location = new System.Drawing.Point(16, 28);
            this.lap1.Name = "lap1";
            this.lap1.Size = new System.Drawing.Size(55, 17);
            this.lap1.TabIndex = 0;
            this.lap1.Text = "Stadion:";
            // 
            // cmbAdminPriceStadium
            // 
            this.cmbAdminPriceStadium.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdminPriceStadium.Location = new System.Drawing.Point(82, 25);
            this.cmbAdminPriceStadium.Name = "cmbAdminPriceStadium";
            this.cmbAdminPriceStadium.Size = new System.Drawing.Size(260, 25);
            this.cmbAdminPriceStadium.TabIndex = 1;
            this.cmbAdminPriceStadium.SelectedIndexChanged += new System.EventHandler(this.cmbAdminPriceStadium_SelectedIndexChanged);
            // 
            // lap2
            // 
            this.lap2.AutoSize = true;
            this.lap2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lap2.Location = new System.Drawing.Point(375, 28);
            this.lap2.Name = "lap2";
            this.lap2.Size = new System.Drawing.Size(116, 17);
            this.lap2.TabIndex = 2;
            this.lap2.Text = "Yeni Qiymət (AZN):";
            // 
            // txtNewSlotPrice
            // 
            this.txtNewSlotPrice.Location = new System.Drawing.Point(510, 25);
            this.txtNewSlotPrice.Name = "txtNewSlotPrice";
            this.txtNewSlotPrice.Size = new System.Drawing.Size(110, 24);
            this.txtNewSlotPrice.TabIndex = 3;
            // 
            // btnUpdatePrice
            // 
            this.btnUpdatePrice.Location = new System.Drawing.Point(640, 23);
            this.btnUpdatePrice.Name = "btnUpdatePrice";
            this.btnUpdatePrice.Size = new System.Drawing.Size(145, 29);
            this.btnUpdatePrice.TabIndex = 4;
            this.btnUpdatePrice.Text = "Qiyməti Yenilə";
            this.btnUpdatePrice.Click += new System.EventHandler(this.btnUpdatePrice_Click);
            // 
            // dgvAdminPrices
            // 
            this.dgvAdminPrices.AllowUserToAddRows = false;
            this.dgvAdminPrices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdminPrices.Location = new System.Drawing.Point(16, 62);
            this.dgvAdminPrices.MultiSelect = false;
            this.dgvAdminPrices.Name = "dgvAdminPrices";
            this.dgvAdminPrices.ReadOnly = true;
            this.dgvAdminPrices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminPrices.Size = new System.Drawing.Size(923, 184);
            this.dgvAdminPrices.TabIndex = 5;
            this.dgvAdminPrices.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAdminPrices_CellClick);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1020, 680);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StadiumRentApp — Mini Stadionların Kirayə Sistemi";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabBookings.ResumeLayout(false);
            this.tabBookings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.tabPrices.ResumeLayout(false);
            this.tabPrices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrices)).EndInit();
            this.tabReports.ResumeLayout(false);
            this.cardStadiums.ResumeLayout(false);
            this.cardStadiums.PerformLayout();
            this.cardBookings.ResumeLayout(false);
            this.cardBookings.PerformLayout();
            this.cardToday.ResumeLayout(false);
            this.cardToday.PerformLayout();
            this.cardRevenue.ResumeLayout(false);
            this.cardRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartStadiums)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.tabAdmin.ResumeLayout(false);
            this.tabAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStadiums)).EndInit();
            this.grpAdminPrices.ResumeLayout(false);
            this.grpAdminPrices.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminPrices)).EndInit();
            this.ResumeLayout(false);

        }
    }
}