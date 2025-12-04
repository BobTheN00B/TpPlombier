using static System.Net.Mime.MediaTypeNames;
using System.Data.SQLite;
using System.Security.Cryptography.Xml;
using System.Windows.Forms;
namespace plombier
{
    public partial class Form1 : Form
    {
        SQLiteConnection m_dbConnection;
            public Form1()
        {
            InitializeComponent();
        }

        private SQLiteConnection GetConnection()
        {
            return new SQLiteConnection("Data Source=planning.db;Version=3;");
        }
       
        private void ChargerClients()
        {
            lstClients.Items.Clear();
            cmbClients.Items.Clear();
            using (var con = GetConnection())
            {
                con.Open();
                var cmd = new SQLiteCommand("SELECT Id, Nom FROM Clients", con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string nom = reader.GetString(1);
                    lstClients.Items.Add(nom);
                    cmbClients.Items.Add(new { Id = id, Nom = nom });
                }
            }
        }

        private void ChargerInterventions()
        {
            lstInterventions.Items.Clear();
            using (var con = GetConnection())
            {
                con.Open();
                var cmd = new SQLiteCommand(
                @"SELECT Clients.Nom, Interventions.Type FROM Interventions JOIN Clients ON Clients.Id = Interventions.ClientId", con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string nom = reader.GetString(0);
                    string type = reader.GetString(1);
                    lstInterventions.Items.Add($"{nom} – {type}");
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // this creates a zero-byte file
            // if the file already exists, it will not be overwritten
            if (!System.IO.File.Exists("planning.db"))
            {
                SQLiteConnection.CreateFile("planning.db");
                string connectionString = "Data Source=planning.db;Version=3;";
                m_dbConnection = new SQLiteConnection(connectionString);
                m_dbConnection.Open();
                // varchar will likely be handled internally as TEXT
                // the (20) will be ignored
                // see https://www.sqlite.org/datatype3.html#affinity_name_examples
                string sql = "CREATE TABLE Clients (\r\n Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n Nom TEXT NOT NULL\r\n);\r\n\r\nCREATE TABLE Interventions(\r\nId INTEGER PRIMARY KEY AUTOINCREMENT,\r\n ClientId INTEGER NOT NULL,\r\n TypeTEXT NOT NULL,\r\n FOREIGN KEY(ClientId) REFERENCES Clients(Id)\r\n); " + "";
                // you could also write sql = "CREATE TABLE IF NOT EXISTS highscores ..."
                SQLiteCommand command = new SQLiteCommand(sql, m_dbConnection);
                command.ExecuteNonQuery();
                m_dbConnection.Close();
            }
            ChargerClients();
            ChargerInterventions();

        }
        private void lblClient_Click(object sender, EventArgs e)
        {

        }

        private void btnAjouterClient_Click(object sender, EventArgs e)
        {
            string nom = txtClient.Text;
            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("Veuillez entrer un nom.");
                return;
            }
            using (var con = GetConnection())
            {
                con.Open();
                var cmd = new SQLiteCommand("INSERT INTO Clients (Nom) VALUES (@nom)",
               con);
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.ExecuteNonQuery();
            }
            txtClient.Clear();
            ChargerClients();
        }
        private void txtClient_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpGestion_Enter(object sender, EventArgs e)
        {

        }

        private void lstClients_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void grpPlan_Enter(object sender, EventArgs e)
        {

        }

        private void lblSelectClient_Click(object sender, EventArgs e)
        {

        }

        private void cmbClients_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblSelectIntervention_Click(object sender, EventArgs e)
        {

        }

        private void cmbTypeIntervention_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnPlanifierIntervention_Click(object sender, EventArgs e)
        {
            if (cmbClients.SelectedItem == null || cmbTypeIntervention.SelectedItem ==null)
            {
                MessageBox.Show("Veuillez sélectionner un client et un type.");
                return;
            }
            dynamic client = cmbClients.SelectedItem;
            int clientId = client.Id;
            string type = cmbTypeIntervention.SelectedItem.ToString();
            using (var con = GetConnection())
            {
                con.Open();
                // Vérif : client a déjà une intervention
                var check = new SQLiteCommand(
                "SELECT COUNT(*) FROM Interventions WHERE ClientId = @id", con);
                check.Parameters.AddWithValue("@id", clientId);
                long count = (long)check.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Ce client a déjà une intervention en attente.");
                    return;
                }
                var cmd = new SQLiteCommand(
                "INSERT INTO Interventions (ClientId, Type) VALUES (@id, @type)",
               con);
                cmd.Parameters.AddWithValue("@id", clientId);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.ExecuteNonQuery();
            }
            ChargerInterventions();
        
        }

        private void lstInterventions_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnRealisee_Click(object sender, EventArgs e)
        {
            if (lstInterventions.SelectedIndex == -1)
            {
                MessageBox.Show("Sélectionnez une intervention.");
                return;
            }
            string[] parts = lstInterventions.SelectedItem.ToString().Split('–');
            string nomClient = parts[0].Trim();
            using (var con = GetConnection())
            {
                con.Open();
                var cmd = new SQLiteCommand(
                @"DELETE FROM Interventions  WHERE ClientId = (SELECT Id FROM Clients WHERE Nom = @nom)", con);                
                cmd.Parameters.AddWithValue("@nom", nomClient);
                cmd.ExecuteNonQuery();
            }
            ChargerInterventions();
        }
    }
}

