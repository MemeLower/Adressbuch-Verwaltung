namespace Adressbuch;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        label1 = new Label();
        txtName = new TextBox();
        btnAnzeigen = new Button();
        label2 = new Label();
        txtAdresse = new TextBox();
        dgvKontakte = new DataGridView();
        HeaderText = new DataGridViewTextBoxColumn();
        HeaderText2 = new DataGridViewTextBoxColumn();
        HeaderText3 = new DataGridViewTextBoxColumn();
        HeaderText4 = new DataGridViewTextBoxColumn();
        label3 = new Label();
        txtTelefon = new TextBox();
        label4 = new Label();
        txtEmail = new TextBox();
        ((System.ComponentModel.ISupportInitialize)dgvKontakte).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(40, 45);
        label1.Name = "label1";
        label1.Size = new Size(49, 20);
        label1.TabIndex = 0;
        label1.Text = "Name";
        // 
        // txtName
        // 
        txtName.Location = new Point(40, 68);
        txtName.Name = "txtName";
        txtName.Size = new Size(125, 27);
        txtName.TabIndex = 1;
        // 
        // btnAnzeigen
        // 
        btnAnzeigen.Location = new Point(40, 101);
        btnAnzeigen.Name = "btnAnzeigen";
        btnAnzeigen.Size = new Size(94, 29);
        btnAnzeigen.TabIndex = 2;
        btnAnzeigen.Text = "Anzeigen";
        btnAnzeigen.UseVisualStyleBackColor = true;
        btnAnzeigen.Click += btnAnzeigen_Click;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(175, 42);
        label2.Name = "label2";
        label2.Size = new Size(61, 20);
        label2.TabIndex = 3;
        label2.Text = "Adresse";
        // 
        // txtAdresse
        // 
        txtAdresse.Location = new Point(175, 68);
        txtAdresse.Name = "txtAdresse";
        txtAdresse.Size = new Size(125, 27);
        txtAdresse.TabIndex = 4;
        // 
        // dgvKontakte
        // 
        dgvKontakte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKontakte.Columns.AddRange(new DataGridViewColumn[] { HeaderText, HeaderText2, HeaderText3, HeaderText4 });
        dgvKontakte.Location = new Point(40, 189);
        dgvKontakte.Name = "dgvKontakte";
        dgvKontakte.RowHeadersWidth = 51;
        dgvKontakte.Size = new Size(714, 188);
        dgvKontakte.TabIndex = 5;
        // 
        // HeaderText
        // 
        HeaderText.HeaderText = "Name";
        HeaderText.MinimumWidth = 6;
        HeaderText.Name = "HeaderText";
        HeaderText.ReadOnly = true;
        HeaderText.Width = 125;
        // 
        // HeaderText2
        // 
        HeaderText2.HeaderText = "Adresse";
        HeaderText2.MinimumWidth = 6;
        HeaderText2.Name = "HeaderText2";
        HeaderText2.ReadOnly = true;
        HeaderText2.Width = 125;
        // 
        // HeaderText3
        // 
        HeaderText3.HeaderText = "Telefonnummer";
        HeaderText3.MinimumWidth = 6;
        HeaderText3.Name = "HeaderText3";
        HeaderText3.Width = 125;
        // 
        // HeaderText4
        // 
        HeaderText4.HeaderText = "Email";
        HeaderText4.MinimumWidth = 6;
        HeaderText4.Name = "HeaderText4";
        HeaderText4.Width = 125;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(317, 42);
        label3.Name = "label3";
        label3.Size = new Size(113, 20);
        label3.TabIndex = 6;
        label3.Text = "Telefonnummer";
        // 
        // txtTelefon
        // 
        txtTelefon.Location = new Point(317, 68);
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Size = new Size(125, 27);
        txtTelefon.TabIndex = 7;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(460, 42);
        label4.Name = "label4";
        label4.Size = new Size(46, 20);
        label4.TabIndex = 8;
        label4.Text = "Email";
        label4.Click += label4_Click;
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(460, 68);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(125, 27);
        txtEmail.TabIndex = 9;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(766, 560);
        Controls.Add(txtEmail);
        Controls.Add(label4);
        Controls.Add(txtTelefon);
        Controls.Add(label3);
        Controls.Add(dgvKontakte);
        Controls.Add(txtAdresse);
        Controls.Add(label2);
        Controls.Add(btnAnzeigen);
        Controls.Add(txtName);
        Controls.Add(label1);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(781, 491);
        Name = "Form1";
        Text = "Adressbuch";
        ((System.ComponentModel.ISupportInitialize)dgvKontakte).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private TextBox txtName;
    private Button btnAnzeigen;
    private Label label2;
    private TextBox txtAdresse;
    private DataGridView dgvKontakte;
    private Label label3;
    private TextBox txtTelefon;
    private DataGridViewTextBoxColumn HeaderText;
    private DataGridViewTextBoxColumn HeaderText2;
    private DataGridViewTextBoxColumn HeaderText3;
    private DataGridViewTextBoxColumn HeaderText4;
    private Label label4;
    private TextBox txtEmail;
}
