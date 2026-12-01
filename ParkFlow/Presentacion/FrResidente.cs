using MySqlConnector;
using ParkFlow.DynamicStructure;
using ParkFlow.Infraestructure;
using ParkFlow.Logica;
using ParkFlow.models;
using ParkFlow.Persistence;
using ParkFlow.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace ParkFlow.Presentacion
{
    public partial class FrResidente : Form
    {
        public FrResidente()
        {
            InitializeComponent();
        }

        private static readonly Color ColorPrincipal = Color.FromArgb(30, 64, 130);
        private static readonly Color ColorTexto = Color.FromArgb(31, 41, 55);
        private static readonly Color ColorBorde = Color.FromArgb(210, 215, 222);
        private static readonly Color ColorBloqueado = Color.FromArgb(240, 242, 245);
        private static readonly Color ColorApagado = Color.FromArgb(165, 171, 180);

        private readonly Font _fuenteResaltada = new Font("Segoe UI", 9F, FontStyle.Bold);
        private readonly Image _iconoCarro = Properties.Resources.carro;
        private RepositoryPersonas? _personas;
        private string? _documentoSeleccionado;

        private void FrResidente_Load(object sender, EventArgs e)
        {
            colMovilidad.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colVehiculos.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            try
            {
                _personas = RepositoryPersonas.GetInstance(new PersonaSqlStore());
                CargarResidentes();
                Limpiar();
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo cargar la lista de residentes:", ex, "Residentes");
            }
        }

        private void CargarResidentes()
        {
            if (_personas == null) return;

            string texto = txtBuscar.Text.Trim();

            Lista<Residente> residentes = new Lista<Residente>(_personas.GetAll()
                .OfType<Residente>()
                .Where(r => r.Id.Contains(texto)
                         || r.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
                         || r.Apellido.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList());


            if(cmbOrdenar.SelectedItem != null)
            {
                Ordenamiento.Ordenar(residentes, cmbOrdenar.Text);
            }

            dgvResidentes.AutoGenerateColumns = false;
            dgvResidentes.DataSource = null;
            dgvResidentes.DataSource = residentes.ToList();
            dgvResidentes.ClearSelection();
        }

        private void Limpiar()
        {
            cmbTipoDocumento.SelectedIndex = -1;
            _documentoSeleccionado = null;
            FormHelper.LimpiarCampos(txtDocumento, txtNombre, txtApellido, txtTelefono, txtCorreo);
            chkMovilidad.Checked = false;
            ActualizarEstado(false);
            dgvResidentes.ClearSelection();
        }

        private void ActualizarEstado(bool haySeleccion)
        {
            txtDocumento.Enabled = !haySeleccion;
            txtDocumento.BackColor = haySeleccion ? ColorBloqueado : Color.White;
            pnlDocumento.BackColor = txtDocumento.BackColor;

            btnAgregar.Enabled = !haySeleccion;
            btnActualizar.Enabled = haySeleccion;
            btnEliminar.Enabled = haySeleccion;

            ResaltarBoton(btnAgregar, !haySeleccion);
            ResaltarBoton(btnActualizar, haySeleccion);
        }

        private void ResaltarBoton(Button boton, bool resaltar)
        {
            boton.BackColor = resaltar ? ColorPrincipal : Color.White;
            boton.ForeColor = resaltar ? Color.White : ColorTexto;
            boton.FlatAppearance.BorderColor = resaltar ? ColorPrincipal : ColorBorde;
            boton.Font = resaltar ? _fuenteResaltada : Font;
        }

        private void boton_Paint(object sender, PaintEventArgs e)
        {
            Button boton = (Button)sender;
            if (boton.Enabled) return;

            Rectangle interior = Rectangle.Inflate(boton.ClientRectangle, -2, -2);
            using SolidBrush fondo = new SolidBrush(boton.BackColor);
            e.Graphics.FillRectangle(fondo, interior);
            TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, interior, ColorApagado,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void combo_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox combo = (ComboBox)sender;
            bool esTextoElegido = (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool resaltado = !esTextoElegido && (e.State & DrawItemState.Selected) != 0;

            using SolidBrush fondo = new SolidBrush(resaltado ? dgvResidentes.DefaultCellStyle.SelectionBackColor : Color.White);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            if (e.Index < 0) return;

            TextRenderer.DrawText(e.Graphics, combo.Items[e.Index]?.ToString(), combo.Font, e.Bounds, ColorTexto,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void campo_Paint(object sender, PaintEventArgs e)
        {
            Control campo = (Control)sender;
            using Pen lapiz = new Pen(campo.ContainsFocus ? ColorPrincipal : ColorBorde);
            e.Graphics.DrawRectangle(lapiz, 0, 0, campo.Width - 1, campo.Height - 1);
        }

        private void campo_Redibujar(object sender, EventArgs e)
        {
            ((Control)sender).Invalidate();
        }

        private void campo_Click(object sender, EventArgs e)
        {
            Control campo = sender == lblLupa ? pnlBuscar : (Control)sender;
            campo.Controls[0].Focus();
        }

        private void dgvResidentes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colVehiculos.Index) return;

            if (dgvResidentes.Rows[e.RowIndex].DataBoundItem is Residente residente)
            {
                using var fr = new FrVehiculos(residente);
                fr.ShowDialog(this);
            }
        }


        private void dgvResidentes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colVehiculos.Index)
            {
                dgvResidentes.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = "Ver vehículos";
            }

            if (e.RowIndex >= 0 && e.ColumnIndex == colMovilidad.Index && e.Value is bool movilidad)
            {
                e.Value = movilidad ? "Sí" : "No";
                e.FormattingApplied = true;
            }
        }

        private void dgvResidentes_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colVehiculos.Index || e.Graphics == null) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            int x = e.CellBounds.Left + (e.CellBounds.Width - _iconoCarro.Width) / 2;
            int y = e.CellBounds.Top + (e.CellBounds.Height - _iconoCarro.Height) / 2;
            e.Graphics.DrawImage(_iconoCarro, x, y, _iconoCarro.Width, _iconoCarro.Height);

            e.Handled = true;
        }

        private void dgvResidentes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvResidentes.Rows[e.RowIndex].DataBoundItem is Residente r)
            {
                _documentoSeleccionado = r.Id;
                txtDocumento.Text = r.Id;
                txtNombre.Text = r.Nombre;
                txtApellido.Text = r.Apellido;
                txtTelefono.Text = r.Telefono;
                txtCorreo.Text = r.Correo;
                chkMovilidad.Checked = r.MovilidadReducida;

                FormHelper.SeleccionarTipoDocumento(cmbTipoDocumento, r.TipoDocumento);

                ActualizarEstado(true);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (_personas == null) return;

            if (!DatosValidos()) return;

            try
            {
                Residente nuevo = Residente.Create();
                nuevo.TipoDocumento = cmbTipoDocumento.SelectedItem!.ToString()!.Split('-')[0].Trim();
                nuevo.Id = txtDocumento.Text.Trim();
                nuevo.Nombre = txtNombre.Text.Trim();
                nuevo.Apellido = txtApellido.Text.Trim();
                nuevo.Telefono = txtTelefono.Text.Trim();
                nuevo.Correo = txtCorreo.Text.Trim();
                nuevo.MovilidadReducida = chkMovilidad.Checked;

                _personas.Add(nuevo);
                _personas.Commit();

                CargarResidentes();
                Limpiar();
            }
            catch (InvalidOperationException ex)
            {
                Mensajes.Aviso(ex.Message, "Residentes");
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo guardar:", ex, "Residentes");
                CargarResidentes();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_personas == null || _documentoSeleccionado == null) return;
            if (!Mensajes.Confirmar($"¿Eliminar al Residente {_documentoSeleccionado}?", "Residentes")) return;

            try
            {
                _personas.Delete(_documentoSeleccionado);
                _personas.Commit();
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo eliminar:", ex, "Residentes");
            }
            CargarResidentes();
            Limpiar();

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_personas == null || _documentoSeleccionado == null) return;

            if (!DatosValidos()) return;

            try
            {
                Residente? nuevo = _personas.GetById(_documentoSeleccionado) as Residente;
                if (nuevo == null) return;
                nuevo.TipoDocumento = cmbTipoDocumento.SelectedItem!.ToString()!.Split('-')[0].Trim();
                nuevo.Nombre = txtNombre.Text.Trim();
                nuevo.Apellido = txtApellido.Text.Trim();
                nuevo.Telefono = txtTelefono.Text.Trim();
                nuevo.Correo = txtCorreo.Text.Trim();
                nuevo.MovilidadReducida = chkMovilidad.Checked;

                _personas.Update(nuevo);
                _personas.Commit();

                CargarResidentes();
                Limpiar();
            }
            catch (InvalidOperationException ex)
            {
                Mensajes.Aviso(ex.Message, "Residentes");
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo guardar:", ex, "Residentes");
                CargarResidentes();
            }
        }

        private bool DatosValidos()
        {
            if (cmbTipoDocumento.SelectedItem == null || !Validador.Requeridos(txtDocumento, txtNombre, txtApellido, txtTelefono))
            {
                Mensajes.Aviso("Complete tipo de documento, documento, nombre, apellidos y teléfono.", "Residentes");
                return false;
            }
            string tipo = cmbTipoDocumento.SelectedItem.ToString()!.Split('-')[0].Trim();
            if (tipo != "PA" && !Validador.EsSoloNumeros(txtDocumento.Text.Trim()))
            {
                Mensajes.Aviso("El documento solo debe tener números (excepto pasaporte).", "Residentes");
                return false;
            }
            if (!Validador.EsTelefono(txtTelefono.Text.Trim()))
            {
                Mensajes.Aviso("El teléfono debe tener entre 7 y 10 números.", "Residentes");
                return false;
            }
            string correo = txtCorreo.Text.Trim();
            if (correo != "" && !Validador.EsCorreo(correo))
            {
                Mensajes.Aviso("El correo no tiene un formato válido.", "Residentes");
                return false;
            }
            return true;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarResidentes();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarResidentes();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void cmbOrdenar_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarResidentes();
        }
    }
}
