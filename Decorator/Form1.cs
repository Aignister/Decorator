namespace Decorator_Bridge
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        WeaponComponent arma = null;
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
            
            chkFire.Enabled = chkInspect.Enabled = chkReload.Enabled = false;
            textDisparar.Text = textInspeccionar.Text = textRecargar.Text = "";
        }

        private void btnPedir_Click(object sender, EventArgs e)
        {
            if (cmbArmas.SelectedIndex == 0)
            {
                MessageBox.Show("Selecciona un arma válida");
                return;
            }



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

            textResultado.Text =
                "Arma: " + arma.Nombre + "\r\n" +
                "Descripción: " + arma.Descripcion + "\r\n" +
                "Daño: " + arma.Dano + "\r\n" +
                "Precisión: " + arma.Precision + "\r\n" +
                "Precio: $" + arma.Precio;

            
            chkFire.Enabled = chkInspect.Enabled = chkReload.Enabled = true;





        }

        private void chkFire_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkFire.Checked)
            {
                textDisparar.Text = "";
                return;
            }

            if (arma == null)
            {
                textDisparar.Text = " No hay arma";
                return;
            }

            textDisparar.AppendText(arma.Disparar() + Environment.NewLine);
        }

        private void chkInspect_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkInspect.Checked)
            {
                textInspeccionar.Text = "";
                return;
            }

            if (arma == null)
            {
                textInspeccionar.Text = " No hay arma";
                return;
            }

            textInspeccionar.AppendText(arma.Inspeccionar() + Environment.NewLine);
        }

        private void chkReload_CheckedChanged(object sender, EventArgs e)
        {
            if (!chkReload.Checked)
            {
                textRecargar.Text = "";
                return;
            }

            if (arma == null)
            {
                textRecargar.Text = " No hay arma";
                return;
            }

            textRecargar.AppendText(arma.Recargar() + Environment.NewLine);
        }

        private void materialLabel1_Click(object sender, EventArgs e)
        {

        }

        private void textRecargar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
