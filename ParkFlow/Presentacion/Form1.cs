using MySqlConnector;
using ParkFlow.Infraestructure;
using ParkFlow.Persistence;
using ParkFlow.Presentacion;
using ParkFlow.Tools;
namespace ParkFlow
{
    public partial class Form1 : Form
    {
        private readonly EstiloMenu _estiloMenu = new EstiloMenu();

        public Form1()
        {
            InitializeComponent();
            AplicarEstilo();
            MostrarUsuario();
            Shown += (s, e) => RevisarConfiguracion();

        }

        private void AplicarEstilo()
        {
            menuStrip1.Renderer = _estiloMenu;

            foreach (MdiClient area in Controls.OfType<MdiClient>())
            {
                area.BackColor = Estilo.Fondo;
            }
        }

        private void Form1_MdiChildActivate(object? sender, EventArgs e)
        {
            _estiloMenu.OpcionActiva = ActiveMdiChild switch
            {
                FrResidente => listaResidentesToolStripMenuItem,
                FrPorteria => porteriaToolStripMenuItem,
                FrVisitas => visitasToolStripMenuItem,
                FrMapa => mapaToolStripMenuItem,
                FrReportes => reportesToolStripMenuItem,
                _ => null
            };
            menuStrip1.Invalidate();
        }

        private void MostrarUsuario()
        {
            Text = $"ParkFlow - {Sesion.UsuarioActual?.NombreUsuario} ({Sesion.UsuarioActual?.Rol})";

            if (Sesion.EsAdmin)
            {
                listaResidentesToolStripMenuItem.Visible = true;
                reportesToolStripMenuItem.Visible = true;
                return;
            }

            listaResidentesToolStripMenuItem.Visible = false; 
            reportesToolStripMenuItem.Visible = false;


        }

        private void RevisarConfiguracion()
        {
            try
            {
                RepositoryParqueaderos plazas = RepositoryParqueaderos.GetInstance(new ParqueaderoSqlStore());
                if (plazas.GetActivas().Any()) return;
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudieron revisar las plazas del parqueadero:", ex, "ParkFlow");
                return;
            }

            if (!Sesion.EsAdmin)
            {
                Mensajes.Aviso("El parqueadero todavía no está configurado. Pida al administrador que lo configure.", "ParkFlow");
                return;
            }

            using FrConfiguracion configuracion = new FrConfiguracion(false);
            if (configuracion.ShowDialog(this) != DialogResult.OK)
            {
                Mensajes.Aviso("El parqueadero quedó sin configurar. Puede hacerlo después desde el Mapa de plazas.", "ParkFlow");
            }
        }

        private void listaResidentesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHelper.OpenForm<FrResidente>(this);
        }

        private void porteriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHelper.OpenForm<FrPorteria>(this);
        }

        private void visitasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHelper.OpenForm<FrVisitas>(this);
        }

        private void mapaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHelper.OpenForm<FrMapa>(this);
        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHelper.OpenForm<FrReportes>(this);
        }


        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Mensajes.Confirmar("¿Desea cerrar sesión?", "ParkFlow")) return;

            foreach (Form hijo in MdiChildren)
            {
                hijo.Close();
            }

            Sesion.Cerrar();
            Hide();

            using (FrLogin login = new FrLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    Close();
                    return;
                }
            }

            MostrarUsuario();
            Show();
            RevisarConfiguracion();
        }

       
    }
}
