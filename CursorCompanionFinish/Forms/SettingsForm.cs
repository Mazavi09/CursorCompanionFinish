
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Models = CursorCompanionFinish.Models;

namespace CursorCompanionFinish
{
    public partial class SettingsForm : Form
    {
        private Models.Settings _settings;

        // Настройки поведения
        private NumericUpDown numIdleTimeout;
        private CheckBox cbFreeRoam;
        private TrackBar trackRoamSpeed;
        private CheckBox cbAutoReturn;
        private CheckBox cbMinimizeToTray;
        private CheckBox cbEnableSounds;
        private CheckBox cbReactToClicks;
        private Label lblExploreWait;
        private NumericUpDown numExploreWait;

        // Ползунки зоны отдыха
        private TrackBar trackPosX;
        private TrackBar trackPosY;
        private TrackBar trackWidth;
        private TrackBar trackHeight;

        // Значения ползунков
        private Label lblPosXValue;
        private Label lblPosYValue;
        private Label lblWidthValue;
        private Label lblHeightValue;

        // Предпросмотр
        private CheckBox cbShowRestZonePreview;
        private RestZonePreviewForm _restZonePreview;

        // Размеры основного экрана
        private int screenWidth;
        private int screenHeight;

        public SettingsForm(Models.Settings settings)
        {
            _settings = settings;

            screenWidth = Screen.PrimaryScreen.Bounds.Width;
            screenHeight = Screen.PrimaryScreen.Bounds.Height;

            InitializeUI();
            LoadSettingsToUI();

            this.FormClosed += (s, e) =>
            {
                CloseRestZonePreview();
            };

            Program.SetIconForForm(this);
        }

        // ========== СОЗДАНИЕ ИНТЕРФЕЙСА ==========

