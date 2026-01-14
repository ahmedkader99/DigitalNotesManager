namespace DigitalNotesManager
{
    partial class NoteEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NoteEditor));
            btnSave = new Button();
            txtTitle = new TextBox();
            rtb = new RichTextBox();
            cmbCategory = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            Title = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnUnderline = new Button();
            btnItalic = new Button();
            btnBold = new Button();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Peru;
            btnSave.FlatStyle = FlatStyle.Popup;
            btnSave.Location = new Point(341, 447);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(227, 90);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(330, 27);
            txtTitle.TabIndex = 1;
            // 
            // rtb
            // 
            rtb.Location = new Point(227, 154);
            rtb.Name = "rtb";
            rtb.Size = new Size(330, 120);
            rtb.TabIndex = 2;
            rtb.Text = "";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(227, 339);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(330, 28);
            cmbCategory.TabIndex = 3;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(227, 386);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(330, 27);
            dateTimePicker1.TabIndex = 4;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.BackColor = Color.Peru;
            Title.Font = new Font("Segoe UI", 12F);
            Title.Location = new Point(49, 90);
            Title.Name = "Title";
            Title.Size = new Size(49, 28);
            Title.TabIndex = 5;
            Title.Text = "Title";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Peru;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(49, 151);
            label2.Name = "label2";
            label2.Size = new Size(82, 28);
            label2.TabIndex = 6;
            label2.Text = "Content";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Peru;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(49, 344);
            label3.Name = "label3";
            label3.Size = new Size(92, 28);
            label3.TabIndex = 7;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Peru;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(45, 390);
            label4.Name = "label4";
            label4.Size = new Size(141, 28);
            label4.TabIndex = 8;
            label4.Text = "Reminder Date";
            // 
            // btnUnderline
            // 
            btnUnderline.BackColor = Color.Peru;
            btnUnderline.FlatStyle = FlatStyle.Popup;
            btnUnderline.Font = new Font("Segoe UI", 9F, FontStyle.Underline, GraphicsUnit.Point, 0);
            btnUnderline.Location = new Point(444, 291);
            btnUnderline.Name = "btnUnderline";
            btnUnderline.Size = new Size(103, 29);
            btnUnderline.TabIndex = 9;
            btnUnderline.Text = "Underline";
            btnUnderline.UseVisualStyleBackColor = false;
            btnUnderline.Click += btnUnderline_Click;
            // 
            // btnItalic
            // 
            btnItalic.BackColor = Color.Peru;
            btnItalic.FlatStyle = FlatStyle.Popup;
            btnItalic.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnItalic.Location = new Point(341, 291);
            btnItalic.Name = "btnItalic";
            btnItalic.Size = new Size(103, 29);
            btnItalic.TabIndex = 10;
            btnItalic.Text = "Italic";
            btnItalic.UseVisualStyleBackColor = false;
            btnItalic.Click += btnItalic_Click;
            // 
            // btnBold
            // 
            btnBold.BackColor = Color.Peru;
            btnBold.FlatStyle = FlatStyle.Popup;
            btnBold.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBold.Location = new Point(227, 291);
            btnBold.Name = "btnBold";
            btnBold.Size = new Size(115, 29);
            btnBold.TabIndex = 11;
            btnBold.Text = "Bold";
            btnBold.UseVisualStyleBackColor = false;
            btnBold.Click += button3_Click;
            // 
            // NoteEditor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSeaGreen;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(632, 546);
            Controls.Add(btnBold);
            Controls.Add(btnItalic);
            Controls.Add(btnUnderline);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Title);
            Controls.Add(dateTimePicker1);
            Controls.Add(cmbCategory);
            Controls.Add(rtb);
            Controls.Add(txtTitle);
            Controls.Add(btnSave);
            Name = "NoteEditor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Note Editor";
            Load += NoteEditor_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private TextBox txtTitle;
        private RichTextBox rtb;
        private ComboBox cmbCategory;
        private DateTimePicker dateTimePicker1;
        private Label Title;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnUnderline;
        private Button btnItalic;
        private Button btnBold;
    }
}