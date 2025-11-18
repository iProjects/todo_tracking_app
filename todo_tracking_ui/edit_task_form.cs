using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using todo_tracking_commonlib;
using todo_tracking_dto;
using todo_tracking_dal;
using todo_tracking_business;

namespace todo_tracking_ui
{
    public partial class edit_task_form : Form
    {
        public string TAG;
        public event EventHandler<notificationmessageEventArgs> _notificationmessageEventname;
        task_dto _task_dto;

        public edit_task_form(EventHandler<notificationmessageEventArgs> notificationmessageEventname, task_dto task_dto)
        {
            InitializeComponent();

            TAG = this.GetType().Name;

            _task_dto = task_dto;

            _notificationmessageEventname = notificationmessageEventname;

            _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished edit_task_form initialization...", TAG));
        }

        private void edit_task_form_Load(object sender, EventArgs e)
        {
            try
            {
                var status = new BindingList<KeyValuePair<string, string>>();
                status.Add(new KeyValuePair<string, string>("Not Complete", "Not Complete"));
                status.Add(new KeyValuePair<string, string>("Complete", "Complete"));
                cbostatus.DataSource = status;
                cbostatus.ValueMember = "Key";
                cbostatus.DisplayMember = "Value";

                this.AcceptButton = btnupdate;
                this.CancelButton = btnclose;

                txtname.Focus();

                AutoCompleteStringCollection acsc_name = new AutoCompleteStringCollection();
                acsc_name.AddRange(this.AutoComplete_task_name());
                txtname.AutoCompleteCustomSource = acsc_name;
                txtname.AutoCompleteMode =
                    AutoCompleteMode.SuggestAppend;
                txtname.AutoCompleteSource =
                     AutoCompleteSource.CustomSource;

                AutoCompleteStringCollection acsc_phone_number = new AutoCompleteStringCollection();
                acsc_phone_number.AddRange(this.AutoComplete_task_description());
                txtdescription.AutoCompleteCustomSource = acsc_phone_number;
                txtdescription.AutoCompleteMode =
                    AutoCompleteMode.SuggestAppend;
                txtdescription.AutoCompleteSource =
                     AutoCompleteSource.CustomSource;

                initialize_controls();

                _notificationmessageEventname.Invoke(this, new notificationmessageEventArgs("finished edit_task_form load...", TAG));

            }
            catch (Exception ex)
            {
                this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
                Utils.ShowError(ex);
            }
        }

        private string[] AutoComplete_task_name()
        {
            try
            {
                var _query = from tsk in get_tasks()
                             select tsk.name;
                return _query.ToArray();
            }
            catch (Exception ex)
            {
                this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
                return null;
            }
        }
        private string[] AutoComplete_task_description()
        {
            try
            {
                var _query = from tsk in get_tasks()
                             select tsk.description;
                return _query.ToArray();
            }
            catch (Exception ex)
            {
                this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
                return null;
            }
        }

        private List<task_dto> get_tasks()
        {
            string query = DBContract.tasks_entity_table.SELECT_ALL_QUERY;

            DataTable dt = businesslayerapisingleton.getInstance(_notificationmessageEventname).get_tasks(false, query, DBContract.mssql);

            List<task_dto> _tasks = utilzsingleton.getInstance(_notificationmessageEventname).Convert_DataTable_To_list<task_dto>(dt);

            return _tasks;
        }

