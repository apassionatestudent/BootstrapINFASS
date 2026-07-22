namespace BootstrapINFASS.Models
{
    // Plain object only - no database connection.
    // We just instantiate this in the controller to hold what came in from the AJAX call.
    public class RegisterModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public int? Age { get; set; }
        public string Address { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public RegisterModel() { }

        public RegisterModel(string name, string email, string gender, int? age, string address, string username, string password)
        {
            Name = name;
            Email = email;
            Gender = gender;
            Age = age;
            Address = address;
            Username = username;
            Password = password;
        }

        // Builds the INSERT-style string shown in the popup.
        // This never touches a database - it just formats the values as text.
        public string BuildInsertQuery()
        {
            string query = "INSERT INTO Users VALUES ('" + Name + "','" + Email + "','" + Gender + "','" + Age + "','" + Address + "','" + Username + "','" + Password + "')";
            return query;
        }
    }
}
