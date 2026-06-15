using CRUD_Usuario.Models;
using CRUD_Usuario.Services;
using CRUD_Usuarios.Models;

namespace CRUD_Usuario
{
    public partial class Form1 : Form
    {
        // Instanciamos el servicio para roles
        private readonly RolService _rolService = new RolService();

        public Form1()
        {
            InitializeComponent();
            // Cargar datos al abrir el formulario
            CargarRoles();
        }

        // Método para mostrar todos los roles en la tabla
        private async void CargarRoles()
        {
            var lista = await _rolService.ObtenerTodosAsync();
            dgvRoles.DataSource = lista;
            dgvRoles.ClearSelection();
        }

        // Botón: Nuevo / Limpiar campos
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtNombre.Focus();
        }

        // Botón: Guardar nuevo rol
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del rol es obligatorio", "Aviso", MessageBoxButtons.Warning);
                return;
            }

            var rol = new Rol
            {
                NombreRol = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            var resultado = await _rolService.CrearAsync(rol);
            MessageBox.Show(resultado.Mensaje, "Información", MessageBoxButtons.Information);

            if (resultado.Exito)
            {
                CargarRoles();
                btnNuevo_Click(null, null);
            }
        }

        // Al hacer clic en una fila de la tabla
        private void dgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvRoles.Rows[e.RowIndex];
            txtId.Text = fila.Cells["IdRol"].Value.ToString();
            txtNombre.Text = fila.Cells["NombreRol"].Value.ToString();
            txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString();
        }

        // Botón: Editar rol seleccionado
        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Seleccione un rol primero", "Aviso", MessageBoxButtons.Warning);
                return;
            }

            var rol = new Rol
            {
                IdRol = int.Parse(txtId.Text),
                NombreRol = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            var resultado = await _rolService.ActualizarAsync(rol);
            MessageBox.Show(resultado.Mensaje, "Información", MessageBoxButtons.Information);

            if (resultado.Exito)
            {
                CargarRoles();
                btnNuevo_Click(null, null);
            }
        }

        // Botón: Eliminar rol seleccionado
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Seleccione un rol primero", "Aviso", MessageBoxButtons.Warning);
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este rol?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxButtons.Question) != DialogResult.Yes)
                return;

            var resultado = await _rolService.EliminarAsync(int.Parse(txtId.Text));
            MessageBox.Show(resultado.Mensaje, "Información", MessageBoxButtons.Information);

            if (resultado.Exito)
            {
                CargarRoles();
                btnNuevo_Click(null, null);
            }
        }
    }
}