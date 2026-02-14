using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rkis5.UserClasses
{
    public class InfoGMail : InfoEmail
    {
        public InfoGMail(StringPair emailAdressTo, string subject, string body)
            : base(
                  "smtp.gmail.com",
                  new StringPair("serzekus838@gmail.com", "Кущян Сергей Саргисович"),
                  "vusy jcsk nlif ldxq",
                  emailAdressTo,
                  subject,
                  body,
                  587)
        {
        }
    }
}
