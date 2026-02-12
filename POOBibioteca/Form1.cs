using System.Diagnostics.Eventing.Reader;

namespace POOBibioteca
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAgregarLibro_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                // 1. Tomamos los datos de los TextBox
                string titulo = txtTitulo.Text;
                string autor = txtAutor.Text;

                // 2. Creamos el texto que aparecerá en la lista
                string nuevoLibro = $"{titulo} - {autor} - Disponible";

                // 3. Lo agregamos al ListBox que encerraste antes
                listBox1.Items.Add(nuevoLibro);

                // 4. Limpiamos los cuadros de texto para el siguiente libro
                txtTitulo.Clear();
                txtAutor.Clear();
            }
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                int indice = listBox1.SelectedIndex;
                string textoActual = listBox1.Items[indice].ToString();

                if (textoActual.Contains("Disponible"))
                {
                    listBox1.Items[indice] = textoActual.Replace("Disponible", "Prestado");
                }
                if (textoActual.Contains("Prestado"))
                {
                    listBox1.Items[indice] = textoActual.Replace("Prestado", "Disponible");
                }
                if (!textoActual.Contains("Devuelto"))
                {
                    listBox1.Items[indice] = textoActual.Replace("Prestado", "Disponible");
                }

                else
                {
                    listBox1.Items[indice] = textoActual.Replace("Devuelto", "Disponible");
                }
            }
        }
       
    }
}
  

