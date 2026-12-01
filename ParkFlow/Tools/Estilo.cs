namespace ParkFlow.Tools
{
    internal static class Estilo
    {
        public const string Campo = "campo";

        public static readonly Color Fondo = Color.FromArgb(240, 242, 245);
        public static readonly Color Principal = Color.FromArgb(30, 64, 130);
        public static readonly Color Texto = Color.FromArgb(31, 41, 55);
        public static readonly Color TextoSuave = Color.FromArgb(107, 114, 128);
        public static readonly Color Apagado = Color.FromArgb(165, 171, 180);
        public static readonly Color Borde = Color.FromArgb(210, 215, 222);
        public static readonly Color Linea = Color.FromArgb(225, 228, 233);
        public static readonly Color Seleccion = Color.FromArgb(232, 238, 248);

        public static void Aplicar(Control raiz)
        {
            foreach (Control control in raiz.Controls)
            {
                if (control is DataGridView tabla)
                {
                    AplicarTabla(tabla);
                    continue;
                }

                if (control is ComboBox combo) AplicarCombo(combo);
                else if (control is ListBox lista) AplicarLista(lista);
                else if (control is Button boton) boton.Paint += Boton_Paint;
                else if (control is Panel panel && Equals(panel.Tag, Campo)) AplicarCampo(panel);

                Aplicar(control);
            }
        }

        private static void AplicarCampo(Panel panel)
        {
            panel.Paint += Campo_Paint;
            panel.Click += (s, e) => EnfocarCampo(panel);
            panel.Enter += (s, e) => panel.Invalidate();
            panel.Leave += (s, e) => panel.Invalidate();
            panel.Resize += (s, e) => panel.Invalidate();

            foreach (Control control in panel.Controls)
            {
                if (control is Label icono)
                {
                    icono.Click += (s, e) => EnfocarCampo(panel);
                    continue;
                }

                control.EnabledChanged += (s, e) => PintarFondo(panel, control);
                PintarFondo(panel, control);
            }
        }

        private static void EnfocarCampo(Panel panel)
        {
            panel.Controls.Cast<Control>().FirstOrDefault(c => c is not Label && c.TabStop)?.Focus();
        }

        private static void PintarFondo(Panel panel, Control control)
        {
            bool bloqueado = !control.Enabled || control is TextBoxBase { ReadOnly: true };
            panel.BackColor = bloqueado ? Fondo : Color.White;
            control.BackColor = panel.BackColor;
        }

        private static void Campo_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;

            using Pen lapiz = new Pen(panel.ContainsFocus ? Principal : Borde);
            e.Graphics.DrawRectangle(lapiz, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private static void Boton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button boton || boton.Enabled) return;

            Rectangle interior = Rectangle.Inflate(boton.ClientRectangle, -2, -2);
            using SolidBrush fondo = new SolidBrush(boton.BackColor);
            e.Graphics.FillRectangle(fondo, interior);
            TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, interior, Apagado,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static void AplicarCombo(ComboBox combo)
        {
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.FlatStyle = FlatStyle.Flat;
            combo.ItemHeight = combo.Font.Height + 2;
            combo.DrawItem += Combo_DrawItem;
            combo.SizeChanged += (s, e) => RecortarBorde(combo);
            RecortarBorde(combo);
        }

        private static void RecortarBorde(ComboBox combo)
        {
            combo.Region = new Region(Rectangle.Inflate(new Rectangle(Point.Empty, combo.Size), -1, -1));
        }

        private static void Combo_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ComboBox combo) return;

            bool esTextoElegido = (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool resaltado = !esTextoElegido && (e.State & DrawItemState.Selected) != 0;

            using SolidBrush fondo = new SolidBrush(resaltado ? Seleccion : combo.BackColor);
            e.Graphics.FillRectangle(fondo, e.Bounds);

            if (e.Index < 0) return;

            TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font, e.Bounds,
                combo.Enabled ? Texto : TextoSuave,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private static void AplicarLista(ListBox lista)
        {
            lista.DrawMode = DrawMode.OwnerDrawFixed;
            lista.ItemHeight = lista.Font.Height + lista.LogicalToDeviceUnits(16);
            lista.DrawItem += Lista_DrawItem;
        }

        private static void Lista_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ListBox lista || e.Index < 0) return;

            bool elegido = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush fondo = new SolidBrush(elegido ? Seleccion : lista.BackColor))
            {
                e.Graphics.FillRectangle(fondo, e.Bounds);
            }

            if (elegido)
            {
                using SolidBrush marca = new SolidBrush(Principal);
                e.Graphics.FillRectangle(marca, e.Bounds.X, e.Bounds.Y, lista.LogicalToDeviceUnits(3), e.Bounds.Height);
            }

            Rectangle area = e.Bounds;
            area.X += lista.LogicalToDeviceUnits(12);
            area.Width -= lista.LogicalToDeviceUnits(12);
            TextRenderer.DrawText(e.Graphics, lista.GetItemText(lista.Items[e.Index]), lista.Font, area,
                elegido ? Principal : Texto,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private static void AplicarTabla(DataGridView tabla)
        {
            tabla.AllowUserToResizeRows = false;
            tabla.BackgroundColor = Color.White;
            tabla.BorderStyle = BorderStyle.None;
            tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabla.GridColor = Linea;
            tabla.EnableHeadersVisualStyles = false;
            tabla.RowTemplate.Height = tabla.LogicalToDeviceUnits(37);

            tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = tabla.LogicalToDeviceUnits(40);
            tabla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TextoSuave,
                Padding = new Padding(6, 0, 4, 0),
                SelectionBackColor = Color.White,
                SelectionForeColor = TextoSuave,
                WrapMode = DataGridViewTriState.True
            };
            tabla.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Texto,
                Padding = new Padding(6, 0, 4, 0),
                SelectionBackColor = Seleccion,
                SelectionForeColor = Texto,
                WrapMode = DataGridViewTriState.True
            };
        }
    }
}
