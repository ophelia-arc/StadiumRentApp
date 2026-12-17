using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using StadiumRentApp.Data;

namespace StadiumRentApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IStadiumRepository _repo = new StadiumRepository();
        private int _selectedStadiumId = 0;
        private int _selectedStadiumPriceId = 0;

        public Form1()
        {
            InitializeComponent();
            ApplyDarkEmeraldTheme();
            this.Load += Form1_Load;
        }

        private void ApplyDarkEmeraldTheme()
        {
            Color slateDark = Color.FromArgb(15, 23, 42);
            Color slatePanel = Color.FromArgb(30, 41, 59);
            Color slateInput = Color.FromArgb(51, 65, 85);
            Color emerald = Color.FromArgb(16, 185, 129);
            Color danger = Color.FromArgb(220, 38, 38);
            Color indigo = Color.FromArgb(59, 130, 246);

            StyleButton(btnAddBooking, emerald, Color.White);
            StyleButton(btnDeleteBooking, danger, Color.White);
            StyleButton(btnUpdatePrice, indigo, Color.White);
            StyleButton(btnRefreshReport, indigo, Color.White);
            StyleButton(btnAddStadium, emerald, Color.White);
            StyleButton(btnUpdateStadium, indigo, Color.White);
            StyleButton(btnDeleteStadium, danger, Color.White);

            StyleGrid(dgvBookings, slateDark, slatePanel, emerald);
            StyleGrid(dgvPrices, slateDark, slatePanel, emerald);
            StyleGrid(dgvReport, slateDark, slatePanel, emerald);
            StyleGrid(dgvStadiums, slateDark, slatePanel, emerald);
            StyleGrid(dgvAdminPrices, slateDark, slatePanel, emerald);

            StyleInput(txtCustomerName, slateInput);
            StyleInput(txtCustomerPhone, slateInput);
            StyleInput(txtSearch, slateInput);
            StyleInput(txtNewSlotPrice, slateInput);
            StyleInput(txtStName, slateInput);
            StyleInput(txtStDistrict, slateInput);
            StyleInput(txtStBasePrice, slateInput);
        }

        private void StyleButton(Button btn, Color bg, Color fg)
        {
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void StyleInput(TextBox txt, Color bg)
        {
            txt.BackColor = bg;
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleGrid(DataGridView dgv, Color headerBg, Color rowBg, Color selectBg)
        {
            dgv.BackgroundColor = headerBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(51, 65, 85);
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 30;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(52, 211, 153);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 34;

            dgv.DefaultCellStyle.BackColor = rowBg;
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = selectBg;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(37, 50, 71);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verilənlər bazasına qoşulma xətası: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAll()
        {
            LoadStadiumCombosAndGrid();
            LoadTimeSlots();
            LoadBookings();
            LoadPricesGrid();
            LoadAdminPricesGrid();
            LoadReports();
        }

        private void LoadStadiumCombosAndGrid()
        {
            cmbStadium.DataSource = null;
            cmbStadium.DataSource = _repo.GetStadiums();
            cmbStadium.DisplayMember = "Name";
            cmbStadium.ValueMember = "StadiumId";

            cmbPriceStadium.DataSource = null;
            cmbPriceStadium.DataSource = _repo.GetStadiums();
            cmbPriceStadium.DisplayMember = "Name";
            cmbPriceStadium.ValueMember = "StadiumId";

            cmbAdminPriceStadium.DataSource = null;
            cmbAdminPriceStadium.DataSource = _repo.GetStadiums();
            cmbAdminPriceStadium.DisplayMember = "Name";
            cmbAdminPriceStadium.ValueMember = "StadiumId";

            dgvStadiums.DataSource = null;
            dgvStadiums.DataSource = _repo.GetStadiums();
            if (dgvStadiums.Columns["StadiumId"] != null) dgvStadiums.Columns["StadiumId"].Visible = false;
            if (dgvStadiums.Columns["Name"] != null) dgvStadiums.Columns["Name"].HeaderText = "Stadion Adı";
            if (dgvStadiums.Columns["District"] != null) dgvStadiums.Columns["District"].HeaderText = "Rayon";
            if (dgvStadiums.Columns["FieldType"] != null) dgvStadiums.Columns["FieldType"].HeaderText = "Növ";
            if (dgvStadiums.Columns["BasePrice"] != null) dgvStadiums.Columns["BasePrice"].HeaderText = "Baza Qiymət (AZN)";
        }

        private void LoadTimeSlots()
        {
            cmbTimeSlot.DataSource = null;
            cmbTimeSlot.DataSource = _repo.GetTimeSlots();
            cmbTimeSlot.DisplayMember = "DisplayText";
            cmbTimeSlot.ValueMember = "TimeSlotId";
            UpdateAutoPriceLabel();
        }

        private void BookingSelection_Changed(object sender, EventArgs e)
        {
            UpdateAutoPriceLabel();
        }

        private void UpdateAutoPriceLabel()
        {
            if (cmbStadium.SelectedValue is int sid && cmbTimeSlot.SelectedValue is int tid)
            {
                decimal price = _repo.GetSlotPrice(sid, tid);
                lblAutoPrice.Text = $"Avtomatik qiymət: {price:0.00} AZN";
            }
            else
            {
                lblAutoPrice.Text = "Avtomatik qiymət: 0.00 AZN";
            }
        }

        private void LoadBookings()
        {
            dgvBookings.DataSource = null;
            dgvBookings.DataSource = _repo.GetBookings(txtSearch.Text.Trim());

            if (dgvBookings.Columns["BookingId"] != null) dgvBookings.Columns["BookingId"].Visible = false;
            if (dgvBookings.Columns["StadiumId"] != null) dgvBookings.Columns["StadiumId"].Visible = false;
            if (dgvBookings.Columns["TimeSlotId"] != null) dgvBookings.Columns["TimeSlotId"].Visible = false;

            if (dgvBookings.Columns["StadiumName"] != null) dgvBookings.Columns["StadiumName"].HeaderText = "Stadion";
            if (dgvBookings.Columns["TimeSlotText"] != null) dgvBookings.Columns["TimeSlotText"].HeaderText = "Saat";
            if (dgvBookings.Columns["CustomerName"] != null) dgvBookings.Columns["CustomerName"].HeaderText = "Müştəri";
            if (dgvBookings.Columns["CustomerPhone"] != null) dgvBookings.Columns["CustomerPhone"].HeaderText = "Telefon";
            if (dgvBookings.Columns["BookingDate"] != null) dgvBookings.Columns["BookingDate"].HeaderText = "Tarix";
            if (dgvBookings.Columns["TotalPrice"] != null) dgvBookings.Columns["TotalPrice"].HeaderText = "Ödəniş (AZN)";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void btnAddBooking_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStadium.SelectedValue == null || cmbTimeSlot.SelectedValue == null)
                {
                    MessageBox.Show("Stadion və saat seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtCustomerPhone.Text))
                {
                    MessageBox.Show("Müştəri adı və telefon nömrəsini daxil edin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int sid = (int)cmbStadium.SelectedValue;
                int tid = (int)cmbTimeSlot.SelectedValue;
                DateTime date = dtpBookingDate.Value.Date;

                if (_repo.IsSlotTaken(sid, date, tid))
                {
                    MessageBox.Show("Bu stadion həmin tarix və saatda artıq bron edilib!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal price = _repo.GetSlotPrice(sid, tid);

                _repo.AddBooking(new Booking
                {
                    StadiumId = sid,
                    TimeSlotId = tid,
                    CustomerName = txtCustomerName.Text.Trim(),
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    BookingDate = date,
                    TotalPrice = price
                });

                txtCustomerName.Clear();
                txtCustomerPhone.Clear();
                MessageBox.Show($"Bron uğurla əlavə edildi! Qiymət: {price:0.00} AZN", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBookings();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteBooking_Click(object sender, EventArgs e)
        {
            try
            {
                Booking selected = null;
                if (dgvBookings.SelectedRows.Count > 0)
                    selected = dgvBookings.SelectedRows[0].DataBoundItem as Booking;
                else if (dgvBookings.CurrentCell != null)
                    selected = dgvBookings.Rows[dgvBookings.CurrentCell.RowIndex].DataBoundItem as Booking;

                if (selected == null)
                {
                    MessageBox.Show("Silmək üçün cədvəldən bron seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Seçilmiş bronu silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _repo.DeleteBooking(selected.BookingId);
                    MessageBox.Show("Bron silindi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBookings();
                    LoadReports();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // --- VƏRƏQ 2: SAAT TARİFLƏRİ (YALNIZ BAXIŞ) ---
        private void cmbPriceStadium_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPricesGrid();
        }

        private void LoadPricesGrid()
        {
            if (cmbPriceStadium.SelectedValue is int sid)
            {
                dgvPrices.DataSource = null;
                dgvPrices.DataSource = _repo.GetPricesByStadium(sid);
                FormatPriceColumns(dgvPrices);
            }
        }

        private void FormatPriceColumns(DataGridView dgv)
        {
            if (dgv.Columns["StadiumPriceId"] != null) dgv.Columns["StadiumPriceId"].Visible = false;
            if (dgv.Columns["StadiumId"] != null) dgv.Columns["StadiumId"].Visible = false;
            if (dgv.Columns["TimeSlotId"] != null) dgv.Columns["TimeSlotId"].Visible = false;

            if (dgv.Columns["StadiumName"] != null) dgv.Columns["StadiumName"].HeaderText = "Stadion";
            if (dgv.Columns["SlotText"] != null) dgv.Columns["SlotText"].HeaderText = "Saat İntervalı";
            if (dgv.Columns["PeriodLabel"] != null) dgv.Columns["PeriodLabel"].HeaderText = "Dövr";
            if (dgv.Columns["Price"] != null) dgv.Columns["Price"].HeaderText = "Qiymət (AZN)";
        }

        // --- VƏRƏQ 3: HESABATLAR (DASHBOARD + QRAFİKLƏR) ---
        private void btnRefreshReport_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void LoadReports()
        {
            var summary = _repo.GetReportSummary();
            lblRepTotalStadiums.Text = summary.TotalStadiums.ToString();
            lblRepTotalBookings.Text = summary.TotalBookings.ToString();
            lblRepTodayBookings.Text = summary.TodayBookings.ToString();
            lblRepTotalRevenue.Text = $"{summary.TotalRevenue:0.00} AZN";

            dgvReport.DataSource = null;
            dgvReport.DataSource = _repo.GetBookings("");
            if (dgvReport.Columns["BookingId"] != null) dgvReport.Columns["BookingId"].Visible = false;
            if (dgvReport.Columns["StadiumId"] != null) dgvReport.Columns["StadiumId"].Visible = false;
            if (dgvReport.Columns["TimeSlotId"] != null) dgvReport.Columns["TimeSlotId"].Visible = false;

            BuildMonthlyChart();
            BuildStadiumChart();
        }

        private void BuildMonthlyChart()
        {
            chartMonthly.Series.Clear();
            chartMonthly.ChartAreas.Clear();
            chartMonthly.Titles.Clear();
            chartMonthly.BackColor = Color.FromArgb(15, 23, 42);

            var area = new ChartArea("Main");
            area.BackColor = Color.FromArgb(15, 23, 42);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(203, 213, 225);
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(203, 213, 225);
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(51, 65, 85);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(51, 65, 85);
            chartMonthly.ChartAreas.Add(area);

            var title = chartMonthly.Titles.Add("Aylıq Gəlir Dinamikası (AZN)");
            title.ForeColor = Color.FromArgb(52, 211, 153);
            title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            var series = new Series("Gəlir")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(16, 185, 129),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White
            };

            foreach (var item in _repo.GetMonthlyRevenue())
            {
                series.Points.AddXY(item.MonthLabel, item.Revenue);
            }

            chartMonthly.Series.Add(series);
        }

        private void BuildStadiumChart()
        {
            chartStadiums.Series.Clear();
            chartStadiums.ChartAreas.Clear();
            chartStadiums.Titles.Clear();
            chartStadiums.BackColor = Color.FromArgb(15, 23, 42);

            var area = new ChartArea("Main");
            area.BackColor = Color.FromArgb(15, 23, 42);
            area.AxisX.LabelStyle.ForeColor = Color.FromArgb(203, 213, 225);
            area.AxisY.LabelStyle.ForeColor = Color.FromArgb(203, 213, 225);
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(51, 65, 85);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(51, 65, 85);
            chartStadiums.ChartAreas.Add(area);

            var title = chartStadiums.Titles.Add("Stadionlar Üzrə Ümumi Gəlir (AZN)");
            title.ForeColor = Color.FromArgb(96, 165, 250);
            title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            var series = new Series("Stadion Gəliri")
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.FromArgb(59, 130, 246),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White
            };

            foreach (var item in _repo.GetRevenueByStadium())
            {
                series.Points.AddXY(item.StadiumName, item.Revenue);
            }

            chartStadiums.Series.Add(series);
        }

        // --- VƏRƏQ 4: ADMIN PANEL ---
        private void cmbAdminPriceStadium_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAdminPricesGrid();
        }

        private void LoadAdminPricesGrid()
        {
            if (cmbAdminPriceStadium.SelectedValue is int sid)
            {
                dgvAdminPrices.DataSource = null;
                dgvAdminPrices.DataSource = _repo.GetPricesByStadium(sid);
                FormatPriceColumns(dgvAdminPrices);
            }
        }

        private void dgvAdminPrices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAdminPrices.Rows[e.RowIndex].DataBoundItem is StadiumPriceDto dto)
            {
                _selectedStadiumPriceId = dto.StadiumPriceId;
                txtNewSlotPrice.Text = dto.Price.ToString("0.00");
            }
        }

        private void btnUpdatePrice_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedStadiumPriceId <= 0)
                {
                    MessageBox.Show("Yeniləmək üçün cədvəldən saat sətrini seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtNewSlotPrice.Text.Trim(), out decimal newPrice) || newPrice <= 0)
                {
                    MessageBox.Show("Qiymət 0-dan böyük ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _repo.UpdateStadiumPrice(_selectedStadiumPriceId, newPrice);
                MessageBox.Show("Saat qiyməti yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAdminPricesGrid();
                LoadPricesGrid();
                UpdateAutoPriceLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvStadiums_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvStadiums.Rows[e.RowIndex].DataBoundItem is Stadium s)
            {
                _selectedStadiumId = s.StadiumId;
                txtStName.Text = s.Name;
                txtStDistrict.Text = s.District;
                cmbStFieldType.SelectedItem = s.FieldType;
                txtStBasePrice.Text = s.BasePrice.ToString("0.00");
            }
        }

        private void btnAddStadium_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStName.Text) || string.IsNullOrWhiteSpace(txtStDistrict.Text))
                {
                    MessageBox.Show("Stadion adı və rayonu doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtStBasePrice.Text.Trim(), out decimal basePrice) || basePrice <= 0)
                {
                    MessageBox.Show("Baza qiymət 0-dan böyük ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _repo.AddStadium(new Stadium
                {
                    Name = txtStName.Text.Trim(),
                    District = txtStDistrict.Text.Trim(),
                    FieldType = cmbStFieldType.SelectedItem.ToString(),
                    BasePrice = basePrice
                });

                txtStName.Clear();
                txtStDistrict.Clear();
                txtStBasePrice.Clear();
                MessageBox.Show("Yeni stadion və bütün saat tarifləri SSMS-ə avtomatik əlavə edildi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdateStadium_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedStadiumId <= 0)
                {
                    MessageBox.Show("Yeniləmək üçün stadion seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtStBasePrice.Text.Trim(), out decimal basePrice) || basePrice <= 0)
                {
                    MessageBox.Show("Baza qiymət 0-dan böyük ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _repo.UpdateStadium(new Stadium
                {
                    StadiumId = _selectedStadiumId,
                    Name = txtStName.Text.Trim(),
                    District = txtStDistrict.Text.Trim(),
                    FieldType = cmbStFieldType.SelectedItem.ToString(),
                    BasePrice = basePrice
                });

                MessageBox.Show("Stadion məlumatları yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteStadium_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedStadiumId <= 0)
                {
                    MessageBox.Show("Silmək üçün stadion seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Seçilmiş stadionu silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _repo.DeleteStadium(_selectedStadiumId);
                    _selectedStadiumId = 0;
                    MessageBox.Show("Stadion silindi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu stadionun aktiv bronları olduğu üçün silinə bilməz: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
