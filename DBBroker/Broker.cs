using System.Data.SqlClient;

namespace DBBroker
{
    public class Broker
    {
        SqlConnection connection;
        SqlTransaction transaction;

        public Broker()
        {
            connection = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BibliotekaProjekat;Integrated Security=True;TrustServerCertificate=True;");
        }
        public SqlCommand KreirajKomandu()
        {
            SqlCommand command = new SqlCommand("", connection, transaction);
            return command;
        }

        public void OpenConnection()
        {
            connection.Open();
        }

        public void CloseConnection()
        {
            if (connection != null & connection.State != System.Data.ConnectionState.Closed)
            {
                connection.Close();
            }
        }

        public void BeginTransakcion()
        {
            transaction = connection.BeginTransaction();
            //Transakcija = više SQL komandi koje se izvršavaju kao celina
            //Ako bilo koja ne uspe, sve se poništava(rollback)
        }
        public void Commit()
        {
            if (transaction != null) // Ako su sve komande u transakciji prošle — potvrdi promene u bazi.
            
}
