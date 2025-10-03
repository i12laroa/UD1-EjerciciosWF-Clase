using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_Ejemplo2WF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            //Crear una variable para guardar todo el mensaje 
            string message = "Tu sistema operativo preferido es ";

            //Comprobamos el check de los botones radio
            message += checkRadioButton(rbWindows);
            message += checkRadioButton(rbLinux);
            message += checkRadioButton(rbMac);

            //Comprobamos el check de las casillas de verificación
            message += ", tus especialidades son: ";

            message += checkSpecialities(chkbWeb);
            message += checkSpecialities(chkbMovile);
            message += checkSpecialities(chkbIA);

            //Para eliminar la última coma
             message = message.TrimEnd(new char[] { ' ', ',' });

            //Por último ponemos el número de horas 
            message += " y el número de horas en el ordenador son ";
            message += $"{nudHour.Value} horas";

            //Mostramos el informe final
            MessageBox.Show(message);
        }

        private string checkSpecialities(CheckBox chkbutton)
        {
            if (chkbutton.Checked) return (chkbutton.Text + ",");
            return "";
        }

        private string checkRadioButton(RadioButton rbutton)
        {
            if (rbutton.Checked) return rbutton.Text;
            return "";
        }
    }
}
