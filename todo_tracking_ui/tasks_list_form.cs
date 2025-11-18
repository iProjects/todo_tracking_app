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
using todo_tracking_dto;
using todo_tracking_dal;
using todo_tracking_business;

namespace todo_tracking_ui
{
    public partial class tasks_list_form : Form
    {
        public string TAG;

        public event EventHandler<notificationmessageEventArgs> _notificationmessageEventname;
        string _global_title = "";
        //flag to check if background worker is running
        bool _is_backgroud_worker_running = false;
        /* to use a BackgroundWorker object to perform time-intensive operations in a background thread.
		You need to:
		1. Define a worker method that does the time-intensive work and call it from an event handler for the DoWork
		event of a BackgroundWorker.
		2. Start the execution with RunWorkerAsync. Any argument required by the worker method attached to DoWork
		can be passed in via the DoWorkEventArgs parameter to RunWorkerAsync.
		In addition to the DoWork event the BackgroundWorker class also defines two events that should be used for
		interacting with the user interface. These are optional.
		The RunWorkerCompleted event is triggered when the DoWork handlers have completed.
		The ProgressChanged event is triggered when the ReportProgress method is called. */
        BackgroundWorker bgWorker = new BackgroundWorker();
        //task start time
        DateTime _task_start_time = DateTime.Now;
        //task end time
        DateTime _task_end_time = DateTime.Now;
        // Timers namespace rather than Threading
        System.Timers.Timer worker_timer = new System.Timers.Timer(); // Doesn't require any args 

        public tasks_list_form(EventHandler<notificationmessageEventArgs> notificationmessageEventname)
        {
            InitializeComponent();

            TAG = this.GetType().Name;

            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(UnhandledException);
            Application.ThreadException += new ThreadExceptionEventHandler(ThreadException);

            _global_title = this.Text;

            _notificationmessageEventname = notificationmessageEventname;

            _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished tasks_list_form initialization...", TAG));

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

        private void tasks_list_form_Load(object sender, EventArgs e)
        {
            try
            {
                this.AcceptButton = btnadd;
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

                dataGridView_tasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView_tasks.MultiSelect = false;
                dataGridView_tasks.ReadOnly = true;
                dataGridView_tasks.AutoGenerateColumns = false;

                dataGridView_tasks.DataSource = bindingSource_tasks;

                refreshgrid();

                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished tasks_list_form load...", TAG));

            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
            }

        }

        private void dataGridView_tasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnedit_Click(sender, e);
        }

        private void dataGridView_tasks_DataError(object sender, DataGridViewDataErrorEventArgs e)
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

        private void btnadd_Click(object sender, EventArgs e)
        {
            add_task_form add = new add_task_form(_notificationmessageEventname) { Owner = this };
            add.ShowDialog();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            if (dataGridView_tasks.SelectedRows.Count != 0)
            {
                try
                {
                    task_dto _task_dto = (task_dto)bindingSource_tasks.Current;
                    _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("calling edit task form...", TAG));
                    edit_task_form edit = new edit_task_form(_notificationmessageEventname, _task_dto) { Owner = this };
                    edit.Text = "Edit Task [ " + _task_dto.name.ToString().Trim().ToUpper() + " ]";
                    edit.ShowDialog();
                }
                catch (Exception ex)
                {
                    _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView_tasks.SelectedRows.Count != 0)
            {
                try
                {
                    if (dataGridView_tasks.SelectedRows.Count != 0)
                    {
                        task_dto _task_dto = (task_dto)bindingSource_tasks.Current;
                        if (DialogResult.Yes == MessageBox.Show("Are you sure you want to delete Task\n" + _task_dto.name.ToString().Trim().ToUpper(), "Confirm Delete", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
                        {
                            //rep.DeleteSavingsProduct(_task_dto);
                            refreshgrid();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
                }
            }
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void refreshgrid()
        {
            try
            {
                groupBox2.Text = "";
                DataTable dt = null;
                string query = "";
                bool showinactive = chkshowinactive.Checked;
                KeyValuePair<string, string> selected_server = (KeyValuePair<string, string>)cboserver.SelectedItem;
                string server = selected_server.Key;

                if (showinactive)
                {
                    query = DBContract.tasks_entity_table.SELECT_ALL_QUERY;
                }
                else
                {
                    query = DBContract.tasks_entity_table.SELECT_ALL_FILTER_QUERY;
                }

                dt = businesslayerapisingleton.getInstance(_notificationmessageEventname).get_tasks(showinactive, query, server);

                List<task_dto> tasks = utilzsingleton.getInstance(_notificationmessageEventname).Convert_DataTable_To_list<task_dto>(dt);
                tasks = tasks.OrderByDescending(i => i.id).ThenBy(t => t.name).ToList();

                bindingSource_tasks.DataSource = tasks;
                groupBox2.Text = "Records Count [ " + bindingSource_tasks.Count.ToString() + " ] " + " Working database [ " + server + " ]";
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Records Count [ " + bindingSource_tasks.Count.ToString() + " ] " + " Working database [ " + server + " ]", TAG));
                dataGridView_tasks.DataSource = bindingSource_tasks;

                dataGridView_tasks.Columns["mongodb_id"].Visible = false;
                
                foreach (DataGridViewRow row in dataGridView_tasks.Rows)
                {
                    string expected_completion_date = row.Cells["Column_expected_completion_date"].Value.ToString();
                    DateTime expected_date_of_completion = DateTime.Parse(expected_completion_date);

                    if (expected_date_of_completion > DateTime.Now)
                    {
                        row.DefaultCellStyle.BackColor = Color.Maroon;
                    }
                }

            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
            }
        }

        private void chkshowinactive_CheckedChanged(object sender, EventArgs e)
        {
            refreshgrid();
        }

        private void cboserver_SelectedIndexChanged(object sender, EventArgs e)
        {
            refreshgrid();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            refreshgrid();
        }

        private void btncomplete_Click(object sender, EventArgs e)
        {

        }




    }
}
