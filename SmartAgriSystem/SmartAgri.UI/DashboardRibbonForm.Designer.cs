namespace SmartAgri.UI
{
    public partial class DashBoardRibbonForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashBoardRibbonForm));
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            barButtonItem2 = new DevExpress.XtraBars.BarButtonItem();
            bbiList = new DevExpress.XtraBars.BarButtonItem();
            bbiAdd = new DevExpress.XtraBars.BarButtonItem();
            bbiUpdate = new DevExpress.XtraBars.BarButtonItem();
            bbiDelete = new DevExpress.XtraBars.BarButtonItem();
            bbiAiAnalyze = new DevExpress.XtraBars.BarButtonItem();
            bbiExportPdf = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            SuspendLayout();
            // 
            // ribbon
            // 
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, barButtonItem1, barButtonItem2, bbiList, bbiAdd, bbiUpdate, bbiDelete, bbiAiAnalyze, bbiExportPdf });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 9;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbon.Size = new Size(1033, 193);
            ribbon.StatusBar = ribbonStatusBar;
            // 
            // barButtonItem1
            // 
            barButtonItem1.Caption = "Listele";
            barButtonItem1.Id = 1;
            barButtonItem1.Name = "barButtonItem1";
            // 
            // barButtonItem2
            // 
            barButtonItem2.Caption = "Ekle";
            barButtonItem2.Id = 2;
            barButtonItem2.Name = "barButtonItem2";
            // 
            // bbiList
            // 
            bbiList.Caption = "Listele";
            bbiList.Id = 3;
            bbiList.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bbiList.ImageOptions.SvgImage");
            bbiList.Name = "bbiList";
            // 
            // bbiAdd
            // 
            bbiAdd.Caption = "Ekle";
            bbiAdd.Id = 4;
            bbiAdd.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bbiAdd.ImageOptions.SvgImage");
            bbiAdd.Name = "bbiAdd";
            // 
            // bbiUpdate
            // 
            bbiUpdate.Caption = "Güncelle";
            bbiUpdate.Id = 5;
            bbiUpdate.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bbiUpdate.ImageOptions.SvgImage");
            bbiUpdate.Name = "bbiUpdate";
            // 
            // bbiDelete
            // 
            bbiDelete.Caption = "Sil";
            bbiDelete.Id = 6;
            bbiDelete.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bbiDelete.ImageOptions.SvgImage");
            bbiDelete.Name = "bbiDelete";
            // 
            // bbiAiAnalyze
            // 
            bbiAiAnalyze.Caption = "AI Analiz";
            bbiAiAnalyze.Id = 7;
            bbiAiAnalyze.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bbiAiAnalyze.ImageOptions.SvgImage");
            bbiAiAnalyze.Name = "bbiAiAnalyze";
            // 
            // bbiExportPdf
            // 
            bbiExportPdf.Caption = "PDF Rapor";
            bbiExportPdf.Id = 8;
            bbiExportPdf.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("bbiExportPdf.ImageOptions.SvgImage");
            bbiExportPdf.Name = "bbiExportPdf";
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup2 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Seralar";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(bbiList);
            ribbonPageGroup1.ItemLinks.Add(bbiAdd);
            ribbonPageGroup1.ItemLinks.Add(bbiUpdate);
            ribbonPageGroup1.ItemLinks.Add(bbiDelete);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "Sera İşlemleri";
            // 
            // ribbonPageGroup2
            // 
            ribbonPageGroup2.ItemLinks.Add(bbiAiAnalyze);
            ribbonPageGroup2.ItemLinks.Add(bbiExportPdf);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = "Analiz ve Rapor";
            // 
            // ribbonStatusBar
            // 
            ribbonStatusBar.Location = new Point(0, 528);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbon;
            ribbonStatusBar.Size = new Size(1033, 30);
            // 
            // DashBoardRibbonForm
            // 
            Appearance.BackColor = Color.White;
            Appearance.Options.UseBackColor = true;
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1033, 558);
            Controls.Add(ribbon);
            Controls.Add(ribbonStatusBar);
            Name = "DashBoardRibbonForm";
            Ribbon = ribbon;
            StatusBar = ribbonStatusBar;
            Text = "Akıllı Tarım ve Sera Yönetim Otomasyonu - Dashboard";
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.BarButtonItem barButtonItem2;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.BarButtonItem bbiList;
        private DevExpress.XtraBars.BarButtonItem bbiAdd;
        private DevExpress.XtraBars.BarButtonItem bbiUpdate;
        private DevExpress.XtraBars.BarButtonItem bbiDelete;
        private DevExpress.XtraBars.BarButtonItem bbiAiAnalyze;
        private DevExpress.XtraBars.BarButtonItem bbiExportPdf;
    }
}