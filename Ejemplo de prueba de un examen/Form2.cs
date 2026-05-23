using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejemplo_de_prueba_de_un_examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(textnota1.Text); // aquí estamos guardando una variable utilizando nuestro TextBox 
            byte nota2 = byte.Parse(textnota2.Text); // aquí estamos guardando una variable utilizando nuestro TextBox
            byte nota3 = byte.Parse(textnota3.Text); // aquí estamos guardando una variable utilizando nuestro TextBox
            float Promedio = ((nota1 + nota2 + nota3) / 3); // esta es la formula de nuestro promedio 
            MessageBox.Show(" El resultado es" + Promedio); // mostramos el resultado en pantalla
        }
    }
}
