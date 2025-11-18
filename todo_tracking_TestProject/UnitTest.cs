using System; 
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq; 
using System.Text;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using todo_tracking_commonlib;
using todo_tracking_dal;
using todo_tracking_dto;
using todo_tracking_business;

namespace todo_tracking_TestProject
{
    /// <summary>
    /// Summary description for UnitTest1
    /// </summary>
    [TestClass]
    public class UnitTest
    {
        public string TAG;
        //Event declaration:
        //event for publishing messages to output
        public event EventHandler<notificationmessageEventArgs> _notificationmessageEventname;
        //list to hold messages
        public List<notificationdto> _lstnotificationdto = new List<notificationdto>();

        public UnitTest()
        {
            //
            // TODO: Add constructor logic here
            //

            //Subscribing to the event: 
            //Dynamically:
            //EventName += HandlerName;
            _notificationmessageEventname += notificationmessageHandler;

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

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestMethod_get_tasks()
        {
            //
            // TODO: Add test logic here
            //
            var servers = new BindingList<KeyValuePair<string, string>>();
            servers.Add(new KeyValuePair<string, string>("mssql", "mssql"));
            servers.Add(new KeyValuePair<string, string>("mysql", "mysql"));
            servers.Add(new KeyValuePair<string, string>("postgresql", "postgresql"));
            servers.Add(new KeyValuePair<string, string>("sqlite", "sqlite"));
            servers.Add(new KeyValuePair<string, string>("mongodb", "mongodb"));

            DataTable dt = null;
            bool showinactive = false;
            string query = "";
            string server = "mssql";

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

            StringBuilder sb = new StringBuilder();

            foreach (var task in tasks)
            {
                sb.Append(task.name);
                sb.Append(",  ");
                sb.Append(task.description);
                sb.Append(",  ");
                sb.Append(task.created_date);
                sb.AppendLine("");
            }
            Console.WriteLine(sb.ToString());
        }




    }
}
