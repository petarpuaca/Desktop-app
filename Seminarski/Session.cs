using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zajednicki.Domen;

namespace KorisnickiInterfejs
{
    public  class Session
    {
        private static Session instance;
        public static Session Instance => instance ??= new Session();

        public static Zaposleni TrenutnoPrijavljeni { get; set; }
    }
}
