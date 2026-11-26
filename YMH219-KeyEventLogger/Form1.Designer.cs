namespace YMH219_KeyEventLogger
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            lstEvents = new ListBox();
            txtTestInput = new TextBox();
            btnClear = new Button();
            btnExport = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lstEvents
            // 
            lstEvents.FormattingEnabled = true;
            lstEvents.Location = new Point(12, 12);
            lstEvents.Name = "lstEvents";
            lstEvents.Size = new Size(422, 304);
            lstEvents.TabIndex = 0;
            // 
            // txtTestInput
            // 
            txtTestInput.Location = new Point(563, 127);
            txtTestInput.Name = "txtTestInput";
            txtTestInput.Size = new Size(125, 27);
            txtTestInput.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(49, 369);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(159, 30);
            btnClear.TabIndex = 2;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(315, 370);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(158, 29);
            btnExport.TabIndex = 3;
            btnExport.Text = "TXT Kaydet";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(580, 379);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(108, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Toplam Olay: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnExport);
            Controls.Add(btnClear);
            Controls.Add(txtTestInput);
            Controls.Add(lstEvents);
            KeyPreview = true;
            Name = "Form1";
            Text = "Form1";
            KeyDown += MainForm_KeyDown;
            KeyPress += MainForm_KeyPress;
            KeyUp += MainForm_KeyUp;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstEvents;
        private TextBox txtTestInput;
        private Button btnClear;
        private Button btnExport;
        private Label lblStatus;
    }
}
