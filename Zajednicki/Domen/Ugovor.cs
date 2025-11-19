using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Zajednicki.Domen
{
    public class Ugovor: IEntity
    {
        [Browsable(false)]
        public int idUgovor { get; set; }

        public DateTime datumIzdavanja { get; set; }

        public decimal ukupanIznos { get; set; }

        public int ukupanBrojDana { get; set; }

        public Zaposleni Zaposleni { get; set; }

        public Klijent Klijent { get; set; }

        public BindingList<StavkaUgovora> StavkeUgovora { get; set; }
        public BindingList<StavkaUgovora> StavkeUgovoraZaBrisanje { get; set; }
        [Browsable(false)]
        public Ugovor()
        {
            Zaposleni = new Zaposleni();
            Klijent = new Klijent();
            StavkeUgovora = new BindingList<StavkaUgovora>();
            StavkeUgovoraZaBrisanje = new BindingList<StavkaUgovora>();
        }

        [Browsable(false)]
        public string NazivTabele => "Ugovor";
        [Browsable(false)]
        public string Vrednosti => $"'{datumIzdavanja.ToString("yyyy-MM-dd")}', {ukupanIznos.ToString()}, {ukupanBrojDana}, {Zaposleni.idZaposleni}, {Klijent.idKlijent} ";
        [Browsable(false)]
        public string Uslov => $"idUgovor={idUgovor}";
        [Browsable(false)]
        public string Kolone => "(datumIzdavanja, ukupanIznos, ukupanBrojDana, idZaposleni, idKlijent)";
        [Browsable(false)]
        public string UslovBezAlijasa => $"idUgovor={idUgovor}";
        [Browsable(false)]
        public string Output => "idUgovor";
        [Browsable(false)]
        public string Kriterijum => "ime";
        [Browsable(false)]
        public string JoinUslov => "JOIN Klijent ON Ugovor.idKlijent = Klijent.idKlijent " +
"JOIN Grad ON Klijent.idGrad = Grad.idGrad " +
"JOIN (SELECT idZaposleni, email AS ZaposleniEmail, sifra FROM Zaposleni) Z ON Ugovor.idZaposleni = Z.idZaposleni ";

        [Browsable(false)]
        public string UpdateUslov => $"datumIzdavanja = '{datumIzdavanja:yyyy-MM-dd}', ukupanIznos = '{ukupanIznos}'," +
            $"ukupanBrojDana = '{ukupanBrojDana}', idZaposleni = '{Zaposleni.idZaposleni}', idKlijent='{Klijent.idKlijent}' ";

        public IEntity ProcitajObjekat(SqlDataReader reader)
        {
            return new Ugovor()
            {
                idUgovor = (int)reader["idUgovor"],
                datumIzdavanja = (DateTime)reader["datumIzdavanja"],
                ukupanIznos = (decimal)reader["ukupanIznos"],
                ukupanBrojDana = (int)reader["ukupanBrojDana"],
                Zaposleni = new Zaposleni()
                {
                    idZaposleni = (int)reader["idZaposleni"],
                    email = reader["ZaposleniEmail"].ToString(),
                    sifra = reader["sifra"].ToString(),
                },
                Klijent = new Klijent()
                {
                    idKlijent = (int)reader["idKlijent"],
                    ime = reader["ime"].ToString(),
                    prezime = reader["prezime"].ToString(),
                    telefon = reader["telefon"].ToString(),
                    email = reader["email"].ToString(),
                    Grad = new Grad()
                    {
                        idGrad = (int)reader["idGrad"],
                        naziv = reader["naziv"].ToString()
                    }

                }

            };
        }
    }
}
/*public string prezime { get; set; }
        public string telefon { get; set; }
        public  string email { get; set; }

        public Grad Grad { get; set; }*/