using System;
using System.Drawing;
using System.Linq;


namespace POS__VENTA_ACTIVACIONES_LEYDI
{
    public partial class Frmprincipal : Form
    {
        public Frmprincipal()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblBienvenida_Click(object sender, EventArgs e)
        {

        }
    }
}

namespace POS__VENTA_ACTIVACIONES_LEYDI
{
    public class FrmNuevaVenta : Form
    {
        private DataGridView dgv;
        private TextBox txtCodigo;
        private TextBox txtDescripcion;
        private NumericUpDown nudCantidad;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnEliminar;
        private Label lblTotal;
        private Button btnCompletar;

        public FrmNuevaVenta()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Nueva Venta";
            this.BackColor = Color.White;
            this.Dock = DockStyle.Fill;

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.Columns.Add("Codigo", "Código");
            dgv.Columns.Add("Descripcion", "Descripción");
            dgv.Columns.Add("Cantidad", "Cantidad");
            dgv.Columns.Add("Precio", "Precio");
            dgv.Columns.Add("Importe", "Importe");

            var pnlTop = new Panel { Height = 90, Dock = DockStyle.Top, Padding = new Padding(8) };
            txtCodigo = new TextBox { Width = 120, PlaceholderText = "Código" };
            txtDescripcion = new TextBox { Width = 250, PlaceholderText = "Descripción" };
            nudCantidad = new NumericUpDown { Width = 70, Minimum = 1, Value = 1 };
            txtPrecio = new TextBox { Width = 100, PlaceholderText = "Precio" };
            btnAgregar = new Button { Text = "Agregar", Width = 100 };
            btnAgregar.Click += BtnAgregar_Click;

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            flow.Controls.Add(txtCodigo);
            flow.Controls.Add(txtDescripcion);
            flow.Controls.Add(nudCantidad);
            flow.Controls.Add(txtPrecio);
            flow.Controls.Add(btnAgregar);
            pnlTop.Controls.Add(flow);

            var pnlBottom = new Panel { Height = 60, Dock = DockStyle.Bottom, Padding = new Padding(8) };
            lblTotal = new Label { Text = "Total: $0.00", AutoSize = false, Width = 200, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 12F, FontStyle.Bold) };
            btnEliminar = new Button { Text = "Eliminar línea", Width = 120 };
            btnEliminar.Click += BtnEliminar_Click;
            btnCompletar = new Button { Text = "Completar venta", Width = 140 };
            btnCompletar.Click += BtnCompletar_Click;

            var flowBottom = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            flowBottom.Controls.Add(lblTotal);
            flowBottom.Controls.Add(btnEliminar);
            flowBottom.Controls.Add(btnCompletar);
            pnlBottom.Controls.Add(flowBottom);

            this.Controls.Add(dgv);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlTop);
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            decimal precio;
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Ingrese descripción del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0)
            {
                MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cantidad = (int)nudCantidad.Value;
            var importe = precio * cantidad;
            dgv.Rows.Add(txtCodigo.Text.Trim(), txtDescripcion.Text.Trim(), cantidad.ToString(), precio.ToString("F2"), importe.ToString("F2"));
            LimpiarCampos();
            ActualizarTotal();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            foreach (DataGridViewRow r in dgv.SelectedRows)
            {
                dgv.Rows.Remove(r);
            }
            ActualizarTotal();
        }

        private void BtnCompletar_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal total = CalcularTotal();
            var r = MessageBox.Show($"Total de la venta: ${total:F2}\n¿Desea completar la venta?", "Confirmar venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                // Aquí iría la lógica de guardado en base de datos, impresión de ticket, etc.
                MessageBox.Show("Venta completada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgv.Rows.Clear();
                ActualizarTotal();
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtDescripcion.Text = "";
            nudCantidad.Value = 1;
            txtPrecio.Text = "";
            txtDescripcion.Focus();
        }

        private void ActualizarTotal()
        {
            lblTotal.Text = $"Total: ${CalcularTotal():F2}";
        }

        private decimal CalcularTotal()
        {
            decimal total = 0m;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                if (r.Cells["Importe"].Value != null && decimal.TryParse(r.Cells["Importe"].Value.ToString(), out var imp))
                    total += imp;
            }
            return total;
        }
    }
}