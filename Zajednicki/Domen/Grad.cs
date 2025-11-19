using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Zajednicki.Domen
{
    public class Grad :IEntity
    {
        public int idGrad { get; set; }
        public string naziv { get; set; }

        public string NazivTabele => "Grad";

        public string Vrednosti => $"{idGrad}, '{naziv}'";

        public string Uslov => $"idGrad = {idGrad}";

        public string Kolone => "(idGrad, naziv)";

        public string UslovBezAlijasa => $"idGrad = {idGrad}";

        public string Output => "idGrad";

        public string Kriterijum => "naziv";

        public string JoinUslov => "";

        public string UpdateUslov => $"naziv = '{naziv}'";

        public IEntity ProcitajObjekat(SqlDataReader reader)
        {
            return new Grad()
            {
                idGrad = (int)reader["idGrad"],
                naziv = reader["naziv"].ToString()
            };
        }
    
    public override string ToString()
        {
            return naziv;
        }
    }
}
