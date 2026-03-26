namespace Patron_de_diseno_Decorator_Equipos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)

        {
            cmbArmas.Items.Insert(0, "Selecciona un arma...");
            

            cmbArmas.Items.Add("AWP");
            cmbArmas.Items.Add("Glock-18");
            cmbArmas.Items.Add("M4A1");
            cmbArmas.Items.Add("MAC-10");
            cmbArmas.Items.Add("MP9");
            cmbArmas.Items.Add("USP");

            cmbArmas.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            WeaponComponent arma = null;


            switch (cmbArmas.SelectedItem.ToString())
            {
                case "AWP":
                    arma = new WeaponAWP();
                    break;
                case "Glock-18":
                    arma = new WeaponGlock18();
                    break;
                case "M4A1":
                    arma = new WeaponM4A1();
                    break;
                case "MAC-10":
                    arma = new WeaponMAC10();
                    break;
                case "MP9":
                    arma = new WeaponMP9();
                    break;
                case "USP":
                    arma = new WeaponUSP();
                    break;
            }


            if (chkScope.Checked)
                arma = new AttScope(arma);

            if (chkHandle.Checked)
                arma = new AttHandle(arma);
            if (chkExtendedMag.Checked)
                arma = new AttExtendedMag(arma);

            if (chkSilencer.Checked)
                arma = new AttSilencer(arma);

            if (cmbArmas.SelectedIndex == 0)
            {
                MessageBox.Show("Selecciona un arma válida");
                return;
            }




            textResultado.Text =
                "Arma: " + arma.Nombre + "\r\n" +
                "Descripción: " + arma.Descripcion + "\r\n" +
                "Daño: " + arma.Dano + "\r\n" +
                "Precisión: " + arma.Precision + "\r\n" +
                "Precio: $" + arma.Precio;
        }


    }
}
