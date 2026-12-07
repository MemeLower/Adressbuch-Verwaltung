namespace Adressbuch;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnAnzeigen_Click(object sender, EventArgs e)
    {
        MessageBox.Show(txtName.Text + "\n" + txtTelefon.Text + "\n" + txtAdresse.Text + "\n" + txtEmail.Text);
        dgvKontakte.Rows.Add(txtName.Text, txtTelefon.Text, txtAdresse.Text, txtEmail.Text);
    }

    private void label4_Click(object sender, EventArgs e)
    {

    }
}