        private void InitializeUI()
        {
            // --- ОКНО ---
            this.Text = "Cursor Companion — Настройки";
            this.Size = new Size(550, 850);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(255, 243, 158);

            // --- ЗАГОЛОВОК 1 ---
            Label lblTitle1 = new Label();
            lblTitle1.Text = "⚙ НАСТРОЙКИ ПОВЕДЕНИЯ";
            lblTitle1.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle1.ForeColor = Color.FromArgb(255, 103, 168);
            lblTitle1.Location = new Point(20, 20);
            lblTitle1.AutoSize = true;
            this.Controls.Add(lblTitle1);

            // --- АВТОВОЗВРАТ ---
            cbAutoReturn = new CheckBox();
            cbAutoReturn.Text = "Автоматически возвращаться на место отдыха";
            cbAutoReturn.Checked = false;
            cbAutoReturn.ForeColor = Color.FromArgb(44, 62, 80);
            cbAutoReturn.Location = new Point(40, 70);
            cbAutoReturn.AutoSize = true;
            this.Controls.Add(cbAutoReturn);

            // --- ТАЙМАУТ БЕЗДЕЙСТВИЯ ---
            Label lblIdle = new Label();
            lblIdle.Text = "Время до сна (секунд):";
            lblIdle.ForeColor = Color.FromArgb(44, 62, 80);
            lblIdle.Location = new Point(40, 110);
            lblIdle.AutoSize = true;
            this.Controls.Add(lblIdle);

            numIdleTimeout = new NumericUpDown();
            numIdleTimeout.Minimum = 5;
            numIdleTimeout.Maximum = 60;
            numIdleTimeout.Value = Math.Max(5, Math.Min(_settings.IdleTimeout, 60));
            numIdleTimeout.Location = new Point(280, 108);
            numIdleTimeout.Width = 100;
            numIdleTimeout.BackColor = Color.White;
            numIdleTimeout.ForeColor = Color.FromArgb(44, 62, 80);
            this.Controls.Add(numIdleTimeout);

            // --- СВОБОДНОЕ ИССЛЕДОВАНИЕ ---
            cbFreeRoam = new CheckBox();
            cbFreeRoam.Text = "Режим свободного исследования";
            cbFreeRoam.Checked = true;
            cbFreeRoam.ForeColor = Color.FromArgb(44, 62, 80);
            cbFreeRoam.Location = new Point(40, 150);
            cbFreeRoam.AutoSize = true;
            this.Controls.Add(cbFreeRoam);

            // --- ВРЕМЯ ДО ИССЛЕДОВАНИЯ ---
            lblExploreWait = new Label();
            lblExploreWait.Text = "Время до исследования (сек):";
            lblExploreWait.ForeColor = Color.FromArgb(44, 62, 80);
            lblExploreWait.Location = new Point(40, 190);
            lblExploreWait.AutoSize = true;
            this.Controls.Add(lblExploreWait);

            numExploreWait = new NumericUpDown();
            numExploreWait.Minimum = 5;
            numExploreWait.Maximum = 60;
            numExploreWait.Value = Math.Max(5, Math.Min(_settings.ExploreWaitTime, 60));
            numExploreWait.Location = new Point(280, 188);
            numExploreWait.Width = 100;
            numExploreWait.BackColor = Color.White;
            numExploreWait.ForeColor = Color.FromArgb(44, 62, 80);
            this.Controls.Add(numExploreWait);

            // --- СКОРОСТЬ ИССЛЕДОВАНИЯ ---
            Label lblSpeed = new Label();
            lblSpeed.Text = "Скорость исследования:";
            lblSpeed.ForeColor = Color.FromArgb(44, 62, 80);
            lblSpeed.Location = new Point(40, 230);
            lblSpeed.AutoSize = true;
            this.Controls.Add(lblSpeed);

            trackRoamSpeed = new TrackBar();
            trackRoamSpeed.Minimum = 1;
            trackRoamSpeed.Maximum = 100;
            trackRoamSpeed.Value = Math.Max(1, Math.Min(_settings.RoamSpeed, 100));
            trackRoamSpeed.TickFrequency = 5;
            trackRoamSpeed.SmallChange = 1;
            trackRoamSpeed.LargeChange = 5;
            trackRoamSpeed.Location = new Point(255, 225);
            trackRoamSpeed.Width = 150;
            trackRoamSpeed.BackColor = this.BackColor;
            this.Controls.Add(trackRoamSpeed);

            // --- ЛИНИЯ 1 ---
            Panel line1 = new Panel();
            line1.Size = new Size(500, 2);
            line1.Location = new Point(20, 270);
            line1.BackColor = Color.FromArgb(154, 75, 255);
            this.Controls.Add(line1);

            // --- ЗАГОЛОВОК 2 ---
            Label lblTitle2 = new Label();
            lblTitle2.Text = "⚙ НАСТРОЙКИ ПРИЛОЖЕНИЯ";
            lblTitle2.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle2.ForeColor = Color.FromArgb(255, 103, 168);
            lblTitle2.Location = new Point(20, 295);
            lblTitle2.AutoSize = true;
            this.Controls.Add(lblTitle2);

            // --- СВОРАЧИВАНИЕ В ТРЕЙ ---
            cbMinimizeToTray = new CheckBox();
            cbMinimizeToTray.Text = "Сворачивать в трей при активации";
            cbMinimizeToTray.Checked = false;
            cbMinimizeToTray.ForeColor = Color.FromArgb(44, 62, 80);
            cbMinimizeToTray.Location = new Point(40, 335);
            cbMinimizeToTray.AutoSize = true;
            this.Controls.Add(cbMinimizeToTray);

            // --- ЗВУКИ ---
            cbEnableSounds = new CheckBox();
            cbEnableSounds.Text = "/В РАЗРАБОТКЕ: Включить звуковые эффекты/";
            cbEnableSounds.Checked = _settings.EnableSounds;
            cbEnableSounds.ForeColor = Color.FromArgb(44, 62, 80);
            cbEnableSounds.Location = new Point(40, 365);
            cbEnableSounds.AutoSize = true;
            this.Controls.Add(cbEnableSounds);

            // --- РЕАКЦИЯ НА КЛИКИ ---
            cbReactToClicks = new CheckBox();
            cbReactToClicks.Text = "/В РАЗРАБОТКЕ: Реагировать на клики мыши/";
            cbMinimizeToTray.Checked = false;
            cbReactToClicks.ForeColor = Color.FromArgb(44, 62, 80);
            cbReactToClicks.Location = new Point(40, 395);
            cbReactToClicks.AutoSize = true;
            this.Controls.Add(cbReactToClicks);

            // --- ЛИНИЯ 2 ---
            Panel line2 = new Panel();
            line2.Size = new Size(500, 2);
            line2.Location = new Point(20, 430);
            line2.BackColor = Color.FromArgb(154, 75, 255);
            this.Controls.Add(line2);

            // --- ЗАГОЛОВОК ЗОНЫ ОТДЫХА ---
            Label lblTitle3 = new Label();
            lblTitle3.Text = "🛏 НАСТРОЙКИ ЗОНЫ ОТДЫХА";
            lblTitle3.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle3.ForeColor = Color.FromArgb(255, 103, 168);
            lblTitle3.Location = new Point(20, 455);
            lblTitle3.AutoSize = true;
            this.Controls.Add(lblTitle3);

            // --- ПОЛЗУНКИ ---

            int maxWidth = Math.Min(1000, screenWidth);
            int maxHeight = Math.Min(1000, screenHeight);

            int initialWidth = Math.Max(50,
                Math.Min(_settings.RestZoneWidth, maxWidth));

            int initialHeight = Math.Max(50,
                Math.Min(_settings.RestZoneHeight, maxHeight));

            int initialX = Math.Max(0,
                Math.Min(_settings.RestZoneX, screenWidth - initialWidth));

            int initialY = Math.Max(0,
                Math.Min(_settings.RestZoneY, screenHeight - initialHeight));

            CreateSliderRow(
                "Положение по горизонтали (X):",
                0,
                Math.Max(1, screenWidth - initialWidth),
                initialX,
                490,
                out trackPosX,
                out lblPosXValue
            );

            CreateSliderRow(
                "Положение по вертикали (Y):",
                0,
                Math.Max(1, screenHeight - initialHeight),
                initialY,
                550,
                out trackPosY,
                out lblPosYValue
            );

            CreateSliderRow(
                "Ширина зоны:",
                50,
                maxWidth,
                initialWidth,
                610,
                out trackWidth,
                out lblWidthValue
            );

            CreateSliderRow(
                "Высота зоны:",
                50,
                maxHeight,
                initialHeight,
                670,
                out trackHeight,
                out lblHeightValue
            );

            // Обновление допустимых координат при изменении размеров.
            trackWidth.ValueChanged += (s, e) =>
            {
                UpdatePositionSliderRanges();
                UpdateSliderLabels();
                UpdateRestZonePreview();
            };

            trackHeight.ValueChanged += (s, e) =>
            {
                UpdatePositionSliderRanges();
                UpdateSliderLabels();
                UpdateRestZonePreview();
            };

            trackPosX.ValueChanged += (s, e) =>
            {
                UpdateSliderLabels();
                UpdateRestZonePreview();
            };

            trackPosY.ValueChanged += (s, e) =>
            {
                UpdateSliderLabels();
                UpdateRestZonePreview();
            };

            // --- ГАЛОЧКА ПРЕДПРОСМОТРА ---
            cbShowRestZonePreview = new CheckBox();
            cbShowRestZonePreview.Text =
                "Включить отображение зоны отдыха для настройки размера";
            cbShowRestZonePreview.ForeColor = Color.FromArgb(44, 62, 80);
            cbShowRestZonePreview.Location = new Point(40, 730);
            cbShowRestZonePreview.AutoSize = true;
            cbShowRestZonePreview.Checked = false;

            cbShowRestZonePreview.CheckedChanged += (s, e) =>
            {
                if (cbShowRestZonePreview.Checked)
                    UpdateRestZonePreview();
                else
                    CloseRestZonePreview();
            };

            this.Controls.Add(cbShowRestZonePreview);

            // --- КНОПКА ПРИМЕНИТЬ ---
            Button btnApplyToPet = new Button();
            btnApplyToPet.Text = "Применить к питомцу";
            btnApplyToPet.Size = new Size(200, 35);
            btnApplyToPet.Location = new Point(10, 765);
            btnApplyToPet.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnApplyToPet.BackColor = Color.FromArgb(154, 75, 255);
            btnApplyToPet.ForeColor = Color.White;
            btnApplyToPet.FlatStyle = FlatStyle.Flat;
            btnApplyToPet.FlatAppearance.BorderSize = 0;
            btnApplyToPet.Cursor = Cursors.Hand;
            MakeButtonRounded(btnApplyToPet, 18);
            btnApplyToPet.Click += (s, e) => ApplyToCurrentPet();
            this.Controls.Add(btnApplyToPet);

            // --- КНОПКА СОХРАНИТЬ ---
            Button btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Size = new Size(110, 35);
            btnSave.Location = new Point(300, 765);
            btnSave.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSave.BackColor = Color.FromArgb(59, 200, 207);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            MakeButtonRounded(btnSave, 18);
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // --- КНОПКА ОТМЕНА ---
            Button btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Size = new Size(100, 35);
            btnCancel.Location = new Point(420, 765);
            btnCancel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCancel.BackColor = Color.FromArgb(254, 185, 182);
            btnCancel.ForeColor = Color.FromArgb(44, 62, 80);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            MakeButtonRounded(btnCancel, 18);
            btnCancel.Click += (s, e) =>
                this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancel);

