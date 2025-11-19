using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Zajednicki.Domen
{
    public class Vozilo :IEntity
    {
        public int idVozilo { get; set; }
        public string model { get; set; }
        public int godinaProizvodnje { get; set; }
        public decimal cenaPoDanu { get; set; }

        public string NazivTabele => "Vozilo";

        public string Vrednosti => $"'{model}', {godinaProizvodnje}, {cenaPoDanu.ToString()}";

        public string Uslov => $"idVozilo={idVozilo}";

        public string Kolone => $"(model,godinaProizvodnje,cenaPoDanu)";

        public string UslovBezAlijasa => "";

        public string Output => "idVozilo";
        public string Kriterijum => "model";

        public string JoinUslov => "";

        public string UpdateUslov => "";

        public IEntity ProcitajObjekat(SqlDataReader reader)
        {
            return new Vozilo()
            {
                idVozilo = (int)reader["idVozilo"],
                model = reader["model"].ToString(),
                godinaProizvodnje = (int)reader["godinaProizvodnje"],
                cenaPoDanu = (decimal)reader["cenaPoDanu"]
            };
        }

        public override string ToString()
        {
            return model + " " + $"({godinaProizvodnje.ToString()})";
        }
    }
}
