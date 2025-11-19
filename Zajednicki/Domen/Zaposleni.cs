using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Zajednicki.Domen
{
    public class Zaposleni:IEntity
    {
        public int idZaposleni { get; set; }
        public string email { get; set; }
        public string sifra { get; set; }

        public string NazivTabele => "Zaposleni";

        public string Vrednosti => $"'{email}', '{sifra}'";

        public string Uslov => $"email = '{email}' AND sifra = '{sifra}'";

        public string Kolone => "(email, sifra)";

        public string UslovBezAlijasa => $"idZaposleni = {idZaposleni}";

        public string Output => "idZaposleni";

        public string Kriterijum => "email";

        public string JoinUslov => "";

        public string UpdateUslov => $"email = '{email}', sifra = '{sifra}'";

        public IEntity ProcitajObjekat(SqlDataReader reader)
        {
            return new Zaposleni
            {
                idZaposleni = (int)reader["idZaposleni"],
                email = reader["email"].ToString(),
                sifra = reader["sifra"].ToString()
            };
        }
        public override string ToString()
        {
            return email;
        }
    }
}
