using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data.SqlClient;

namespace encuesta
{
    public partial class encuesta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        [WebMethod]
        public static string agrega_encuesta(
          string folio,
          string calidad,
          string tiempo,
          string atencion,
          string comentario)
        {
            if (!(validar_encuesta(folio) == "ausente"))
                return "La encuesta ya fue registrada anteriormente";
            //SqlConnection sqlConnection = new SqlConnection("Data Source=GABIRA1\\SQL2005;Initial Catalog=Tickets;Persist Security Info=True;User ID=sa;Password=; Connect Timeout = 240");
            SqlConnection sqlConnection = new SqlConnection("Data Source=192.168.123.6,1433;Initial Catalog=Tickets2;Persist Security Info=True;User ID=sa;Password=Gabira2026$; Connect Timeout = 0");
            sqlConnection.Open();
            try
            {
                string dia = DateTime.Now.Day.ToString().PadLeft(2, '0');
                string mes = DateTime.Now.Month.ToString().PadLeft(2, '0');
                string anio = DateTime.Now.Year.ToString();
                string fecha = dia + "/" + mes + "/" + anio;
                string str = "INSERT INTO Encuesta(serv_folio, serv_calidad, serv_tiempo, serv_atencion, serv_comentario, serv_fecha, serv_hora)VALUES('" + folio + "', '" + calidad + "', '" + tiempo + "', '" + atencion + "', '" + comentario + "', '" + fecha + "', '" + DateTime.Now.ToShortTimeString() + "')";
                SqlCommand command = sqlConnection.CreateCommand();
                command.CommandText = str;
                command.ExecuteNonQuery();
                command.Dispose();
                return "guardado";
            }
            catch (SqlException ex)
            {
                return "error";
            }
        }

        [WebMethod]
        public static string validar_encuesta(string folio)
        {
            //SqlConnection sqlConnection = new SqlConnection("Data Source=GABIRA1\\SQL2005;Initial Catalog=Tickets;Persist Security Info=True;User ID=sa;Password=; Connect Timeout = 240");
            SqlConnection sqlConnection = new SqlConnection("Data Source=192.168.123.6,1433;Initial Catalog=Tickets2;Persist Security Info=True;User ID=sa;Password=Gabira2026$; Connect Timeout = 0");
            sqlConnection.Open();
            string str1 = "";
            try
            {
                string str2 = "SELECT serv_folio FROM Encuesta WHERE serv_folio = '" + folio + "'";
                SqlCommand command = sqlConnection.CreateCommand();
                command.CommandText = str2;
                SqlDataReader sqlDataReader = command.ExecuteReader();
                if (sqlDataReader.HasRows)
                {
                    while (sqlDataReader.Read())
                        str1 = "encontrado";
                }
                else
                    str1 = "ausente";
                command.Dispose();
                return str1;
            }
            catch (SqlException ex)
            {
                return "error";
            }
        }

        [WebMethod]
        public static string detalle(string folio2)
        {
            //SqlConnection sqlConnection = new SqlConnection("Data Source=GABIRA1\\SQL2005;Initial Catalog=Tickets;Persist Security Info=True;User ID=sa;Password=; Connect Timeout = 240");
            SqlConnection sqlConnection = new SqlConnection("Data Source=192.168.123.6,1433;Initial Catalog=Tickets2;Persist Security Info=True;User ID=sa;Password=Gabira2026$; Connect Timeout = 0");
            sqlConnection.Open();
            string str1 = "";
            string str2 = "";
            string str3 = "<div class='row mb-2'>" + "<div class='col-md-12'>" + "<div class='card-body'>" + "<div class='alert alert-info alert-dismissible'>" + "<h5><i class='icon fas fa-info'></i>Responsable: ";
            try
            {
                string str4 = "SELECT ser_Incidente, ser_Nombre_Atiende  FROM Servicio WHERE ser_ID = '" + folio2 + "'";
                SqlCommand command = sqlConnection.CreateCommand();
                command.CommandText = str4;
                SqlDataReader sqlDataReader = command.ExecuteReader();
                if (sqlDataReader.HasRows)
                {
                    while (sqlDataReader.Read())
                    {
                        str1 = sqlDataReader["ser_Nombre_Atiende"].ToString().Trim();
                        str2 = sqlDataReader["ser_incidente"].ToString().Trim();
                    }
                }
                sqlDataReader.Close();
                sqlDataReader.Dispose();
                command.Dispose();
                return str3 + str1 + "</h5>Incidente: " + str2 + "</div></div></div></div>";
            }
            catch (SqlException ex)
            {
                return "<h2>error</h2>";
            }
        }
    }
}