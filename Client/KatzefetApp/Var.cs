using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using KatzefetApp.ServiceReference1;


namespace KatzefetApp
{
    public static class Var
    {
        public static Service1Client service1Client = new Service1Client();
    }
}
