using System.Drawing;
using System.Windows.Forms;

namespace pr3_2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel headerPanel;
        private PictureBox logoPictureBox;
        private Label appTitleLabel;
        private FlowLayoutPanel projectsFlowPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new Panel();
            this.logoPictureBox = new PictureBox();
            this.appTitleLabel = new Label();
            this.projectsFlowPanel = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = Color.FromArgb(244, 238, 255);
            this.headerPanel.Controls.Add(this.logoPictureBox);
            this.headerPanel.Controls.Add(this.appTitleLabel);
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Location = new Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new Size(984, 75);

            // logoPictureBox
            this.logoPictureBox.Location = new Point(15, 10);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new Size(55, 55);
            this.logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabStop = false;

            // appTitleLabel
            this.appTitleLabel.AutoSize = true;
            this.appTitleLabel.Font = new Font("Calibri", 16F, FontStyle.Bold);
            this.appTitleLabel.Location = new Point(80, 22);
            this.appTitleLabel.Name = "appTitleLabel";
            this.appTitleLabel.Text = "ТехноСофт — Проекты";

            // projectsFlowPanel
            this.projectsFlowPanel.AutoScroll = true;
            this.projectsFlowPanel.BackColor = Color.White;
            this.projectsFlowPanel.Dock = DockStyle.Fill;
            this.projectsFlowPanel.FlowDirection = FlowDirection.TopDown;
            this.projectsFlowPanel.Location = new Point(0, 75);
            this.projectsFlowPanel.Name = "projectsFlowPanel";
            this.projectsFlowPanel.Padding = new Padding(15, 10, 15, 10);
            this.projectsFlowPanel.Size = new Size(984, 586);
            this.projectsFlowPanel.WrapContents = false;

            // MainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(984, 661);
            this.Controls.Add(this.projectsFlowPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new Font("Calibri", 11F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ТехноСофт — Список проектов";
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
