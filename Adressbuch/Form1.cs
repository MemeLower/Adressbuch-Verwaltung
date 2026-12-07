using Microsoft.Data.Sqlite;
namespace Adressbuch;

public partial class Form1 : Form
{
    private void DatenbankErstellen()
    {
        using var verbindung = new SqliteConnection("Data Source=adressbuch.db");
        verbindung.Open();

        using var befehl = verbindung.CreateCommand();
        befehl.CommandText = """
        CREATE TABLE IF NOT EXISTS Kontakte (
            Id INTEGER PRIMARY KEY,
            Name TEXT,
            Telefonnummer TEXT,
            Adresse TEXT,
            Email TEXT
        );
        """;
        befehl.ExecuteNonQuery();
    }
    public Form1()
    {
        InitializeComponent();
        DatenbankErstellen();
    }

    private void btnAnzeigen_Click(object sender, EventArgs e)
    {
        MessageBox.Show(txtName.Text + "\n" + txtTelefon.Text + "\n" + txtAdresse.Text + "\n" + txtEmail.Text);
        dgvKontakte.Rows.Add(txtName.Text, txtTelefon.Text, txtAdresse.Text, txtEmail.Text);
    }
}
