using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Zajednicki.Domen;
using static System.Net.Mime.MediaTypeNames;

namespace DataBaseBroker
{
    public class GenerickiRepo : IGenerickiRepo
    {

        private Broker broker = new Broker();

        //BROKER-BAZA//
        public void Commit()
        {
           broker.Commit();
        }

        public void OtvoriKonekciju()
        {
            broker.OpenConnection();
        }

        public void ZapocniTransakciju()
        {
            broker.BeginTransaction();
        }

        public void ZatvoriKonekciju()
        {
            broker.CloseConnection();
        }

        /***********************************/
        

        public int Izbrisi(IEntity objekat)
        {
            SqlCommand cmd = broker.CreateCommand();
            cmd.CommandText = $"delete from {objekat.NazivTabele} where {objekat.UslovBezAlijasa}";
            return cmd.ExecuteNonQuery();
        }

        public int Izmeni(IEntity objekat)
        {
            SqlCommand cmd = broker.CreateCommand();
            cmd.CommandText= $"update {objekat.NazivTabele} set {objekat.UpdateUslov} where {objekat.UslovBezAlijasa}";
            return cmd.ExecuteNonQuery();
        }

        

        public List<IEntity> Pretraga(IEntity objekat, string kriterijum)
        {
            List<IEntity> lista = new List<IEntity>();
            SqlCommand cmd = broker.CreateCommand();

            cmd.CommandText = $"SELECT * FROM {objekat.NazivTabele} {objekat.JoinUslov} WHERE {objekat.Kriterijum} LIKE '%{kriterijum}%'";

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(objekat.ProcitajObjekat(reader));
                }
            }
            return lista;
        }

        public List<IEntity> PretragaTekst(IEntity objekat, string kriterijum)
        {
            List<IEntity> lista = new List<IEntity>();
            SqlCommand command = broker.CreateCommand();
            //{ objekat.JoinUslov}
            command.CommandText =
                $"SELECT * FROM {objekat.NazivTabele} {objekat.JoinUslov}" +
                $"WHERE {objekat.Kriterijum} LIKE '%{kriterijum}%'";

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(objekat.ProcitajObjekat(reader));
                }
            }

            return lista;
        }

        public void RollBack()
        {
            broker.Rollback();
        }

        public int Sacuvaj(IEntity objekat)
        {
            SqlCommand cmd = broker.CreateCommand();
            string output = string.IsNullOrWhiteSpace(objekat.Output)
                ? ""
                : $"OUTPUT INSERTED.{objekat.Output}";
            cmd.CommandText = ($"insert into {objekat.NazivTabele} {objekat.Kolone} {output} values ({objekat.Vrednosti})");

            if (string.IsNullOrWhiteSpace(objekat.Output))
            {
                int rows = cmd.ExecuteNonQuery();
                return rows;
            }
            else
            {
                int id = (int)cmd.ExecuteScalar();
                return id;
            }
        }

        public IEntity VratiJedan(IEntity objekat)
        {
            throw new NotImplementedException();
        }

        public List<IEntity> VratiSve(IEntity objekat)
        {
            List<IEntity>list = new List<IEntity>();
            SqlCommand cmd = broker.CreateCommand();
            cmd.CommandText = ($"select * from {objekat.NazivTabele} {objekat.JoinUslov} ");                    
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(objekat.ProcitajObjekat(reader));

                }
            }
            return list;
        }

        public List<IEntity> VratiSveZaNekog(IEntity objekat)
        {
            List<IEntity> lista = new List<IEntity>();
            SqlCommand cmd = broker.CreateCommand();
            cmd.CommandText = $"select * from {objekat.NazivTabele} {objekat.JoinUslov} where {objekat.Uslov}";


            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(objekat.ProcitajObjekat(reader));
                }
            }

            return lista;
        }
    }
    }

