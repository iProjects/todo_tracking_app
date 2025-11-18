using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using todo_tracking_dto;

namespace todo_tracking_commonlib
{
    public class logs_view_model
    {
        public IEnumerable<log_dto> lst_dto { get; set; }
        public log_dto dto { get; set; }
    }
}