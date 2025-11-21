using System;
using System.Windows.Forms;
using CapaNegocio;
using CapaDatos; // para la clase Estudiante

namespace CapaPresentacion
{
    public partial class FrmPrincipal : Form
    {
        private EstudianteBLL estudianteService = new EstudianteBLL();

        public FrmPrincipal()
        {
            InitializeComponent();
            RefrescarGrid();
        }

        private void RefrescarGrid()
        {
            var lista = estudianteService.ObtenerEstudiantes();
            dgvEstudiantes.DataSource = null;
            dgvEstudiantes.DataSource = lista;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCarnet.Text))
            {
                MessageBox.Show("Ingrese el carnet.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCarnet.Focus();
                return;
            }

            if (!int.TryParse(txtEdad.Text, out int edad) || edad <= 0)
            {
                MessageBox.Show("Ingrese una edad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return;
            }

            var nuevo = new Estudiante
            {
                Carnet = txtCarnet.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Edad = edad,
                Carrera = txtCarrera.Text.Trim()
            };

            var resultado = estudianteService.AgregarEstudiante(nuevo);
            if (resultado == "OK")
            {
                MessageBox.Show("Estudiante agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                RefrescarGrid();
            }
            else
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string carnet = txtCarnet.Text.Trim();
            if (string.IsNullOrWhiteSpace(carnet))
            {
                MessageBox.Show("Ingrese el carnet a buscar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCarnet.Focus();
                return;
            }

            var encontrado = estudianteService.BuscarEstudiante(carnet);
            if (encontrado != null)
            {
                txtNombre.Text = encontrado.Nombre;
                txtApellido.Text = encontrado.Apellido;
                txtEdad.Text = encontrado.Edad.ToString();
                txtCarrera.Text = encontrado.Carrera;
                MessageBox.Show("Estudiante encontrado.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se encontró estudiante con ese carnet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            RefrescarGrid();
        }

        private void btnAutores_Click(object sender, EventArgs e)
        {
            // Crear una instancia del formulario FrmAutores
            FrmAutores formularioAutores = new FrmAutores();

            // Mostrar el formulario como una ventana modal (bloquea la ventana principal hasta cerrarse)
            formularioAutores.ShowDialog();
        }

        private void LimpiarCampos()
        {
            txtCarnet.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtEdad.Text = "";
            txtCarrera.Text = "";
            txtCarnet.Focus();
        }

        private void dgvEstudiantes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvEstudiantes.Rows[e.RowIndex].DataBoundItem as Estudiante;
                if (fila != null)
                {
                    txtCarnet.Text = fila.Carnet;
                    txtNombre.Text = fila.Nombre;
                    txtApellido.Text = fila.Apellido;
                    txtEdad.Text = fila.Edad.ToString();
                    txtCarrera.Text = fila.Carrera;
                }
            }
        }
    }
}