            UpdateSliderLabels();
        }

        // ========== СОЗДАНИЕ ОДНОГО ПОЛЗУНКА ==========


        private void CreateSliderRow(
     string title,
     int minimum,
     int maximum,
     int value,
     int y,
     out TrackBar trackBar,
     out Label valueLabel)
        {
            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.ForeColor = Color.FromArgb(44, 62, 80);
            titleLabel.Location = new Point(40, y + 5);
            titleLabel.Size = new Size(190, 25);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(titleLabel);

            // Пустая заглушка, чтобы не менять сигнатуру метода
            valueLabel = new Label();

            trackBar = new TrackBar();
            trackBar.Minimum = minimum;
            trackBar.Maximum = Math.Max(minimum, maximum);
            trackBar.Value = Math.Max(minimum,
                Math.Min(value, trackBar.Maximum));

            trackBar.Location = new Point(235, y);
            trackBar.Width = 275;
            trackBar.Height = 40;

            trackBar.TickFrequency = Math.Max(
                1,
                (trackBar.Maximum - trackBar.Minimum) / 10
            );

            trackBar.SmallChange = 1;
            trackBar.LargeChange = Math.Max(
                1,
                (trackBar.Maximum - trackBar.Minimum) / 10
            );

            trackBar.BackColor = this.BackColor;

            this.Controls.Add(trackBar);
        }


