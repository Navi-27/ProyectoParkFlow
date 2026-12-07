using MySqlConnector;
using ParkFlow.DynamicStructure;
using ParkFlow.Infraestructure;
using ParkFlow.Logica;
using ParkFlow.models;
using ParkFlow.Persistence;
using ParkFlow.Tools;

namespace ParkFlow.Presentacion
{
    internal partial class FrConfiguracion : Form
    {
        private ConfiguracionParqueadero _actual = ConfiguracionParqueadero.Create();
        private Distribucion? _distribucion;

        public FrConfiguracion()
        {
            InitializeComponent();
            Estilo.Aplicar(this);
        }

        private void FrConfiguracion_Load(object sender, EventArgs e)
        {
            try
            {
                _actual = RepositoryConfiguracion.GetInstance(new ConfiguracionSqlStore()).GetVigente() ?? _actual;
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo leer la configuración actual:", ex, "Configuración");
            }

            txtAncho.Text = _actual.AnchoTerreno.ToString();
            txtLargo.Text = _actual.LargoTerreno.ToString();
        }

        private void Medida_TextChanged(object sender, EventArgs e)
        {
            Recalcular();
        }

        private void Recalcular()
        {
            _distribucion = null;
            btnGuardar.Enabled = false;
            lblDetalle.Text = "";
            lblEstimacion.Text = "";

            if (!double.TryParse(txtAncho.Text, out double ancho) || !double.TryParse(txtLargo.Text, out double largo)
                || ancho < 10 || ancho > 200 || largo < 10 || largo > 200)
            {
                lblPlazas.Text = "Escriba medidas entre 10 y 200 m";
                return;
            }

            ParametrosDistribucion parametros = _actual.Parametros();
            parametros.AnchoTerreno = ancho;
            parametros.LargoTerreno = largo;
            _distribucion = GeneradorDistribucion.Generar(parametros);

            Distribucion d = _distribucion;
            lblPlazas.Text = $"Caben {d.Total} plazas";
            lblDetalle.Text = $"{d.Residentes} residentes · {d.Visitantes} visitantes · {d.Movilidad} movilidad reducida";
            lblEstimacion.Text = $"Estimación teórica por área: {d.EstimacionPorArea} plazas";
            btnGuardar.Enabled = d.Total > 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_distribucion == null) return;

            Distribucion d = _distribucion;
            if (!Mensajes.Confirmar($"Se guardará el parqueadero con {d.Total} plazas. ¿Desea continuar?", Text)) return;

            try
            {
                UseWaitCursor = true;
                Lista<string> sinPlaza = RepositoryConfiguracion.GetInstance(new ConfiguracionSqlStore())
                    .Aplicar(ConfiguracionParqueadero.Desde(d), d);

                RepositoryParqueaderos.GetInstance(new ParqueaderoSqlStore()).Recargar();
                RepositoryZonas.GetInstance(new ZonasSqlStore()).Recargar();
                RepositoryNodos.GetInstance(new NodoRutaSqlStore()).Recargar();
                RepositoryAristas.GetInstance(new AristaRutaSqlStore()).Recargar();

                if (sinPlaza.Count > 0)
                {
                    Mensajes.Info("Estos residentes perdieron su plaza fija y hay que asignarles una nueva:\n" +
                                  string.Join("\n", sinPlaza.Distinct()), Text);
                }

                DialogResult = DialogResult.OK;
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo guardar la configuración:", ex, Text);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }
    }
}
