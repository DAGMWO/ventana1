namespace ventana1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            MessageBox.Show(" " + Convert.ToUInt32( e.KeyChar));

            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                // MessageBox.Show("Tu presionaste el enter");
                txtValor.Text = "Tu presionaste el enter";
            }
            else if (Convert.ToInt32(e)
            /*
            if (e.KeyChar == 'a')
            {
                MessageBox.Show("Presionaste la a minuscula");
            }
            else if (e.KeyChar == 'A')
            {
                MessageBox.Show("Presionaste la A Mayúscila");
            }
            */
            
        }
    }
}
