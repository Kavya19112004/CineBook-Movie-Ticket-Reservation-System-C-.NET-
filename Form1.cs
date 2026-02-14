using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace movie_ticket
{
    public partial class Form1 : Form
    {
        // Connection String (Update with the correct database path)
        string connString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\Hp\Documents\Movieticket.accdb;";

        OleDbConnection conn;

        public Form1()
        {
            InitializeComponent();
            conn = new OleDbConnection(connString);
            LoadMovies();
            ViewBookingHistory(); // Load bookings at startup
        }

        private void LoadMovies()
        {
            // Populate movie list in ComboBox
            comboBox1.Items.Add("Avatar");
            comboBox1.Items.Add("Avengers");
            comboBox1.Items.Add("Titanic");
            comboBox1.Items.Add("Inception");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Ensure only numeric input for seat count
            if (System.Text.RegularExpressions.Regex.IsMatch(textBox1.Text, "[^0-9]"))
            {
                MessageBox.Show("Please enter only numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Book Ticket
            if (comboBox1.SelectedIndex == -1 || string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please select a movie and enter the number of seats.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                conn.Open();
                string query = "INSERT INTO Bookings (MovieName, Seats) VALUES (@movie, @seats)";
                OleDbCommand cmd = new OleDbCommand(query, conn);
                cmd.Parameters.AddWithValue("@movie", comboBox1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@seats", Convert.ToInt32(textBox1.Text));

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Ticket booked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Clear(); // Clear input
                ViewBookingHistory(); // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // View Booking History
            ViewBookingHistory();
        }

        private void ViewBookingHistory()
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM Bookings";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {
            // You can leave this empty or add functionality
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // You can leave this empty or add functionality
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // You can leave this empty or add functionality
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Clear Form Fields
            comboBox1.SelectedIndex = -1;
            textBox1.Clear();
        }
    }
}
