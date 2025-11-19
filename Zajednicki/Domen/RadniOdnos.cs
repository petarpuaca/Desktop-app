using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Zajednicki.Domen
{
    public class RadniOdnos :IEntity
    {
        public int idRadniOdnos { get; set; }

        public string vrsta { get; set; }

        public decimal plata { get; set; }

        public int brojMeseci { get; set; }

        public string NazivTabele => "RadniOdnos";

        public string Vrednosti => $"'{vrsta}', {plata.ToString()}, {brojMeseci}";

        public string Uslov => "";

        public string Kolone => "(vrsta, plata, brojMeseci)";

        public string UslovBezAlijasa => "";

        public string Output => "";

        public string Kriterijum => "";

        public string JoinUslov => "";

        public string UpdateUslov => "";

        public IEntity ProcitajObjekat(SqlDataReader reader)
        {
            return new RadniOdnos()
            {
                idRadniOdnos = (int)reader["idRadniOdnos"],
                vrsta = reader["vrsta"].ToString(),
                plata = (decimal)reader["plata"],
                brojMeseci = (int)reader["brojMeseci"]
              

            };
        }
    }
}