        // ========== ОГРАНИЧЕНИЯ КООРДИНАТ ==========

        private void UpdatePositionSliderRanges()
        {
            if (trackPosX == null || trackPosY == null ||
                trackWidth == null || trackHeight == null)
                return;

            int maxX = Math.Max(0, screenWidth - trackWidth.Value);
            int maxY = Math.Max(0, screenHeight - trackHeight.Value);

            trackPosX.Maximum = Math.Max(1, maxX);
            trackPosY.Maximum = Math.Max(1, maxY);

            if (trackPosX.Value > maxX)
                trackPosX.Value = maxX;

            if (trackPosY.Value > maxY)
                trackPosY.Value = maxY;
        }

        // ========== ОБНОВЛЕНИЕ ЧИСЛОВЫХ ЗНАЧЕНИЙ ==========

        private void UpdateSliderLabels()
        {
            if (trackPosX == null)
                return;

            lblPosXValue.Text = trackPosX.Value.ToString();
            lblPosYValue.Text = trackPosY.Value.ToString();
            lblWidthValue.Text = trackWidth.Value + " px";
            lblHeightValue.Text = trackHeight.Value + " px";
        }

        // ========== ПРЕДПРОСМОТР ЗОНЫ ОТДЫХА ==========

        private void UpdateRestZonePreview()
        {
            if (cbShowRestZonePreview == null ||
                !cbShowRestZonePreview.Checked)
                return;

            if (_restZonePreview == null || _restZonePreview.IsDisposed)
                _restZonePreview = new RestZonePreviewForm();

            _restZonePreview.UpdateZone(
                trackPosX.Value,
                trackPosY.Value,
                trackWidth.Value,
                trackHeight.Value
            );

            if (!_restZonePreview.Visible)
            {
                _restZonePreview.Show();
                this.BringToFront();
            }
        }

