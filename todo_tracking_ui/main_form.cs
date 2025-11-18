/*
 * Created by: "kevin mutugi, kevinmk30@gmail.com, +254717769329"
 * Date: 04/02/2020
 * Time: 04:12
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
using System.IO;
using System.Security.Cryptography;
using todo_tracking_dto;
using todo_tracking_dal;
using todo_tracking_ui.Properties;
using Microsoft.Win32;
using System.Net;
using todo_tracking_commonlib;
using todo_tracking_business;

namespace todo_tracking_ui
{
    public partial class main_form : Form
    {
        public string TAG;
        //Event declaration:
        //event for publishing messages to output
        public event EventHandler<notificationmessageEventArgs> _notificationmessageEventname;
        //list to hold messages
        public List<notificationdto> _lstnotificationdto = new List<notificationdto>();
        //flag to be used in background worker
        bool _process_for_all = false;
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
        //set the global current counter for use when executing background task
        int _global_time_lapsed_counta = 0;
        int _task = 0;
        string logged_in_user;
        DateTime _startTime = DateTime.Now;
        private int loggedinTimeCounter = 0;
        // Timers namespace rather than Threading
        System.Timers.Timer worker_timer = new System.Timers.Timer(); // Doesn't require any args
        System.Timers.Timer running_timer = new System.Timers.Timer(); // Doesn't require any args
        // Timers namespace rather than Threading
        System.Timers.Timer elapsed_timer = new System.Timers.Timer(); // Doesn't require any args 
        int _TimeCounter = 0;
        DateTime _startDate = DateTime.Now;

        login_form parentForm;
        string connection;
        SBSystem system;
        string UPLOAD_DOWNLOAD_WIZARD_FILE_NAME = string.Empty;
        const string Help_File_Name = "helpsystem.chm";
        private int updateStatusCounter = 60;
        string _template;
        private string TRIAL_PERIOD = "370";
        int max_msg_length = 0;
        int collect_extras_seconds_counta = 0;
        private string current_action = string.Empty;

        public main_form(string email)
        {
            InitializeComponent();

            TAG = this.GetType().Name;

            logged_in_user = email;

            AppDomain.CurrentDomain.UnhandledException += new
UnhandledExceptionEventHandler(UnhandledException);
            Application.ThreadException += new ThreadExceptionEventHandler(ThreadException);

            //Subscribing to the event: 
            //Dynamically:
            //EventName += HandlerName;
            _notificationmessageEventname += notificationmessageHandler;

            _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished main_form initialization", TAG));

        }

        private void UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            Log.Write_To_Log_File_temp_dir(ex);
            _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
        }

        private void ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            Exception ex = e.Exception;
            Log.Write_To_Log_File_temp_dir(ex);
            _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
        }

        //Event handler declaration:
        private void notificationmessageHandler(object sender, notificationmessageEventArgs args)
        {
            try
            {
                /* Handler logic */
                notificationdto _notificationdto = new notificationdto();

                DateTime currentDate = DateTime.Now;
                String dateTimenow = currentDate.ToString("dd-MM-yyyy HH:mm:ss tt");

                String _logtext = Environment.NewLine + "[ " + dateTimenow + " ]   " + args.message;

                _notificationdto._notification_message = _logtext;
                _notificationdto._created_datetime = dateTimenow;
                _notificationdto.TAG = args.TAG;

                helper_utils.getInstance(_notificationmessageEventname).log_messages(args.message, args.TAG);

                _lstnotificationdto.Add(_notificationdto);

                Console.WriteLine(args.message);

                Log.WriteToErrorLogFile_and_EventViewer(new Exception(args.message));

                var _lstmsgdto = from msgdto in _lstnotificationdto
                                 orderby msgdto._created_datetime descending
                                 select msgdto._notification_message;

                String[] _logflippedlines = _lstmsgdto.ToArray();

                if (_logflippedlines.Length > 5000)
                {
                    _lstnotificationdto.Clear();
                }

                txtlog.Lines = _logflippedlines;
                txtlog.ScrollToCaret();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void main_form_Load(object sender, EventArgs e)
        {
            //lblprogress_counta.Text = string.Empty;
            //toolStrip_ProgressBar.Value = 0;

            // Set window location
            //if (Settings.Default.WindowLocation != null)
            //{
            //    this.Location = Settings.Default.WindowLocation;
            //}

            //// Set window size
            //if (Settings.Default.WindowSize != null)
            //{
            //    this.Size = Settings.Default.WindowSize;
            //}

            //// Set window StartPosition
            ////if (Settings.Default.StartPosition != null)
            //{
            //    this.StartPosition = FormStartPosition.CenterScreen;
            //}

            //// Set window WindowState
            ////if (Settings.Default.WindowState != null)
            //{
            //    this.WindowState = FormWindowState.Normal;
            //}

            this.Text = "Task Tracking App";
            this.lblrunningtime.Text = DateTime.Today.ToShortDateString();

            lblloggedinuser.Text = string.Empty;
            lblselecteddatabase.Text = string.Empty;
            lblStatusUpdates.Text = string.Empty;
            lblbuildversion.Text = string.Empty;

            //toolStripStatusLabel1.Text = string.Empty;
            //toolStripStatusLabel2.Text = string.Empty;
            //toolStripStatusLabel4.Text = string.Empty;

            lblloggedinuser.Text = string.Empty;
            lblbuildversion.Text = string.Empty;
            lblrunningtime.Text = string.Empty;
            lbltimelapsed.Text = string.Empty;

            //logged in user
            lblloggedinuser.Text = "Logged in User - " + logged_in_user;

            //app version
            var _buid_version = Application.ProductVersion;
            lblbuildversion.Text = "Build Version - " + _buid_version;

            //initialize current running time timer
            running_timer.Interval = 1000;
            running_timer.Elapsed += running_timer_Elapsed; // Uses an event instead of a delegate
            running_timer.Start(); // Start the timer

            elapsed_timer.Interval = 1000;
            elapsed_timer.Elapsed += elapsed_timer_Elapsed; // Uses an event instead of a delegate
            elapsed_timer.Start(); // Start the timer

            this.AcceptButton = btntasks;
            this.CancelButton = btnexit;

            worker_timer.Interval = 1000;
            worker_timer.Elapsed += worker_timer_Elapsed; // Uses an event instead of a delegate
            worker_timer.Start(); // Start the timer

            LogIn();

            _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished main_form load", TAG));
        }

        private void elapsed_timer_Elapsed(object sender, EventArgs e)
        {
            try
            {
                _TimeCounter++;
                DateTime nowDate = DateTime.Now;
                TimeSpan t = nowDate - _startDate;

                Invoke(new System.Action(() =>
                {
                    lbltimelapsed.Text = string.Format("{0} : {1} : {2} : {3}", t.Days, t.Hours, t.Minutes, t.Seconds);
                }));

                Invoke(new MethodInvoker(delegate()
                {
                    lbltimelapsed.Text = string.Format("{0} : {1} : {2} : {3}", t.Days, t.Hours, t.Minutes, t.Seconds);
                }));

            }
            catch (Exception ex)
            {
                //this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
                Console.WriteLine(ex.ToString());
            }
        }
        private void running_timer_Elapsed(object sender, EventArgs e)
        {
            try
            {
                //current running time
                DateTime currentDate = DateTime.Now;
                String dateTimenow = currentDate.ToString("dd(dddd)-MM(MMMM)-yyyy HH:mm:ss");

                Invoke(new System.Action(() =>
                {
                    lblrunningtime.Text = dateTimenow;
                }));

                Invoke(new MethodInvoker(delegate()
                {
                    lblrunningtime.Text = dateTimenow;
                }));

            }
            catch (Exception ex)
            {
                //this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
                Console.WriteLine(ex.ToString());
            }
        }
        void worker_timer_Elapsed(object sender, EventArgs e)
        {
            //update counta variable
            //_global_time_lapsed_counta++;

            //if (_global_time_lapsed_counta == 1)
            //{
            //    _task = 1;
            //    execute_tasks_in_background_worker();
            //}
            //if (_global_time_lapsed_counta == 9)
            //{
            //    _task = 2;
            //    execute_tasks_in_background_worker();
            //}
        }
        void notifyIconntharene_BalloonTipClicked(object sender, EventArgs e)
        {
            this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(get_app_info(), TAG));
        }

        string get_app_info()
        {
            StringBuilder _sb = new StringBuilder();
            _sb.AppendLine("");
            _sb.AppendLine("ProductVersion: " + Application.ProductVersion);
            _sb.AppendLine("CompanyName: " + Application.CompanyName);
            _sb.AppendLine("ProductName: " + Application.ProductName);
            return _sb.ToString();
        }

        private void btntasks_Click(object sender, EventArgs e)
        {
            tasks_list_form lst_form = new tasks_list_form(this._notificationmessageEventname);
            lst_form.Show();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripButtontasks_Click(object sender, EventArgs e)
        {
            btntasks_Click(sender, e);
        }

        private void toolStripButtonexit_Click(object sender, EventArgs e)
        {
            btnexit_Click(sender, e);
        }

        private void tasksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btntasks_Click(sender, e);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnexit_Click(sender, e);
        }

        private void helpToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void LogIn()
        {
            try
            {
                lblloggedinuser.Text = "Loggedin:     " + logged_in_user;

                NotifyMessage("Log in Successfull.", "Welcome " + logged_in_user);
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Log in Successfull, Welcome " + logged_in_user, TAG));
            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
                Utils.ShowError(ex);
            }
        }
        private bool NotifyMessage(string _Title, string _Text)
        {
            try
            {
                appNotifyIcon.Text = Utils.APP_NAME;
                appNotifyIcon.Icon = new Icon("resources/tasks.ico");
                appNotifyIcon.BalloonTipIcon = ToolTipIcon.Info;
                appNotifyIcon.ContextMenuStrip = contextMenuStripSystemNotification;
                appNotifyIcon.BalloonTipTitle = _Title;
                appNotifyIcon.BalloonTipText = _Text;
                appNotifyIcon.Visible = true;
                appNotifyIcon.ShowBalloonTip(900000);

                return true;
            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
                Utils.LogEventViewer(ex);
                return false;
            }
        }
        private void battery_info()
        {
            try
            {
                StringBuilder str_info = new StringBuilder();
                str_info.AppendLine("BatteryChargeStatus " + SystemInformation.PowerStatus.BatteryChargeStatus.ToString());
                str_info.AppendLine("BatteryFullLifetime " + SystemInformation.PowerStatus.BatteryFullLifetime.ToString());
                str_info.AppendLine("BatteryLifePercent " + SystemInformation.PowerStatus.BatteryLifePercent.ToString());
                str_info.AppendLine("BatteryLifeRemaining " + SystemInformation.PowerStatus.BatteryLifeRemaining.ToString());
                str_info.AppendLine("PowerLineStatus.Text " + SystemInformation.PowerStatus.PowerLineStatus.ToString());

                Console.WriteLine(str_info.ToString());
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(str_info.ToString(), TAG));
                Log.Write_To_Log_File_temp_dir(new Exception(str_info.ToString()));

            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
                Utils.LogEventViewer(ex);
            }
        }

        private void toolStripMenuItemExit_Click(object sender, EventArgs e)
        {
            btnexit_Click(sender, e);
        }

        private void toolStripMenuItem_tasks_Click(object sender, EventArgs e)
        {
            btntasks_Click(sender, e);
        }

        private void toolStripMenuItem_add_task_Click(object sender, EventArgs e)
        {
            add_task_form add = new add_task_form(_notificationmessageEventname) { Owner = this };
            add.ShowDialog();
        }

        public void btn_truncate_database_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("Are you sure you want to delete all the Records in the database?", "Confirm Delete", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
                {
                    List<responsedto> _lstresponse = new List<responsedto>();
                    this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Truncating " + DBContract.mssql + " database.", TAG));
                    responsedto _mssql_responsedto = mssqlapisingleton.getInstance(_notificationmessageEventname).truncate_database();
                    _lstresponse.Add(_mssql_responsedto);
                    this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Truncating " + DBContract.mongodb + " database.", TAG));
                    responsedto _mongodb_responsedto = mongodbapisingleton.getInstance(_notificationmessageEventname).truncate_database();
                    _lstresponse.Add(_mongodb_responsedto);
                    this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Truncating " + DBContract.mysql + " database.", TAG));
                    responsedto _mysql_responsedto = mysqlapisingleton.getInstance(_notificationmessageEventname).truncate_database();
                    _lstresponse.Add(_mysql_responsedto);
                    this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Truncating " + DBContract.sqlite + " database.", TAG));
                    responsedto _sqlite_responsedto = sqliteapisingleton.getInstance(_notificationmessageEventname).truncate_database();
                    _lstresponse.Add(_sqlite_responsedto);
                    this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("Truncating " + DBContract.postgresql + " database.", TAG));
                    responsedto _postgresql_responsedto = postgresqlapisingleton.getInstance(_notificationmessageEventname).truncate_database();
                    _lstresponse.Add(_postgresql_responsedto);

                    foreach (var _dto in _lstresponse)
                    {
                        if (_dto.isresponseresultsuccessful)
                        {
                            this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(_dto.responsesuccessmessage, TAG));
                        }
                        else
                        {
                            this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(_dto.responseerrormessage, TAG));
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.ToString(), TAG));
                Utils.LogEventViewer(ex);
            }
        }

        private void TakstoolStripButton_Click(object sender, EventArgs e)
        {
            btntasks_Click(sender, e);
        }

        private void ExittoolStripButton_Click(object sender, EventArgs e)
        {
            btnexit_Click(sender, e);
        }

        private void toolStripMenuItem_help_Click(object sender, EventArgs e)
        {

        }

        private void ToolStripMenuItem_About_Click(object sender, EventArgs e)
        {

        }

        private void btnlogs_Click(object sender, EventArgs e)
        {
            logs_form lst_form = new logs_form(this._notificationmessageEventname);
            lst_form.Show();
        }

        private void LogsToolStripButton_Click(object sender, EventArgs e)
        {
            btnlogs_Click(sender, e);
        }

        private void logsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnlogs_Click(sender, e);
        }



    }
}