        private void initialize_controls()
        {
            try
            {
                txtname.Text = _task_dto.name;
                txtdescription.Text = _task_dto.description;
                cbostatus.SelectedItem = _task_dto.status;
                dtp_expected_completion_date.Value = DateTime.Parse(_task_dto.expected_completion_date);
                dtp_actual_completion_date.Value = DateTime.Parse(_task_dto.actual_completion_date);
            }
            catch (Exception ex)
            {
                this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
                Utils.ShowError(ex);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                bool _isentitydetailsvalid = true;
                string _errormsg = "";
                errorProvider.Clear();

                if (String.IsNullOrEmpty(txtname.Text))
                {
                    _isentitydetailsvalid = false;
                    _errormsg += "Name cannot be null." + Environment.NewLine;
                    _notificationmessageEventname.Invoke(sender, new notificationmessageEventArgs("Name cannot be null.", TAG));
                    errorProvider.SetError(txtname, "Name cannot be null.");
                }
                if (String.IsNullOrEmpty(txtdescription.Text))
                {
                    _isentitydetailsvalid = false;
                    _errormsg += "Description cannot be null." + Environment.NewLine;
                    _notificationmessageEventname.Invoke(sender, new notificationmessageEventArgs("Description cannot be null.", TAG));
                    errorProvider.SetError(txtdescription, "Description cannot be null.");
                }
                if (String.IsNullOrEmpty(cbostatus.Text))
                {
                    _isentitydetailsvalid = false;
                    _errormsg += "Select Status." + Environment.NewLine;
                    _notificationmessageEventname.Invoke(sender, new notificationmessageEventArgs("Select Status.", TAG));
                    errorProvider.SetError(cbostatus, "Select Status.");
                }
                if (dtp_expected_completion_date.Value == null)
                {
                    _isentitydetailsvalid = false;
                    _errormsg += "Expected Completion Date cannot be null." + Environment.NewLine;
                    _notificationmessageEventname.Invoke(sender, new notificationmessageEventArgs("Expected Completion Date cannot be null.", TAG));
                    errorProvider.SetError(dtp_expected_completion_date, "Expected Completion Date cannot be null.");
                    dtp_expected_completion_date.Focus();
                }

                if (_isentitydetailsvalid)
                {
                    List<responsedto> _responsedto = update_entity_in_database();
                    foreach (var _dto in _responsedto)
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

                    tasks_list_form _frmtasks = (tasks_list_form)this.Owner;
                    _frmtasks.refreshgrid();

                    this.Close();
                }
                else
                {
                    msgboxform.Show(_errormsg, "Validation", msgtype.error);
                    txtname.Focus();
                }
            }
            catch (Exception ex)
            {
                this._notificationmessageEventname.Invoke(this, new notificationmessageEventArgs(ex.Message, TAG));
            }
        }

        List<responsedto> update_entity_in_database()
        {
            List<responsedto> _lstresponse = new List<responsedto>();

            DateTime currentDate = DateTime.Now;
            string dateTimeString = currentDate.ToString("dd-MM-yyyy HH:mm:ss ttt");

            task_dto _task_dto = new task_dto();
            _task_dto.name = txtname.Text;
            _task_dto.description = txtdescription.Text;
            _task_dto.status = cbostatus.Text;
            _task_dto.expected_completion_date = dtp_expected_completion_date.Value.ToString("dd-MM-yyyy HH:mm:ss ttt");
            _task_dto.actual_completion_date = dtp_expected_completion_date.Value.ToString("dd-MM-yyyy HH:mm:ss ttt");
            _task_dto.status = cbostatus.Text;
            _task_dto.created_date = dateTimeString;

            responsedto _mongodb_responsedto = mongodb_api.getInstance(_notificationmessageEventname).save_task_in_mongodb(_task_dto);

            _lstresponse.Add(_mongodb_responsedto);

            responsedto _sqlite_responsedto = sqlite_api.getInstance(_notificationmessageEventname).save_task_in_sqlite(_task_dto);

            _lstresponse.Add(_sqlite_responsedto);

            responsedto _mysql_responsedto = mysql_api.getInstance(_notificationmessageEventname).save_task_in_mysql(_task_dto);

            _lstresponse.Add(_mysql_responsedto);

            responsedto _postgresql_responsedto = postgresql_api.getInstance(_notificationmessageEventname).save_task_in_postgresql(_task_dto);

            _lstresponse.Add(_postgresql_responsedto);

            responsedto _mssql_responsedto = mssql_api.getInstance(_notificationmessageEventname).save_task_in_mssql(_task_dto);

            _lstresponse.Add(_mssql_responsedto);

            return _lstresponse;

        }


        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }




    }
}
