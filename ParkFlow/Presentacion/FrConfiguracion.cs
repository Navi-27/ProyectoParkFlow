using MySqlConnector;
using ParkFlow.Infraestructure;
using ParkFlow.Logica;
using ParkFlow.models;
using ParkFlow.Persistence;
using ParkFlow.Tools;
using System.Drawing.Drawing2D;

namespace ParkFlow.Presentacion
{
    internal partial class FrConfiguracion : Form
    {
        private readonly bool _reconfigurar;
        private Distribucion? _distribucion;
        private bool _cargando;

        public FrConfiguracion() : this(false)
        {
        }

        public FrConfiguracion(bool reconfigurar)
        {
            InitializeComponent();
            Estilo.Aplicar(this);
            _reconfigurar = reconfigurar;
        }

        private void FrConfiguracion_Load(object sender, EventArgs e)
        {
            _cargando = true;

            ConfiguracionParqueadero? actual = null;
            try
            {
                actual = RepositoryConfiguracion.GetInstance(new ConfiguracionSqlStore()).GetVigente();
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo leer la configuración actual:", ex, "Configuración");
            }

            ConfiguracionParqueadero valores = actual ?? ConfiguracionParqueadero.Create();
            if (actual == null)
            {
                valores.AnchoTerreno = 30;
                valores.LargoTerreno = 40;
            }

            nudAnchoTerreno.Value = Ajustar(nudAnchoTerreno, valores.AnchoTerreno);
            nudLargoTerreno.Value = Ajustar(nudLargoTerreno, valores.LargoTerreno);
            nudAnchoPlaza.Value = Ajustar(nudAnchoPlaza, valores.AnchoPlaza);
            nudLargoPlaza.Value = Ajustar(nudLargoPlaza, valores.LargoPlaza);
            nudPasillo.Value = Ajustar(nudPasillo, valores.AnchoPasillo);
            nudVisitantes.Value = Ajustar(nudVisitantes, valores.PorcentajeVisitantes);
            nudMovilidad.Value = Ajustar(nudMovilidad, valores.PlazasPorMovilidad);

            Text = _reconfigurar ? "Reconfigurar parqueadero" : "Configuración inicial del parqueadero";
            lblTitulo.Text = Text;
            lblSubtitulo.Text = _reconfigurar
                ? "Cambie las medidas y revise la vista previa. Las plazas que ya no quepan se desactivan; su historial se conserva."
                : "Ingrese las medidas del terreno.";
            lblClave.Visible = _reconfigurar;
            pnlClave.Visible = _reconfigurar;

            _cargando = false;
            Recalcular();
        }

        private static decimal Ajustar(NumericUpDown control, double valor)
        {
            decimal v = (decimal)valor;
            return Math.Min(control.Maximum, Math.Max(control.Minimum, v));
        }

        private void Medida_ValueChanged(object sender, EventArgs e)
        {
            if (!_cargando) Recalcular();
        }

        private ParametrosDistribucion LeerParametros()
        {
            return new ParametrosDistribucion
            {
                AnchoTerreno = (double)nudAnchoTerreno.Value,
                LargoTerreno = (double)nudLargoTerreno.Value,
                AnchoPlaza = (double)nudAnchoPlaza.Value,
                LargoPlaza = (double)nudLargoPlaza.Value,
                AnchoPasillo = (double)nudPasillo.Value,
                PorcentajeVisitantes = (double)nudVisitantes.Value,
                PlazasPorMovilidad = (int)nudMovilidad.Value
            };
        }

        private void Recalcular()
        {
            _distribucion = GeneradorDistribucion.Generar(LeerParametros());
            Distribucion d = _distribucion;

            lblValorPlazas.Text = d.Total.ToString();
            lblDetallePlazas.Text = d.Total == 0
                ? "No cabe ninguna plaza"
                : $"{d.Residentes} resid. · {d.Visitantes} visit. · {d.Movilidad} mov. red.";

            lblValorArea.Text = $"{d.AreaTerreno:0.##} m²";
            lblValorAprovechamiento.Text = $"{d.Aprovechamiento:0.0} %";
            lblValorEstimacion.Text = d.EstimacionPorArea.ToString();

            lblOrientacion.Text = d.Total == 0
                ? "Aumente las medidas del terreno o reduzca el pasillo para que quepan plazas."
                : "";

            btnConfirmar.Enabled = d.Total > 0;
            pbVista.Invalidate();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (_distribucion == null || _distribucion.Total == 0)
            {
                Mensajes.Aviso("Con esas medidas no cabe ninguna plaza.", "Configuración");
                return;
            }

            try
            {
                if (_reconfigurar && !ClaveCorrecta())
                {
                    Mensajes.Aviso("La contraseña del administrador no es correcta.", "Configuración");
                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }

                Distribucion d = _distribucion;
                string pregunta = $"Se crearán {d.Total} plazas: {d.Residentes} de residentes, {d.Visitantes} de visitantes " +
                                  $"y {d.Movilidad} de movilidad reducida.\n¿Desea confirmar la configuración?";
                if (!Mensajes.Confirmar(pregunta, Text)) return;

                UseWaitCursor = true;
                RepositoryConfiguracion configuraciones = RepositoryConfiguracion.GetInstance(new ConfiguracionSqlStore());
                List<string> sinPlaza = configuraciones.Aplicar(ConfiguracionParqueadero.Desde(d), d);

                RepositoryParqueaderos.GetInstance(new ParqueaderoSqlStore()).Recargar();
                RepositoryZonas.GetInstance(new ZonasSqlStore()).Recargar();
                RepositoryNodos.GetInstance(new NodoRutaSqlStore()).Recargar();
                RepositoryAristas.GetInstance(new AristaRutaSqlStore()).Recargar();
                UseWaitCursor = false;

                if (sinPlaza.Count > 0)
                {
                    Mensajes.Info("Estos residentes perdieron su plaza fija y hay que asignarles una nueva:\n" +
                                  string.Join("\n", NombresDe(sinPlaza)), Text);
                }

                Mensajes.Info($"El parqueadero quedó configurado con {d.Total} plazas.", Text);
                DialogResult = DialogResult.OK;
            }
            catch (MySqlException ex)
            {
                UseWaitCursor = false;
                Mensajes.Error("No se pudo guardar la configuración:", ex, Text);
            }
        }

        private bool ClaveCorrecta()
        {
            string usuario = Sesion.UsuarioActual?.NombreUsuario ?? "";
            Usuario? admin = RepositoryUsuarios.GetInstance(new UsuarioSqlStore()).Autenticar(usuario, txtClave.Text);
            return admin != null && admin.Rol == RolUsuario.Admin;
        }

        private static IEnumerable<string> NombresDe(IEnumerable<string> documentos)
        {
            RepositoryPersonas personas = RepositoryPersonas.GetInstance(new PersonaSqlStore());
            foreach (string documento in documentos.Distinct())
            {
                Persona? p = personas.GetById(documento);
                yield return p == null ? documento : $"{p.Nombre} {p.Apellido} ({documento})";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void pbVista_Resize(object sender, EventArgs e)
        {
            pbVista.Invalidate();
        }

        private void pbVista_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_distribucion == null) return;
            DibujoParqueadero.Dibujar(g, pbVista.ClientRectangle, _distribucion, null);
        }
    }
}
