using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraVerticalGrid;
using SmartAgri.Business;
using SmartAgri.Entities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartAgri.UI
{
    public partial class DashBoardRibbonForm : RibbonForm
    {
        private readonly GreenhouseManager _greenhouseManager;
        private readonly GeminiAiService _aiService;
        private int _selectedGreenhouseId = 0;

        private GridControl gridControl1 = null!;
        private GridView gridView1 = null!;
        private TextEdit txtGreenhouseName = null!;
        private TextEdit txtLocation = null!;
        private LabelControl lblSelectedGreenhouse = null!;
        private MemoEdit memoAiResult = null!;
        private BarButtonItem? _aiBarButton;
        private SpinEdit txtTargetTemp = null!;
        public DashBoardRibbonForm()
        {
            InitializeComponent();

            _greenhouseManager = new GreenhouseManager();
            _aiService = new GeminiAiService();

            Text = "Akıllı Tarım ve Sera Yönetim Otomasyonu - Dashboard";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            SetupComponents();
            WireRibbonEvents();
        }

        private void SetupComponents()
        {
            // Sağ panel: AI danışman paneli
            var aiPanel = new PanelControl
            {
                Dock = DockStyle.Right,
                Width = 340,
                Padding = new Padding(12)
            };

            var lblAiTitle = new LabelControl
            {
                Text = "Akıllı Sera Asistanı (Gemini AI Önerileri):",
                Dock = DockStyle.Top,
                Height = 24
            };
            lblAiTitle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            lblSelectedGreenhouse = new LabelControl
            {
                Text = "Seçili Sera: Yok",
                Dock = DockStyle.Top,
                Height = 24,
                Padding = new Padding(0, 2, 0, 6)
            };
            lblSelectedGreenhouse.Appearance.ForeColor = Color.DimGray;

            memoAiResult = new MemoEdit
            {
                Dock = DockStyle.Fill,
                Text = "Tablodan bir sera seçip 'AI ile Analiz Et' butonuna tıklayın..."
            };
            memoAiResult.Properties.ReadOnly = true;

            aiPanel.Controls.Add(memoAiResult);
            aiPanel.Controls.Add(lblSelectedGreenhouse);
            aiPanel.Controls.Add(lblAiTitle);

            // Ortadaki GridControl ve GridView
            gridControl1 = new GridControl { Dock = DockStyle.Fill };
            gridView1 = new GridView(gridControl1);
            gridControl1.MainView = gridView1;
            gridControl1.ViewCollection.Add(gridView1);
            gridControl1.Click += gridControl1_Click;

            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.RowHeight = 28;
            gridView1.OptionsBehavior.Editable = false;

            // Üst giriş şeridi
            var inputBar = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(10, 8, 10, 6)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));      // Sera Adı
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));  // txtGreenhouseName
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));      // Konum
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));  // txtLocation
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));      // Hedef °C
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));  // txtTargetTemp

            var lblName = new LabelControl
            {
                Text = "Sera Adı:",
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 8, 0)
            };

            txtGreenhouseName = new TextEdit
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 16, 2)
            };
            txtGreenhouseName.Properties.NullValuePrompt = "Örn: A Blok Sera";

            var lblLoc = new LabelControl
            {
                Text = "Konum:",
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 8, 0)
            };

            txtLocation = new TextEdit
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 16, 2)
            };
            txtLocation.Properties.NullValuePrompt = "Örn: Merkez Kampüs";

            var lblTemp = new LabelControl
            {
                Text = "Hedef °C:",
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 0, 8, 0)
            };

            txtTargetTemp = new SpinEdit
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 2)
            };
            txtTargetTemp.Enabled = true;
            txtTargetTemp.Properties.ReadOnly = false;
            txtTargetTemp.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            txtTargetTemp.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            txtTargetTemp.Properties.Mask.EditMask = "n1";
            txtTargetTemp.Properties.Mask.UseMaskAsDisplayFormat = true;
            txtTargetTemp.Properties.MinValue = -10;
            txtTargetTemp.Properties.MaxValue = 60;
            txtTargetTemp.Properties.Increment = 0.5M;

            layout.Controls.Add(lblName, 0, 0);
            layout.Controls.Add(txtGreenhouseName, 1, 0);
            layout.Controls.Add(lblLoc, 2, 0);
            layout.Controls.Add(txtLocation, 3, 0);
            layout.Controls.Add(lblTemp, 4, 0);
            layout.Controls.Add(txtTargetTemp, 5, 0);

            inputBar.Controls.Add(layout);

            // Sol dikey menü (referanstaki yan panelin modern karşılığı)
            var navPanel = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 210,
                Padding = new Padding(10)
            };
            navPanel.Appearance.BackColor = Color.FromArgb(32, 34, 37);
            navPanel.Appearance.Options.UseBackColor = true;

            var lblNavTitle = new LabelControl
            {
                Text = "HIZLI ERİŞİM",
                Dock = DockStyle.Top,
                Height = 28
            };
            lblNavTitle.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblNavTitle.Appearance.ForeColor = Color.FromArgb(245, 158, 11); // Amber vurgu

            SimpleButton CreateNavButton(string text, EventHandler onClick)
            {
                var btn = new SimpleButton
                {
                    Text = text,
                    Dock = DockStyle.Top,
                    Height = 38,
                    Margin = new Padding(0, 4, 0, 4)
                };
                btn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                btn.Click += onClick;
                return btn;
            }

            var btnNavPdf = CreateNavButton("📄  PDF Rapor Al", btnExportPdf_Click);
            var btnNavAi = CreateNavButton("✨  AI Analiz", btnAiAnalyze_Click);
            var btnNavList = CreateNavButton("🌿  Seraları Listele", simpleButton1_Click);

            // Dock.Top ters sırada yığılır; en üstte "Seraları Listele" kalması için:
            navPanel.Controls.Add(btnNavPdf);
            navPanel.Controls.Add(btnNavAi);
            navPanel.Controls.Add(btnNavList);
            navPanel.Controls.Add(lblNavTitle);

            // Dock sırası (RibbonControl Designer'da Top ise):
            Controls.Add(gridControl1);
            Controls.Add(aiPanel);
            Controls.Add(inputBar);
            Controls.Add(navPanel);
        }

        private void WireRibbonEvents()
        {
            // Designer'daki BarButtonItem adlarıyla birebir eşleştir
            bbiList.ItemClick += (_, _) => simpleButton1_Click(null, EventArgs.Empty);
            bbiAdd.ItemClick += (_, _) => btnSave_Click(null, EventArgs.Empty);
            bbiUpdate.ItemClick += (_, _) => btnUpdate_Click(null, EventArgs.Empty);
            bbiDelete.ItemClick += (_, _) => btnDelete_Click(null, EventArgs.Empty);

            _aiBarButton = bbiAiAnalyze;
            bbiAiAnalyze.ItemClick += (_, _) => btnAiAnalyze_Click(null, EventArgs.Empty);
            bbiExportPdf.ItemClick += (_, _) => btnExportPdf_Click(null, EventArgs.Empty);
        }

        private void RefreshGrid()
        {
            gridControl1.DataSource = _greenhouseManager.GetAllGreenhouses();
            gridControl1.RefreshDataSource();
        }

        private void simpleButton1_Click(object? sender, EventArgs e)
        {
            try
            {
                var list = _greenhouseManager.GetAllGreenhouses();
                if (list.Count == 0)
                {
                    _greenhouseManager.AddGreenhouse(new Greenhouse
                    {
                        Name = "A Blok Otomatik Sera",
                        Location = "Merkez Kampüs"
                    });
                }
                RefreshGrid();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veriler çekilirken bir hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                string name = txtGreenhouseName.Text.Trim();
                string location = txtLocation.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(location))
                {
                    XtraMessageBox.Show("Sera adı ve konum alanları boş bırakılamaz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _greenhouseManager.AddGreenhouse(new Greenhouse
                {
                    Name = name,
                    Location = location,
                    TargetTemperature = Convert.ToDouble(txtTargetTemp.Value)
                });

                txtGreenhouseName.Text = string.Empty;
                txtLocation.Text = string.Empty;
                txtTargetTemp.Value = 0;
                RefreshGrid();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Ekleme sırasında bir hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridControl1_Click(object? sender, EventArgs e)
        {
            if (gridView1.GetFocusedRow() is Greenhouse selected)
            {
                _selectedGreenhouseId = selected.Id;
                txtGreenhouseName.Text = selected.Name;
                txtLocation.Text = selected.Location;
                txtTargetTemp.Value = Convert.ToDecimal(selected.TargetTemperature);
                lblSelectedGreenhouse.Text = $"Seçili Sera: {selected.Name} (#{selected.Id})";
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedGreenhouseId == 0)
                {
                    XtraMessageBox.Show("Lütfen tablodan güncellemek istediğiniz bir sera seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string name = txtGreenhouseName.Text.Trim();
                string location = txtLocation.Text.Trim();
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(location))
                {
                    XtraMessageBox.Show("Sera adı ve konum alanları boş bırakılamaz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var updated = new Greenhouse
                {
                    Id = _selectedGreenhouseId,
                    Name = name,
                    Location = location,
                    TargetTemperature = Convert.ToDouble(txtTargetTemp.Value)
                };

                if (_greenhouseManager.UpdateGreenhouse(updated))
                {
                    XtraMessageBox.Show("Sera başarıyla güncellendi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    _selectedGreenhouseId = 0;
                    txtGreenhouseName.Text = string.Empty;
                    txtLocation.Text = string.Empty;
                    txtTargetTemp.Value = 0;
                    lblSelectedGreenhouse.Text = "Seçili Sera: Yok";
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Güncelleme sırasında bir hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (gridView1.GetFocusedRow() is not Greenhouse selected)
                {
                    XtraMessageBox.Show("Lütfen silmek istediğiniz serayı tablodan seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirm = XtraMessageBox.Show(
                    $"'{selected.Name}' adlı serayı silmek istediğinize emin misiniz?",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes && _greenhouseManager.DeleteGreenhouse(selected.Id))
                {
                    XtraMessageBox.Show("Sera başarıyla silindi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Silme işlemi sırasında bir hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAiAnalyze_Click(object? sender, EventArgs e)
        {
            try
            {
                if (gridView1.GetFocusedRow() is not Greenhouse selected)
                {
                    XtraMessageBox.Show("Lütfen analiz etmek istediğiniz serayı tablodan seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_aiBarButton != null) _aiBarButton.Enabled = false;
                memoAiResult.Text = $"'{selected.Name}' verileri Gemini AI tarafından analiz ediliyor, lütfen bekleyin...";

                memoAiResult.Text = await _aiService.GetGreenhouseAdviceAsync(selected);
            }
            catch (Exception ex)
            {
                memoAiResult.Text = "Analiz başarısız oldu.";
                XtraMessageBox.Show("Yapay zeka analizi sırasında hata oluştu:\n" + ex.Message, "AI Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_aiBarButton != null) _aiBarButton.Enabled = true;
            }
        }

        private void btnExportPdf_Click(object? sender, EventArgs e)
        {
            try
            {
                if (gridControl1.DataSource == null)
                {
                    XtraMessageBox.Show("PDF çıktısı almak için önce seraları listeleyin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var dialog = new SaveFileDialog
                {
                    Filter = "PDF Dosyası (*.pdf)|*.pdf",
                    FileName = "Sera_Raporu.pdf",
                    Title = "Sera Raporunu PDF Olarak Kaydet"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    gridControl1.ExportToPdf(dialog.FileName);
                    XtraMessageBox.Show($"PDF raporu başarıyla oluşturuldu:\n{dialog.FileName}", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("PDF dışa aktarma hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}