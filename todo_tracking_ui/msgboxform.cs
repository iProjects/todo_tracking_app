/*
 * User: "kevin mutugi, kevinmk30@gmail.com, +254717769329"
 * Date: 09/23/2018
 * Time: 17:39
 */
using System;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;
using todo_tracking_commonlib;
using todo_tracking_dal;
using System.Runtime.InteropServices;

namespace todo_tracking_ui
{
    /// <summary>
    /// Description of msgboxform.
    /// </summary>
    public partial class msgboxform : Form
    {
        private const int EM_GETLINECOUNT = 0xba;
        [DllImport("user32", EntryPoint = "SendMessageA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int SendMessage(int hwnd, int wMsg, int wParam, int lParam);

        //Constructor, called when the class is initialised.
        public msgboxform()
        {
            //
            // The InitializeComponent() call is required for Windows Forms designer support.
            //
            InitializeComponent();

            //
            // TODO: Add constructor code after the InitializeComponent() call.
            //
        }

        private static msgboxform msgBox = new msgboxform();
        public static DialogResult result = DialogResult.Cancel;

        public static DialogResult Show(string message = "", string title = "", msgtype msg_type = msgtype.info)
        {

            msgBox = new msgboxform();
            msgBox.txtmsg.Text = message; //The text for the label...
            msgBox.Text = title; //Title of form...
            msgBox.btnok.Text = "oK"; //Text on the ok button...
            msgBox.btncancel.Text = "cancel"; //Text on the cancel button...
            msgBox.AcceptButton = msgBox.btnok;
            msgBox.CancelButton = msgBox.btncancel;

            //var _inner_height = msgBox.txtmsg.DisplayRectangle.Size.Height;
            //var _lines = msgBox.txtmsg.Lines.Length;

            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(main_form));

            switch (msg_type)
            {
                case msgtype.info:
                    msgBox.imgmessagetype.Image = ((System.Drawing.Image)(resources.GetObject("imginfo.Image")));
                    break;
                case msgtype.warn:
                    msgBox.imgmessagetype.Image = ((System.Drawing.Image)(resources.GetObject("imgwarn.Image")));
                    break;
                case msgtype.error:
                    msgBox.imgmessagetype.Image = ((System.Drawing.Image)(resources.GetObject("imgerror.Image")));
                    break;
                default:
                    msgBox.imgmessagetype.Image = ((System.Drawing.Image)(resources.GetObject("imginfo.Image")));
                    break;
            }

            //This method is blocking, and will only return once the user
            //clicks ok or closes the form.
            msgBox.ShowDialog();
            return result;
        }

        void MsgboxformLoad(object sender, EventArgs e)
        {
            this.AcceptButton = btnok;
            this.CancelButton = btncancel;
        }

        void BtnokClick(object sender, EventArgs e)
        {
            result = DialogResult.OK;
            DBContract.dialogresult = DialogResult.OK;
            msgBox.Close();
        }

        void BtncancelClick(object sender, EventArgs e)
        {
            result = DialogResult.Cancel;
            DBContract.dialogresult = DialogResult.Cancel;
            msgBox.Close();
        }

        void MsgboxformFormClosing(object sender, FormClosingEventArgs e)
        {
            //			result = DialogResult.Cancel;
            //			DBContract.dialogresult = DialogResult.Cancel;
        }

        private void txtmsg_TextChanged(object sender, EventArgs e)
        {
            //var numberOfLines = SendMessage(txtmsg.Handle.ToInt32(), EM_GETLINECOUNT, 0, 0);
            //var _txt_Height = (txtmsg.Font.Height + 2) * numberOfLines;
            //Console.WriteLine(" txtmsg DisplayRectangle Height " + txtmsg.DisplayRectangle.Height);
            ////this.txtmsg.Height = (txtmsg.Font.Height + 2) * numberOfLines;
            ////txtmsg.ClientSize = new Size(txtmsg.Width, txtmsg.DisplayRectangle.Height);
            ////txtmsg.Height = txtmsg.ClientRectangle.Height;
            ////msgBox.ClientSize = new Size(msgBox.Width, txtmsg.DisplayRectangle.Height * numberOfLines);
            ////msgBox.Height = txtmsg.ClientRectangle.Height * numberOfLines;
            //var _frm_Height = txtmsg.DisplayRectangle.Height + (numberOfLines * _txt_Height);
            //msgBox.Height = _frm_Height;
            //this.ScrollControlIntoView(txtmsg);
        }



    }

    public enum msgtype
    {
        info = 0,
        warn = 1,
        error = 2
    }

}