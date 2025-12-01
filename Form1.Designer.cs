namespace LibraryMangementSystem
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
            btnLoadAuthors = new Button();
            btnLoadCategories = new Button();
            btnLoadBooks = new Button();
            btnRunQueries = new Button();
            dataGridViewCategories = new DataGridView();
            dataGridViewResults = new DataGridView();
            dataGridViewAuthors = new DataGridView();
            dataGridViewBooks = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCategories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).BeginInit();
            SuspendLayout();
            // 
            // btnLoadAuthors
            // 
            btnLoadAuthors.Location = new Point(61, 44);
            btnLoadAuthors.Name = "btnLoadAuthors";
            btnLoadAuthors.Size = new Size(112, 34);
            btnLoadAuthors.TabIndex = 0;
            btnLoadAuthors.Text = "LoadAuthors";
            btnLoadAuthors.UseVisualStyleBackColor = true;
            btnLoadAuthors.Click += btnLoadAuthors_Click;
            // 
            // btnLoadCategories
            // 
            btnLoadCategories.Location = new Point(61, 115);
            btnLoadCategories.Name = "btnLoadCategories";
            btnLoadCategories.Size = new Size(112, 34);
            btnLoadCategories.TabIndex = 1;
            btnLoadCategories.Text = "Categories";
            btnLoadCategories.UseVisualStyleBackColor = true;
            btnLoadCategories.Click += btnLoadCategories_Click;
            // 
            // btnLoadBooks
            // 
            btnLoadBooks.Location = new Point(63, 179);
            btnLoadBooks.Name = "btnLoadBooks";
            btnLoadBooks.Size = new Size(112, 34);
            btnLoadBooks.TabIndex = 2;
            btnLoadBooks.Text = "Books";
            btnLoadBooks.UseVisualStyleBackColor = true;
            btnLoadBooks.Click += btnLoadBooks_Click;
            // 
            // btnRunQueries
            // 
            btnRunQueries.Location = new Point(66, 244);
            btnRunQueries.Name = "btnRunQueries";
            btnRunQueries.Size = new Size(112, 34);
            btnRunQueries.TabIndex = 3;
            btnRunQueries.Text = "Queries";
            btnRunQueries.UseVisualStyleBackColor = true;
            btnRunQueries.Click += btnRunQueries_Click;
            // 
            // dataGridViewCategories
            // 
            dataGridViewCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCategories.Location = new Point(548, 27);
            dataGridViewCategories.Name = "dataGridViewCategories";
            dataGridViewCategories.RowHeadersWidth = 62;
            dataGridViewCategories.Size = new Size(199, 175);
            dataGridViewCategories.TabIndex = 4;
            // 
            // dataGridViewResults
            // 
            dataGridViewResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResults.Location = new Point(548, 244);
            dataGridViewResults.Name = "dataGridViewResults";
            dataGridViewResults.RowHeadersWidth = 62;
            dataGridViewResults.Size = new Size(199, 168);
            dataGridViewResults.TabIndex = 5;
            // 
            // dataGridViewAuthors
            // 
            dataGridViewAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAuthors.Location = new Point(319, 27);
            dataGridViewAuthors.Name = "dataGridViewAuthors";
            dataGridViewAuthors.RowHeadersWidth = 62;
            dataGridViewAuthors.Size = new Size(195, 175);
            dataGridViewAuthors.TabIndex = 6;
            // 
            // dataGridViewBooks
            // 
            dataGridViewBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks.Location = new Point(317, 244);
            dataGridViewBooks.Name = "dataGridViewBooks";
            dataGridViewBooks.RowHeadersWidth = 62;
            dataGridViewBooks.Size = new Size(197, 168);
            dataGridViewBooks.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewBooks);
            Controls.Add(dataGridViewAuthors);
            Controls.Add(dataGridViewResults);
            Controls.Add(dataGridViewCategories);
            Controls.Add(btnRunQueries);
            Controls.Add(btnLoadBooks);
            Controls.Add(btnLoadCategories);
            Controls.Add(btnLoadAuthors);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCategories).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoadAuthors;
        private Button btnLoadCategories;
        private Button btnLoadBooks;
        private Button btnRunQueries;
        private DataGridView dataGridViewCategories;
        private DataGridView dataGridViewResults;
        private DataGridView dataGridViewAuthors;
        private DataGridView dataGridViewBooks;
    }
}
