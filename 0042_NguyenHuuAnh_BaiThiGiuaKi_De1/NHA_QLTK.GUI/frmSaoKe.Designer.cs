namespace NHA_QLTK.GUI
{
    partial class frmSaoKe
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlTop = new Panel();
            btnXem = new Button();
            cboSoTK = new ComboBox();
            lblSoTK = new Label();
            pnlReportContainer = new Panel();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnXem);
            pnlTop.Controls.Add(cboSoTK);
            pnlTop.Controls.Add(lblSoTK);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(780, 52);
            pnlTop.TabIndex = 0;
            // 
            // lblSoTK
            // 
            lblSoTK.AutoSize = true;
            lblSoTK.Location = new Point(210, 17);
            lblSoTK.Name = "lblSoTK";
            lblSoTK.Size = new Size(37, 15);
            lblSoTK.TabIndex = 0;
            lblSoTK.Text = "Số TK";
            // 
            // cboSoTK
            // 
            cboSoTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSoTK.FormattingEnabled = true;
            cboSoTK.Location = new Point(260, 14);
            cboSoTK.Name = "cboSoTK";
            cboSoTK.Size = new Size(200, 23);
            cboSoTK.TabIndex = 1;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(474, 13);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(80, 26);
            btnXem.TabIndex = 2;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            // 
            // pnlReportContainer
            // 
            pnlReportContainer.Dock = DockStyle.Fill;
            pnlReportContainer.Location = new Point(0, 52);
            pnlReportContainer.Name = "pnlReportContainer";
            pnlReportContainer.Size = new Size(780, 508);
            pnlReportContainer.TabIndex = 1;
            // 
            // frmSaoKe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 560);
            Controls.Add(pnlReportContainer);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(640, 480);
            Name = "frmSaoKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê";
            Load += frmSaoKe_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop = null!;
        private Label lblSoTK = null!;
        private ComboBox cboSoTK = null!;
        private Button btnXem = null!;
        private Panel pnlReportContainer = null!;
    }
}
