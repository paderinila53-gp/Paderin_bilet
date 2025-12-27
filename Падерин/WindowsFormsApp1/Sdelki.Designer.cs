namespace WindowsFormsApp1
{
    partial class Sdelki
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
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.paderinDataSet = new WindowsFormsApp1.PaderinDataSet();
            this.sdelkiBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sdelkiTableAdapter = new WindowsFormsApp1.PaderinDataSetTableAdapters.SdelkiTableAdapter();
            this.iDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.klientDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.agentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.summaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.komissionnieDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vidstrahovkiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.paderinDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sdelkiBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(553, 401);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(108, 37);
            this.button1.TabIndex = 0;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDDataGridViewTextBoxColumn,
            this.klientDataGridViewTextBoxColumn,
            this.agentDataGridViewTextBoxColumn,
            this.summaDataGridViewTextBoxColumn,
            this.komissionnieDataGridViewTextBoxColumn,
            this.vidstrahovkiDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.sdelkiBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(649, 150);
            this.dataGridView1.TabIndex = 1;
            // 
            // paderinDataSet
            // 
            this.paderinDataSet.DataSetName = "PaderinDataSet";
            this.paderinDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sdelkiBindingSource
            // 
            this.sdelkiBindingSource.DataMember = "Sdelki";
            this.sdelkiBindingSource.DataSource = this.paderinDataSet;
            // 
            // sdelkiTableAdapter
            // 
            this.sdelkiTableAdapter.ClearBeforeFill = true;
            // 
            // iDDataGridViewTextBoxColumn
            // 
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // klientDataGridViewTextBoxColumn
            // 
            this.klientDataGridViewTextBoxColumn.DataPropertyName = "Klient";
            this.klientDataGridViewTextBoxColumn.HeaderText = "Klient";
            this.klientDataGridViewTextBoxColumn.Name = "klientDataGridViewTextBoxColumn";
            // 
            // agentDataGridViewTextBoxColumn
            // 
            this.agentDataGridViewTextBoxColumn.DataPropertyName = "Agent";
            this.agentDataGridViewTextBoxColumn.HeaderText = "Agent";
            this.agentDataGridViewTextBoxColumn.Name = "agentDataGridViewTextBoxColumn";
            // 
            // summaDataGridViewTextBoxColumn
            // 
            this.summaDataGridViewTextBoxColumn.DataPropertyName = "Summa";
            this.summaDataGridViewTextBoxColumn.HeaderText = "Summa";
            this.summaDataGridViewTextBoxColumn.Name = "summaDataGridViewTextBoxColumn";
            // 
            // komissionnieDataGridViewTextBoxColumn
            // 
            this.komissionnieDataGridViewTextBoxColumn.DataPropertyName = "Komissionnie";
            this.komissionnieDataGridViewTextBoxColumn.HeaderText = "Komissionnie";
            this.komissionnieDataGridViewTextBoxColumn.Name = "komissionnieDataGridViewTextBoxColumn";
            // 
            // vidstrahovkiDataGridViewTextBoxColumn
            // 
            this.vidstrahovkiDataGridViewTextBoxColumn.DataPropertyName = "Vid_strahovki";
            this.vidstrahovkiDataGridViewTextBoxColumn.HeaderText = "Vid_strahovki";
            this.vidstrahovkiDataGridViewTextBoxColumn.Name = "vidstrahovkiDataGridViewTextBoxColumn";
            // 
            // Sdelki
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Name = "Sdelki";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sdelki";
            this.Load += new System.EventHandler(this.Sdelki_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.paderinDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sdelkiBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private PaderinDataSet paderinDataSet;
        private System.Windows.Forms.BindingSource sdelkiBindingSource;
        private PaderinDataSetTableAdapters.SdelkiTableAdapter sdelkiTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn klientDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn agentDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn summaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn komissionnieDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn vidstrahovkiDataGridViewTextBoxColumn;
    }
}