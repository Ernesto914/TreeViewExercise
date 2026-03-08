namespace TreeViewExercise
{
    partial class frmTreeView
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
            tvTextRapresentation = new TreeView();
            lblTitle = new Label();
            txtFilePath = new TextBox();
            lblFilePath = new Label();
            btnConvert = new Button();
            SuspendLayout();
            // 
            // tvTextRapresentation
            // 
            tvTextRapresentation.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tvTextRapresentation.Location = new Point(12, 114);
            tvTextRapresentation.Name = "tvTextRapresentation";
            tvTextRapresentation.Size = new Size(532, 339);
            tvTextRapresentation.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Cambria", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 43);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "TREE VIEW";
            // 
            // txtFilePath
            // 
            txtFilePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFilePath.Location = new Point(102, 84);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(326, 23);
            txtFilePath.TabIndex = 2;
            // 
            // lblFilePath
            // 
            lblFilePath.AutoSize = true;
            lblFilePath.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFilePath.Location = new Point(12, 88);
            lblFilePath.Name = "lblFilePath";
            lblFilePath.Size = new Size(84, 15);
            lblFilePath.TabIndex = 3;
            lblFilePath.Text = "Insert file path";
            // 
            // btnConvert
            // 
            btnConvert.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.Location = new Point(434, 84);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(110, 23);
            btnConvert.TabIndex = 4;
            btnConvert.Text = "CONVERT";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // frmTreeView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(556, 465);
            Controls.Add(btnConvert);
            Controls.Add(lblFilePath);
            Controls.Add(txtFilePath);
            Controls.Add(lblTitle);
            Controls.Add(tvTextRapresentation);
            Name = "frmTreeView";
            Load += frmTreeView_Load;
            SizeChanged += frmTreeView_SizeChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView tvTextRapresentation;
        private Label lblTitle;
        private TextBox txtFilePath;
        private Label lblFilePath;
        private Button btnConvert;
    }
}
