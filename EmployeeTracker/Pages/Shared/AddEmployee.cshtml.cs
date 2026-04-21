using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Ocsp;

public class AddEmployeeModel : PageModel
{
    public void OnGet()
    {
    }

    public void OnPost()
    {
        string name = Request.Form["fullName"];
        string position = Request.Form["position"];
        string email = Request.Form["email"];

        string connectionString = "server=localhost;port=1108;database=CompanyDB;user=root;password=;";

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            string sql = "INSERT INTO employees (full_name, position, email) VALUES (@name, @position, @email);";

            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@position", position);
                command.Parameters.AddWithValue("@email", email);

                command.ExecuteNonQuery();
            }
        }

        Response.Redirect("/Index");
    }
}
