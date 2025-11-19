using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Zajednicki.Domen
{
    public class Klijent : IEntity
    {
        [Browsable(false)]
        public int idKlijent { get; set; }
        public string ime { get; set; }

        public string prezime { get; set; }
        public string telefon { get; set; }
        public  string email { get; set; }
        
        public Klijent()
        {
            Grad= new Grad();
            
        }

        public Grad Grad { get; set; }
        [Browsable(false)]
        public string NazivTabele => "Klijent";
        [Browsable(false)]
        public string Vrednosti => $"'{ime}', '{prezime}', '{telefon}', '{email}', {Grad.idGrad.ToString()}";
        [Browsable(false)]
        public string Uslov => $"idKlijent={idKlijent}";
        [Browsable(false)]
        public string Kolone => "(ime, prezime, telefon, email, idGrad)";
        [Browsable(false)]
        public string UslovBezAlijasa => $"idKlijent={idKlijent}";
        [Browsable(false)]
        public string Output => "idKlijent";
        [Browsable(false)]
        public string Kriterijum => "email";
        [Browsable(false)]
        public string JoinUslov => "JOIN Grad on Klijent.idGrad = Grad.idGrad";
        [Browsable(false)]
        public string UpdateUslov => $"ime = '{ime}', prezime = '{prezime}'," +
            $"telefon = '{telefon}', email = '{email}', idGrad='{Grad.idGrad}' ";

        public IEntity ProcitajObjekat(SqlDataReader reader)
        {


            //for (int i = 0; i < reader.FieldCount; i++)
            //{
            //    System.Diagnostics.Debug.WriteLine(">> Kolona: " + reader.GetName(i));
            //}
            //provera za pravilno citanje kolona;

            return new Klijent()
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

            };
        }

        public override string ToString()
        {
            return ime +" "+ prezime+" "+$"({email})";
        }
    }
}
