using Microsoft.Data.SqlClient;
using Univerdade5by5.Models;
using Universidade5by5.Data;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();

                string query = "INSERT INTO Aluno (RA, Nome, CPF) VALUES (@RA, @Nome, @CPF)";

                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", student.RA);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }

        public bool ExecInsererirStudent(Student student)
        {
            try
            {
                Connection.Open();

                string queryAluno = "EXEC SP_CadastrarAluno @pRA = @RA,@pNOME = @Nome, @pCPF = @CPF, @pTelefone = @Telefone, @pTipoTelefone = @TipoTelefone ";

                SqlCommand command = new SqlCommand(queryAluno, Connection);

                command.Parameters.AddWithValue("@RA", student.RA);
                command.Parameters.AddWithValue("@Nome", student.Name);
                command.Parameters.AddWithValue("@CPF", student.CPF);

                if (student.Phones.Count > 0)
                {
                    command.Parameters.AddWithValue("@Telefone", student.Phones[0].Number);
                    command.Parameters.AddWithValue("@TipoTelefone", student.Phones[0].Type);
                }
                else
                {
                    command.Parameters.AddWithValue("@Telefone", DBNull.Value);
                    command.Parameters.AddWithValue("@TipoTelefone", DBNull.Value);
                }

                command.ExecuteNonQuery();

                return true;
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }
    }
}
