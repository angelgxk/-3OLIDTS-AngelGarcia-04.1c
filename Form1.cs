using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1️⃣ Capturamos los valores de las cajas de texto
            string nombre = tbnombre.Text;
            string apellidos = tbApellidos.Text;
            string tel = tbTelefono.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;

            // 2️⃣ Validamos que no haya campos vacíos
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(tel) ||
                string.IsNullOrWhiteSpace(edad) ||
                string.IsNullOrWhiteSpace(estatura))
            {
                MessageBox.Show("Por favor complete todos los campos.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3️⃣ Determinamos género
            string genero = "";
            if (rbFemenino.Checked)
                genero = "Femenino";
            else if (rbMasculino.Checked)
                genero = "Masculino";

            // 4️⃣ Creamos el texto a guardar
            string datos = $"Nombre: {nombre}\n" +
                           $"Apellidos: {apellidos}\n" +
                           $"Teléfono: {tel}\n" +
                           $"Edad: {edad}\n" +
                           $"Estatura: {estatura}\n" +
                           $"Género: {genero}\n";

            // 5️⃣ Ruta al archivo (con @ para evitar errores de escape)
            string ruta = @"C:\Users\choise\Documents\datos.txt";

            // 6️⃣ Guardamos en archivo (append si ya existe)
            bool archivoExiste = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if (archivoExiste)
                    writer.WriteLine();

                writer.WriteLine(datos);
            }

            // 7️⃣ Mostramos confirmación
            MessageBox.Show(datos, "Valores ingresados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 8️⃣ Opcional: limpiar campos después de guardar
            tbnombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
`