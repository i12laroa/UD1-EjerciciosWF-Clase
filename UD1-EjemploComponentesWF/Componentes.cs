using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_EjemploComponentesWF
{
    public partial class Componentes : Form
    {
        private int seconds = 0;

        public Componentes()
        {
            InitializeComponent();
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            //Uso del componente errorProvider

            if (string.IsNullOrEmpty(txtUser.Text))
            {
                
                errorUser.SetError(txtUser,"En este campo debes escribir un nombre");

            }
            else
            {
                errorUser.Clear();
                lbUser.Text = txtUser.Text;
                lbUser.Visible = true;

                lvUsers.Items.Add(txtUser.Text);
                txtUser.Clear();
                txtUser.Focus();
                //Activamos el reloj para mostrar la hora
                timer1.Start();
            }

              

        }

        private void lvUsers_MouseHover(object sender, EventArgs e)
        {
            Cursor = Cursors.Cross;
        }

        private void lvUsers_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;

            if (seconds == 5)
            {
                lbTimer.Visible = false;
                timer1.Stop();
                seconds = 0;
            }
            else
            {
                lbTimer.Text = DateTime.Now.ToString("hh:mm:ss");
                lbTimer.Visible = true;
            }
            
        }
    }
}
