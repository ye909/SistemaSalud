using SistemaSalud.Controles;
using SistemaSalud.Front_End;
using SistemaSalud.Module;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace SistemaSalud.ConexionBD
{
  
    public class ConexionCitas
    {
        string Linkconexionestado = "Server=DESKTOP-9GDVFAJ\\SQLEXPRESS;Database=SisemaSalud;Trusted_Connection=True";

        public object password { get; private set; }

        public DataTable selectCitas()
        {
            using (SqlConnection conn = new SqlConnection(Linkconexionestado))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Citas", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable selectFormulacionMedica(string nombrePaciente)
        {
            using (SqlConnection conn = new SqlConnection(Linkconexionestado))
            {
                string query = "SELECT NombrePaciente,MotivoCita, FechaAsignacion, NombreMedico, Tratamiento, Observaciones, Diagnostico, DocumentoPaciente, EspecialidadMedico, FechaConsulta " +
                               "FROM FormulacionMedica WHERE NombrePaciente = @NombrePaciente";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@NombrePaciente", nombrePaciente);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public void InsertCitas(VSCitas CPersona)
        {
 

            using (SqlConnection conexion = new SqlConnection(Linkconexionestado))
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Citas " +
                    "(Nombres, Apellidos, Documento, TipoDocumento, Telefono, MotivoCita, FechaCita, Observacion, Horario) " +
                    "VALUES (@Nombres, @Apellidos, @Documento, @TipoDocumento, @Telefono, @MotivoCita, @FechaCita, @Observacion, @Horario)",
                    conexion);

                cmd.Parameters.AddWithValue("@Nombres", CPersona.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", CPersona.Apellidos);
                cmd.Parameters.AddWithValue("@Documento", CPersona.Documento);
                cmd.Parameters.AddWithValue("@TipoDocumento", CPersona.TipoDocumento);
                cmd.Parameters.AddWithValue("@Telefono", CPersona.Telefono);
                cmd.Parameters.AddWithValue("@MotivoCita", CPersona.MotivoCita);
                cmd.Parameters.AddWithValue("@FechaCita", CPersona.FechaCita);
                cmd.Parameters.AddWithValue("@Observacion", CPersona.Observacion);
                cmd.Parameters.AddWithValue("@Horario", CPersona.Horario);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void insertResgistro(RegistroUser datospersonales)
        {
            using (SqlConnection conexion = new SqlConnection(Linkconexionestado))
            {
                SqlCommand cmd = new SqlCommand(@"
            INSERT INTO RegistroUsuarioSalud (
                Nombres, Apellidos, Documento, TipoDocumento, Telefono, Direccion,
                Genero, Email, Contraseña, Eps, FechaNacimiento,
                NombresEmergencia, ApellidosEmergencia, TelefonoEmergencia,
                ParentescoEmergencia, FechaRegistro
            ) VALUES (
                @Nombres, @Apellidos, @Documento, @TipoDocumento, @Telefono, @Direccion,
                @Genero, @Email, @Contraseña, @Eps, @FechaNacimiento,
                @NombresEmergencia, @ApellidosEmergencia, @TelefonoEmergencia,
                @ParentescoEmergencia, @FechaRegistro
            )", conexion);

                cmd.Parameters.AddWithValue("@Nombres", datospersonales.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", datospersonales.Apellidos);
                cmd.Parameters.AddWithValue("@Documento", datospersonales.Documento);
                cmd.Parameters.AddWithValue("@TipoDocumento", datospersonales.TipoDocumento);
                cmd.Parameters.AddWithValue("@Telefono", datospersonales.Telefono);
                cmd.Parameters.AddWithValue("@Direccion", datospersonales.Direccion);
                cmd.Parameters.AddWithValue("@Genero", datospersonales.Genero);
                cmd.Parameters.AddWithValue("@Email", datospersonales.Email);
                cmd.Parameters.AddWithValue("@Contraseña", datospersonales.Contraseña);
                cmd.Parameters.AddWithValue("@Eps", datospersonales.Eps);

                cmd.Parameters.AddWithValue("@Estado", datospersonales.Estado);
                cmd.Parameters.AddWithValue("@Ciudad", datospersonales.Ciudad);
                cmd.Parameters.AddWithValue("@EstadoCivil", datospersonales.EstadoCivil);
                cmd.Parameters.AddWithValue("@Nacionalidad", datospersonales.Nacionalidad);
                cmd.Parameters.AddWithValue("@Alergias", datospersonales.Alergias);
                cmd.Parameters.AddWithValue("@Medicamentos", datospersonales.Medicamentos);
                cmd.Parameters.AddWithValue("@Peso", datospersonales.Peso);
                cmd.Parameters.AddWithValue("@Estatura", datospersonales.Estatura);
                cmd.Parameters.AddWithValue("@EnfermedadesCronicas", datospersonales.EnfermedadesCronicas);
                cmd.Parameters.AddWithValue("@FechaRegistro", datospersonales.FechaRegistro);
                cmd.Parameters.AddWithValue("@FechaNacimiento", datospersonales.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Rol", datospersonales.Rol);

                cmd.Parameters.AddWithValue("@Estencion", datospersonales.Estencion);
                cmd.Parameters.AddWithValue("@Rutas", datospersonales.Rutas);

                cmd.Parameters.AddWithValue("@NombresEmergencia", datospersonales.NombresEmergencia);
                cmd.Parameters.AddWithValue("@ApellidosEmergencia", datospersonales.ApellidosEmergencia);
                cmd.Parameters.AddWithValue("@TelefonoEmergencia", datospersonales.TelefonoEmergencia);
                cmd.Parameters.AddWithValue("@ParentescoEmergencia", datospersonales.ParentescoEmergencia);
               


                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void  EliminarCitas(int ICitas)
        {
            using (SqlConnection conexion = new SqlConnection(Linkconexionestado))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Citas WHERE IdCita = @IdCita", conexion);
                cmd.Parameters.AddWithValue("@IdCita", ICitas);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

       


            public bool ValidarLogin(RegistroUser usuario)
        {
            using (SqlConnection conexion = new SqlConnection(Linkconexionestado))
            {
                string query = "SELECT COUNT(*) FROM Registro WHERE Email = @Email AND  Contraseña= @Contraseña";

                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@Email", usuario.Email);
                comando.Parameters.AddWithValue("@Contraseña", usuario.Contraseña); // ⚠️ No recomendado guardar contraseñas planas

                conexion.Open();
                int count = (int)comando.ExecuteScalar();

                return count > 0; // Devuelve true si existe un usuario
            }
        }

    }
}
       

