using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using todo_tracking_commonlib;
using System.Threading;
using todo_tracking_business;
using todo_tracking_dto;
using todo_tracking_dal;

namespace todo_tracking_ui
{
    public partial class logs_form : Form
    {
        public string TAG;
        public event EventHandler<notificationmessageEventArgs> _notificationmessageEventname;

        public logs_form(EventHandler<notificationmessageEventArgs> notificationmessageEventname)
        {
            InitializeComponent();

            TAG = this.GetType().Name;

            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(UnhandledException);
            Application.ThreadException += new ThreadExceptionEventHandler(ThreadException);

            _notificationmessageEventname = notificationmessageEventname;

            _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished logs_form initialization...", TAG));

        }

        private void UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            Log.WriteToErrorLogFile_and_EventViewer(ex);
            this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
        }

        private void ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Exception ex = e.Exception;
            Log.WriteToErrorLogFile_and_EventViewer(ex);
            this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
        }

        private void logs_form_Load(object sender, EventArgs e)
        {
            try
            {
                this.AcceptButton = btnsearch;
                this.CancelButton = btnclose;

                var servers = new BindingList<KeyValuePair<string, string>>();
                servers.Add(new KeyValuePair<string, string>("mssql", "mssql"));
                servers.Add(new KeyValuePair<string, string>("mysql", "mysql"));
                servers.Add(new KeyValuePair<string, string>("postgresql", "postgresql"));
                servers.Add(new KeyValuePair<string, string>("sqlite", "sqlite"));
                servers.Add(new KeyValuePair<string, string>("mongodb", "mongodb"));

                cboserver.DataSource = servers;
                cboserver.ValueMember = "Key";
                cboserver.DisplayMember = "Value";

                dataGridView_logs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView_logs.MultiSelect = false;
                dataGridView_logs.ReadOnly = true;
                dataGridView_logs.AutoGenerateColumns = false;

                dataGridView_logs.DataSource = bindingSource_logs;

                refreshgrid();

                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished logs_form load...", TAG));

            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
            }
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            refreshgrid();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {

        }

        private void txtmessage_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttimestamp_TextChanged(object sender, EventArgs e)
        {

        }

        public void refreshgrid()
        {
            try
            {
                groupBox2.Text = "";
                DataTable dt = null;
                string query = DBContract.logs_entity_table.SELECT_ALL_QUERY; ;
                KeyValuePair<string, string> selected_server = (KeyValuePair<string, string>)cboserver.SelectedItem;
                string server = selected_server.Key;

                dt = businesslayerapisingleton.getInstance(_notificationmessageEventname).get_logs(true, query, server);

                List<log_dto> tasks = utilzsingleton.getInstance(_notificationmessageEventname).Convert_DataTable_To_list<log_dto>(dt);
                tasks = tasks.OrderByDescending(i => i.id).ThenBy(t => t.message).ToList();

                bindingSource_logs.DataSource = tasks;
                groupBox2.Text = "Records Count [ " + bindingSource_logs.Count.ToString() + " ] ";
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Records Count [ " + bindingSource_logs.Count.ToString() + " ] " + " Working database [ " + server + " ]", TAG));
                dataGridView_logs.DataSource = bindingSource_logs;

                dataGridView_logs.Columns["mongodb_id"].Visible = false;
            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
            }
        }

        private void dataGridView_logs_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            try
            {
                e.ThrowException = false;
            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
            }
        }

        private void cboserver_SelectedIndexChanged(object sender, EventArgs e)
        {
            refreshgrid();
        }







    }
}
