using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rkis5.UserClasses
{
    public class InfoMailRu : InfoEmail
    {
        public InfoMailRu(StringPair emailAdressTo, string subject, string body)
            : base(
                  "smtp.mail.ru",
                  new StringPair("mr.ghuschyan@mail.ru", "Кущян Сергей Саргисович"),
                  "zNyOEClxqIk3GECPlZR",
                  emailAdressTo,
                  subject,
                  body,
                  587)
        {
        }
    }
}
