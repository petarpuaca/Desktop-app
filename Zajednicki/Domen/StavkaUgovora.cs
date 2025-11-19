using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Zajednicki.Domen
{
    public class StavkaUgovora : IEntity
        
    {
        [Browsable(false)]
        public Ugovor Ugovor { get; set; } = new Ugovor();
        public int rb { get; set; }
        public decimal iznos { get; set; }
        public int brojDana { get; set; }

        public Vozilo Vozilo { get; set; }
        [Browsable(false)]
        public int stariRb { get; set; }
        [Browsable(false)]
        public int noviRb { get; set; }
        public StavkaUgovora()
        {
            Vozilo = new Vozilo();  
        }

        [Browsable(false)]
        public string NazivTabele => "StavkaUgovora";
        [Browsable(false)]
        public string Vrednosti => $"{Ugovor.idUgovor}, {rb}, {iznos.ToString()}, {brojDana}, {Vozilo.idVozilo}";
        [Browsable(false)]
        public string Uslov => $"StavkaUgovora.idUgovor={Ugovor.idUgovor}";
        [Browsable(false)]
        public string Kolone => "(idUgovor,rb,iznos,brojDana,idVozilo)";
        [Browsable(false)]
        public string UslovBezAlijasa => $"StavkaUgovora.idUgovor={Ugovor.idUgovor} AND rb={rb}";
        [Browsable(false)]
        public string Output => "";
        [Browsable(false)]
        public string Kriterijum => $"StavkaUgovora.idUgovor={Ugovor.idUgovor}";
        [Browsable(false)]
        public string JoinUslov =>
            "JOIN Vozilo on StavkaUgovora.idVozilo = Vozilo.idVozilo ";
            
        [Browsable(false)]
        public string UpdateUslov => $"rb = '{noviRb}', iznos = '{iznos}'," +
            $"brojDana = '{brojDana}',idVozilo='{Vozilo.idVozilo}' ";

        public IEntity ProcitajObjekat(SqlDataReader reader)
        {
            return new StavkaUgovora()
            {

                
                Ugovor= new Ugovor()
                {
                    idUgovor = (int)reader["idUgovor"],
                },
                rb = (int)reader["rb"],
                iznos = (decimal)reader["iznos"],
                brojDana = (int)reader["brojDana"],
                Vozilo= new Vozilo()
                {
                    idVozilo = (int)reader["idVozilo"],
                    model = reader["model"].ToString(),
                    godinaProizvodnje = (int)reader["godinaProizvodnje"],
                    cenaPoDanu = (decimal)reader["cenaPoDanu"]
                }

            };
        }
    }
}
