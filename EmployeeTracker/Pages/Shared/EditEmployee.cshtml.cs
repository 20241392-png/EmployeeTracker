using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

public class EditEmployeeModel : PageModel
{
    public int Id { get; set; }

    [BindProperty]
    public string FullName { get; set; }

    [BindProperty]
    public string Position { get; set; }

    [BindProperty]
    public string Email { get; set; }

    string connectionString = "server=localhost;port=1108;database=CompanyDB;user=root;password=;";

    public void OnGet(int id)
    {
        Id = id;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT full_name, position, email FROM employees WHERE id = @id";

            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        FullName = reader["full_name"].ToString();
                        Position = reader["position"].ToString();
                        Email = reader["email"].ToString();
                    }
                }
            }
        }
    }

    public IActionResult OnPost(int id)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"UPDATE employees 
                           SET full_name = @name, 
                               position = @position, 
                               email = @email 
                           WHERE id = @id";

            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@name", FullName);
                cmd.Parameters.AddWithValue("@position", Position);
                cmd.Parameters.AddWithValue("@email", Email);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        return RedirectToPage("/Index");
    }
}