        private void CloseRestZonePreview()
        {
            if (_restZonePreview != null)
            {
                if (!_restZonePreview.IsDisposed)
                {
                    _restZonePreview.Close();
                    _restZonePreview.Dispose();
                }

                _restZonePreview = null;
            }
        }

        // ========== ЗАКРУГЛЕНИЕ КНОПОК ==========

        private void MakeButtonRounded(Button button, int radius)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            var path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(button.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(button.Width - radius,
                button.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, button.Height - radius,
                radius, radius, 90, 90);
            path.CloseFigure();

            button.Region = new Region(path);

            button.SizeChanged += (s, e) =>
            {
                var btn = s as Button;
                if (btn == null) return;

                var newPath = new GraphicsPath();
                newPath.AddArc(0, 0, radius, radius, 180, 90);
                newPath.AddArc(btn.Width - radius, 0,
                    radius, radius, 270, 90);
                newPath.AddArc(btn.Width - radius,
                    btn.Height - radius, radius, radius, 0, 90);
                newPath.AddArc(0, btn.Height - radius,
                    radius, radius, 90, 90);
                newPath.CloseFigure();

                btn.Region = new Region(newPath);
            };
        }

        // ========== ЗАГРУЗКА И СОХРАНЕНИЕ ==========

        private void LoadSettingsToUI()
        {
            // Значения уже загружены при создании элементов.
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveUIToSettings();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void SaveUIToSettings()
        {
            _settings.IdleTimeout = (int)numIdleTimeout.Value;
            _settings.AutoReturnToBase = cbAutoReturn.Checked;
            _settings.FreeRoamEnabled = cbFreeRoam.Checked;
            _settings.RoamSpeed = trackRoamSpeed.Value;

            _settings.MinimizeToTray = cbMinimizeToTray.Checked;
            _settings.EnableSounds = cbEnableSounds.Checked;
            _settings.ReactToClicks = cbReactToClicks.Checked;

            _settings.RestZoneX = trackPosX.Value;
            _settings.RestZoneY = trackPosY.Value;
            _settings.RestZoneWidth = trackWidth.Value;
            _settings.RestZoneHeight = trackHeight.Value;

            _settings.ExploreWaitTime = (int)numExploreWait.Value;

            Debug.WriteLine(
                "Settings Saved: " +
                $"X={_settings.RestZoneX}, " +
                $"Y={_settings.RestZoneY}, " +
                $"Width={_settings.RestZoneWidth}, " +
                $"Height={_settings.RestZoneHeight}"
            );
        }

        // ========== ПРИМЕНЕНИЕ К ПИТОМЦУ ==========

        private void ApplyToCurrentPet()
        {
            MainForm mainForm =
                Application.OpenForms["MainForm"] as MainForm;

            if (mainForm != null)
            {
                SaveUIToSettings();

                mainForm.ApplyRestZoneSettings(
                    _settings.RestZoneX,
                    _settings.RestZoneY,
                    _settings.RestZoneWidth,
                    _settings.RestZoneHeight
                );

                MessageBox.Show(
                    "Настройки зоны отдыха применены к текущему питомцу!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    "Главное окно не найдено. Настройки будут применены при следующем запуске питомца.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        public Models.Settings GetSettings()
        {
            return _settings;
        }
    }
}
