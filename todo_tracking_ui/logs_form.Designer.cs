namespace todo_tracking_ui
{
    partial class logs_form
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(logs_form));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.btnrefresh = new System.Windows.Forms.Button();
            this.txttimestamp = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtmessage = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dataGridView_logs = new System.Windows.Forms.DataGridView();
            this.Column_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_message = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_timestamp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_tag = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_created_date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindingSource_logs = new System.Windows.Forms.BindingSource(this.components);
            this.cboserver = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_logs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource_logs)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboserver);
            this.groupBox1.Controls.Add(this.btnsearch);
            this.groupBox1.Controls.Add(this.btnclose);
            this.groupBox1.Controls.Add(this.btnrefresh);
            this.groupBox1.Controls.Add(this.txttimestamp);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtmessage);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(898, 72);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // btnsearch
            // 
            this.btnsearch.Location = new System.Drawing.Point(645, 24);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(75, 23);
            this.btnsearch.TabIndex = 6;
            this.btnsearch.Text = "&Search";
            this.btnsearch.UseVisualStyleBackColor = true;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btnclose
            // 
            this.btnclose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnclose.Location = new System.Drawing.Point(807, 23);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(75, 23);
            this.btnclose.TabIndex = 5;
            this.btnclose.Text = "&Close";
            this.btnclose.UseVisualStyleBackColor = true;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // btnrefresh
            // 
            this.btnrefresh.Location = new System.Drawing.Point(726, 23);
            this.btnrefresh.Name = "btnrefresh";
            this.btnrefresh.Size = new System.Drawing.Size(75, 23);
            this.btnrefresh.TabIndex = 4;
            this.btnrefresh.Text = "&Refresh";
            this.btnrefresh.UseVisualStyleBackColor = true;
            this.btnrefresh.Click += new System.EventHandler(this.btnrefresh_Click);
            // 
            // txttimestamp
            // 
            this.txttimestamp.Location = new System.Drawing.Point(311, 25);
            this.txttimestamp.Name = "txttimestamp";
            this.txttimestamp.Size = new System.Drawing.Size(160, 20);
            this.txttimestamp.TabIndex = 3;
            this.txttimestamp.TextChanged += new System.EventHandler(this.txttimestamp_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Lime;
            this.label2.Location = new System.Drawing.Point(247, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Timestamp";
            // 
            // txtmessage
            // 
            this.txtmessage.Location = new System.Drawing.Point(71, 25);
            this.txtmessage.Name = "txtmessage";
            this.txtmessage.Size = new System.Drawing.Size(158, 20);
            this.txtmessage.TabIndex = 1;
            this.txtmessage.TextChanged += new System.EventHandler(this.txtmessage_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(17, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Message";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dataGridView_logs);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.ForeColor = System.Drawing.Color.Lime;
            this.groupBox2.Location = new System.Drawing.Point(0, 72);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(898, 402);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // dataGridView_logs
            // 
            this.dataGridView_logs.AllowUserToAddRows = false;
            this.dataGridView_logs.AllowUserToDeleteRows = false;
            this.dataGridView_logs.BackgroundColor = System.Drawing.Color.Black;
            this.dataGridView_logs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_logs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_id,
            this.Column_message,
            this.Column_timestamp,
            this.Column_tag,
            this.Column_created_date});
            this.dataGridView_logs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_logs.Location = new System.Drawing.Point(3, 16);
            this.dataGridView_logs.MultiSelect = false;
            this.dataGridView_logs.Name = "dataGridView_logs";
            this.dataGridView_logs.ReadOnly = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView_logs.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_logs.Size = new System.Drawing.Size(892, 383);
            this.dataGridView_logs.TabIndex = 0;
            this.dataGridView_logs.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dataGridView_logs_DataError);
            // 
            // Column_id
            // 
            this.Column_id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column_id.DataPropertyName = "id";
            this.Column_id.HeaderText = "Id";
            this.Column_id.Name = "Column_id";
            this.Column_id.ReadOnly = true;
            this.Column_id.Width = 50;
            // 
            // Column_message
            // 
            this.Column_message.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column_message.DataPropertyName = "message";
            this.Column_message.HeaderText = "Message";
            this.Column_message.Name = "Column_message";
            this.Column_message.ReadOnly = true;
            this.Column_message.Width = 400;
            // 
            // Column_timestamp
            // 
            this.Column_timestamp.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column_timestamp.DataPropertyName = "timestamp";
            this.Column_timestamp.HeaderText = "Timestamp";
            this.Column_timestamp.Name = "Column_timestamp";
            this.Column_timestamp.ReadOnly = true;
            // 
            // Column_tag
            // 
            this.Column_tag.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column_tag.DataPropertyName = "tag";
            this.Column_tag.HeaderText = "Tag";
            this.Column_tag.Name = "Column_tag";
            this.Column_tag.ReadOnly = true;
            // 
            // Column_created_date
            // 
            this.Column_created_date.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column_created_date.DataPropertyName = "created_date";
            this.Column_created_date.HeaderText = "Created Date";
            this.Column_created_date.Name = "Column_created_date";
            this.Column_created_date.ReadOnly = true;
            // 
            // cboserver
            // 
            this.cboserver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboserver.FormattingEnabled = true;
            this.cboserver.Location = new System.Drawing.Point(498, 25);
            this.cboserver.Name = "cboserver";
            this.cboserver.Size = new System.Drawing.Size(121, 21);
            this.cboserver.TabIndex = 7;
            this.cboserver.SelectedIndexChanged += new System.EventHandler(this.cboserver_SelectedIndexChanged);
            // 
            // logs_form
            // 
            this.AcceptButton = this.btnrefresh;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.CancelButton = this.btnclose;
            this.ClientSize = new System.Drawing.Size(898, 474);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "logs_form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Logs";
            this.Load += new System.EventHandler(this.logs_form_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_logs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource_logs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView_logs;
        private System.Windows.Forms.BindingSource bindingSource_logs;
        private System.Windows.Forms.Button btnrefresh;
        private System.Windows.Forms.TextBox txttimestamp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtmessage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnclose;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_message;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_timestamp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_tag;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_created_date;
        private System.Windows.Forms.ComboBox cboserver;
    }
}