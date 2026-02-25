namespace Csv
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
            btnNew = new Button();
            btnOpenCsv = new Button();
            btnSaveCsv = new Button();
            btnDeleteRow = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnAddColumn = new Button();
            btnRenameColumn = new Button();
            dataGridView1 = new DataGridView();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnNew
            // 
            btnNew.Location = new Point(12, 12);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(120, 30);
            btnNew.TabIndex = 5;
            btnNew.Text = "Crear Nuevo";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnOpenCsv
            // 
            btnOpenCsv.Location = new Point(138, 12);
            btnOpenCsv.Name = "btnOpenCsv";
            btnOpenCsv.Size = new Size(120, 30);
            btnOpenCsv.TabIndex = 0;
            btnOpenCsv.Text = "Abrir CSV";
            btnOpenCsv.UseVisualStyleBackColor = true;
            btnOpenCsv.Click += btnOpenCsv_Click;
            // 
            // btnSaveCsv
            // 
            btnSaveCsv.Location = new Point(264, 12);
            btnSaveCsv.Name = "btnSaveCsv";
            btnSaveCsv.Size = new Size(120, 30);
            btnSaveCsv.TabIndex = 1;
            btnSaveCsv.Text = "Guardar CSV";
            btnSaveCsv.UseVisualStyleBackColor = true;
            btnSaveCsv.Click += btnSaveCsv_Click;
            // 
            // btnDeleteRow
            // 
            btnDeleteRow.Location = new Point(390, 12);
            btnDeleteRow.Name = "btnDeleteRow";
            btnDeleteRow.Size = new Size(120, 30);
            btnDeleteRow.TabIndex = 4;
            btnDeleteRow.Text = "Eliminar Fila";
            btnDeleteRow.UseVisualStyleBackColor = true;
            btnDeleteRow.Click += btnDeleteRow_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(516, 16);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(150, 23);
            txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(672, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 30);
            btnSearch.TabIndex = 7;
            btnSearch.Text = "Buscar";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnAddColumn
            // 
            btnAddColumn.Location = new Point(12, 48);
            btnAddColumn.Name = "btnAddColumn";
            btnAddColumn.Size = new Size(120, 30);
            btnAddColumn.TabIndex = 8;
            btnAddColumn.Text = "Agregar Columna";
            btnAddColumn.UseVisualStyleBackColor = true;
            btnAddColumn.Click += btnAddColumn_Click;
            // 
            // btnRenameColumn
            // 
            btnRenameColumn.Location = new Point(138, 48);
            btnRenameColumn.Name = "btnRenameColumn";
            btnRenameColumn.Size = new Size(120, 30);
            btnRenameColumn.TabIndex = 9;
            btnRenameColumn.Text = "Renombrar Columna";
            btnRenameColumn.UseVisualStyleBackColor = true;
            btnRenameColumn.Click += btnRenameColumn_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 84);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(776, 341);
            dataGridView1.TabIndex = 2;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(41, 17);
            toolStripStatusLabel1.Text = "Listo...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRenameColumn);
            Controls.Add(btnAddColumn);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnNew);
            Controls.Add(btnDeleteRow);
            Controls.Add(statusStrip1);
            Controls.Add(dataGridView1);
            Controls.Add(btnSaveCsv);
            Controls.Add(btnOpenCsv);
            Name = "Form1";
            Text = "Procesador de Archivos CSV";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNew;
        private Button btnOpenCsv;
        private Button btnSaveCsv;
        private Button btnDeleteRow;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnAddColumn;
        private Button btnRenameColumn;
        private DataGridView dataGridView1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
    }
}
