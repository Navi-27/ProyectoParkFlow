namespace ParkFlow.Tools
{
    internal class EstiloMenu : ToolStripProfessionalRenderer
    {
        public ToolStripItem? OpcionActiva { get; set; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(Color.White);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using Pen lapiz = new Pen(Estilo.Linea);
            e.Graphics.DrawLine(lapiz, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle area = new Rectangle(Point.Empty, e.Item.Size);

            if (e.Item.Selected || e.Item.Pressed)
            {
                using SolidBrush fondo = new SolidBrush(Estilo.Seleccion);
                e.Graphics.FillRectangle(fondo, area);
            }

            if (e.Item == OpcionActiva)
            {
                using SolidBrush marca = new SolidBrush(Estilo.Principal);
                e.Graphics.FillRectangle(marca, 0, area.Height - 3, area.Width, 3);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item == OpcionActiva ? Estilo.Principal : Estilo.Texto;
            base.OnRenderItemText(e);
        }
    }
}
