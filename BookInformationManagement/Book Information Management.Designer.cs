namespace BookInformationManagement
{
    partial class Book_Information_Management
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
            groupBox1 = new GroupBox();
            data = new DataGridView();
            btnApply = new Button();
            label1 = new Label();
            btnNew = new Button();
            txtId = new TextBox();
            label2 = new Label();
            txtTitle = new TextBox();
            label3 = new Label();
            txtAuthor = new TextBox();
            label4 = new Label();
            txtPublisher = new TextBox();
            label5 = new Label();
            txtNumberOfPages = new TextBox();
            btnFirst = new Button();
            groupBox3 = new GroupBox();
            lblIndex = new Label();
            btnPrevious = new Button();
            btnLast = new Button();
            btnNext = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)data).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(data);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.Location = new Point(378, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(515, 393);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Books";
            // 
            // data
            // 
            data.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            data.Location = new Point(6, 22);
            data.Name = "data";
            data.Size = new Size(503, 365);
            data.TabIndex = 0;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(264, 354);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(90, 33);
            btnApply.TabIndex = 1;
            btnApply.Text = "Apply";
            btnApply.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 60);
            label1.Name = "label1";
            label1.Size = new Size(30, 21);
            label1.TabIndex = 2;
            label1.Text = "Id: ";
            // 
            // btnNew
            // 
            btnNew.Location = new Point(6, 354);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(90, 33);
            btnNew.TabIndex = 3;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(151, 57);
            txtId.Name = "txtId";
            txtId.Size = new Size(203, 29);
            txtId.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 95);
            label2.Name = "label2";
            label2.Size = new Size(46, 21);
            label2.TabIndex = 5;
            label2.Text = "Title: ";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(151, 92);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(203, 29);
            txtTitle.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 130);
            label3.Name = "label3";
            label3.Size = new Size(65, 21);
            label3.TabIndex = 7;
            label3.Text = "Author: ";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(151, 127);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(203, 29);
            txtAuthor.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 165);
            label4.Name = "label4";
            label4.Size = new Size(82, 21);
            label4.TabIndex = 9;
            label4.Text = "Publisher: ";
            // 
            // txtPublisher
            // 
            txtPublisher.Location = new Point(151, 162);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(203, 29);
            txtPublisher.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 200);
            label5.Name = "label5";
            label5.Size = new Size(138, 21);
            label5.TabIndex = 11;
            label5.Text = "Number of pages: ";
            // 
            // txtNumberOfPages
            // 
            txtNumberOfPages.Location = new Point(151, 197);
            txtNumberOfPages.Name = "txtNumberOfPages";
            txtNumberOfPages.Size = new Size(203, 29);
            txtNumberOfPages.TabIndex = 12;
            // 
            // btnFirst
            // 
            btnFirst.Location = new Point(38, 248);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(50, 33);
            btnFirst.TabIndex = 13;
            btnFirst.Text = "<<";
            btnFirst.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblIndex);
            groupBox3.Controls.Add(btnPrevious);
            groupBox3.Controls.Add(btnLast);
            groupBox3.Controls.Add(btnNext);
            groupBox3.Controls.Add(btnFirst);
            groupBox3.Controls.Add(txtNumberOfPages);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(txtPublisher);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(txtAuthor);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(txtTitle);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(txtId);
            groupBox3.Controls.Add(btnNew);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(btnApply);
            groupBox3.Font = new Font("Segoe UI", 12F);
            groupBox3.Location = new Point(12, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(360, 393);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Book Data";
            // 
            // lblIndex
            // 
            lblIndex.AutoSize = true;
            lblIndex.Location = new Point(163, 254);
            lblIndex.Name = "lblIndex";
            lblIndex.Size = new Size(34, 21);
            lblIndex.TabIndex = 17;
            lblIndex.Text = "0/0";
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(94, 248);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(50, 33);
            btnPrevious.TabIndex = 16;
            btnPrevious.Text = "<";
            btnPrevious.UseVisualStyleBackColor = true;
            // 
            // btnLast
            // 
            btnLast.Location = new Point(273, 248);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(50, 33);
            btnLast.TabIndex = 15;
            btnLast.Text = ">>";
            btnLast.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(217, 248);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(50, 33);
            btnNext.TabIndex = 14;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // Book_Information_Management
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 417);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "Book_Information_Management";
            Text = "Book Information Management";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)data).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView data;
        private Button btnApply;
        private Label label1;
        private Button btnNew;
        private TextBox txtId;
        private Label label2;
        private TextBox txtTitle;
        private Label label3;
        private TextBox txtAuthor;
        private Label label4;
        private TextBox txtPublisher;
        private Label label5;
        private TextBox txtNumberOfPages;
        private Button btnFirst;
        private GroupBox groupBox3;
        private Label lblIndex;
        private Button btnPrevious;
        private Button btnLast;
        private Button btnNext;
    }
}