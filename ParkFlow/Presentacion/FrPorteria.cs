using MySqlConnector;
using ParkFlow.DynamicStructure;
using ParkFlow.Infraestructure;
using ParkFlow.Logica;
using ParkFlow.Persistence;
using ParkFlow.Tools;
using ParkFlow.models;

namespace ParkFlow.Presentacion
{
    internal partial class FrPorteria : Form
    {
        public FrPorteria()
        {
            InitializeComponent();
            Estilo.Aplicar(this);
        }

        private RepositoryVehiculos? _vehiculos;
        private RepositoryPersonas? _personas;
        private RepositoryParqueaderos? _parqueaderos;
        private RepositoryEstancias? _estancias;
        private int? _idEstanciaSeleccionada;
        private AsignadorPlazas? _asignador;
        private ArbolPlacas _arbol = new ArbolPlacas();

        private RepositoryRegistros? _registro;
        private void FrPorteria_Load(object sender, EventArgs e)
        {
            try
            {
                _vehiculos = RepositoryVehiculos.GetInstance(new VehiculosSqlStore());
                _personas = RepositoryPersonas.GetInstance(new PersonaSqlStore());
                _parqueaderos = RepositoryParqueaderos.GetInstance(new ParqueaderoSqlStore());
                _estancias = RepositoryEstancias.GetInstance(new EstanciaSqlStore());
                _registro = RepositoryRegistros.GetInstance(new  RegistroSqlStore());

                cmbOrdenar.SelectedIndex = 0;
                CargarContadores();
                CargarVehiculos();
            }
            catch (MySqlException ex)
            {

                Mensajes.Error("No se pudieron cargar los datos de portería:", ex, "Portería");
            }

            CargarArbol();
            CargarRutas();
        }

        private void CargarRutas()
        {
            try
            {
                RepositoryNodos nodos = RepositoryNodos.GetInstance(new NodoRutaSqlStore());
                RepositoryAristas aristas = RepositoryAristas.GetInstance(new AristaRutaSqlStore());
                _asignador = new AsignadorPlazas(nodos.GetAll(), aristas.GetAll());
            }
            catch (MySqlException ex)
            {
                _asignador = null;
                Mensajes.Error("No se pudo cargar el grafo de rutas; las plazas se asignarán sin ruta:", ex, "Portería");
            }
        }

        private Asignacion? BuscarPlaza(Persona? dueño)
        {
            if (_parqueaderos == null) return null;

            return _asignador?.Asignar(dueño, _parqueaderos.GetAll());

        }

        private string RutaDe(string? codigoPlaza)
        {
            if (_asignador == null || _parqueaderos == null || string.IsNullOrEmpty(codigoPlaza)) return "";

            Parqueadero? plaza = _parqueaderos.GetAll().FirstOrDefault(p => p.Codigo == codigoPlaza);
            return plaza == null ? "" : _asignador.RutaHasta(plaza).RutaTexto;
        }

        private void CargarVehiculos()
        {
            if (_estancias == null || _vehiculos == null || _personas == null || _parqueaderos == null) return;

            string texto = txtBuscar.Text.Trim();

            Lista<Estancia> estancias = new Lista<Estancia>(_estancias.GetAll()
                .Where(e => e.VehiculoPlaca.Contains(texto)));

            if (cmbOrdenar.SelectedItem != null)
            {
                Ordenamiento.OrdenarEstancias(estancias, cmbOrdenar.Text);
            }

            dgvDentro.AutoGenerateColumns = false;
            dgvDentro.DataSource = null;
            dgvDentro.DataSource = estancias
                .Select(e => new
                {
                    e.Id,
                    e.VehiculoPlaca,
                    DocPropietario = _vehiculos.GetById(e.VehiculoPlaca)?.PersonaDocumento,
                    NombrePropietario = _personas.GetById(_vehiculos.GetById(e.VehiculoPlaca)?.PersonaDocumento ?? "")?.Nombre,
                    Plaza = _parqueaderos.GetById(e.IdParqueadero)?.Codigo,
                    e.FechaLlegada,
                    e.TiempoOcupado,
                    e.FechaSalida,
                })
                .ToList();
            dgvDentro.ClearSelection();

        }

        private void CargarContadores()
        {
            if (_parqueaderos == null) return;

            int total = _parqueaderos.GetActivas().Count();
            int libres = _parqueaderos.GetLibres().Count();
            int ocupadas = total - libres;
            double porcentaje = total == 0 ? 0 : ocupadas * 100.0 / total;

            lblLibres.Text = libres.ToString();
            lblOcupadas.Text = ocupadas.ToString();
            lblOcupacion.Text = $"{porcentaje:0} %";

        }

        private void btnRegistrarIngreso_Click(object sender, EventArgs e)
        {
            if (_personas == null || _vehiculos == null || _estancias == null || _parqueaderos == null) return;

            string placa = txtPlaca.Text.Trim();
            if (placa == "")
            {
                Mensajes.Aviso("Escriba la placa del vehículo.", "Portería");
                return;
            }

            Vehiculo? vehiculo = _arbol.Buscar(placa);
            if (vehiculo == null)
            {
                Mensajes.Aviso("Ese vehículo no está registrado.", "Portería");
                return;
            }

            if (_estancias.GetActivas().Any(es => es.VehiculoPlaca == placa))
            {
                Mensajes.Aviso("Este vehículo ya está dentro. Registre primero su salida.", "Portería");
                return;
            }

            Asignacion? asignacion = BuscarPlaza(_personas.GetById(vehiculo.PersonaDocumento));
            if (asignacion == null)
            {
                Mensajes.Aviso("No hay plazas disponibles.", "Portería");
                return;
            }
            Parqueadero plaza = asignacion.Plaza;

            try
            {
                Estancia estancia = Estancia.Create();
                estancia.VehiculoPlaca = placa;
                estancia.IdParqueadero = plaza.Id;
                _estancias.Add(estancia);
                _estancias.Commit();

                plaza.VehiculoPlaca = placa;
                _parqueaderos.Update(plaza);
                _parqueaderos.Commit();

                CargarVehiculos();
                CargarContadores();

                txtPlaza.Text = asignacion.PlazaTexto;
                txtRuta.Text = asignacion.RutaTexto;
                Mensajes.Info($"Ingreso registrado.\nPlaza: {asignacion.PlazaTexto}\nRuta: {asignacion.RutaTexto}", "Portería");
            }
            catch (InvalidOperationException ex)
            {
                Mensajes.Aviso(ex.Message, "Portería");
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo registrar el ingreso:", ex, "Portería");
                CargarVehiculos();
                CargarContadores();
            }

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarVehiculos();
        }

        private void txtPlaca_Leave(object sender, EventArgs e)
        {
            if (_personas == null || _vehiculos == null || _parqueaderos == null) return;

            string placa = txtPlaca.Text.Trim();
            if (placa == "") return;

            Vehiculo? vehiculo = _arbol.Buscar(placa);
            if (vehiculo == null)
            {
                FormHelper.LimpiarCampos(txtPropietario, txtPlaza, txtRuta);
                return;
            }

            txtPropietario.Text = _personas.GetById(vehiculo.PersonaDocumento)?.Nombre;
            Asignacion? asignacion = BuscarPlaza(_personas.GetById(vehiculo.PersonaDocumento));

            txtPlaza.Text = asignacion?.PlazaTexto;
            txtRuta.Text = asignacion?.RutaTexto;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            _idEstanciaSeleccionada = null;
            FormHelper.LimpiarCampos(txtPlaca, txtPropietario, txtPlaza, txtRuta);
            dgvDentro.ClearSelection();
            txtPlaca.Focus();
        }

        private void dgvDentro_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _idEstanciaSeleccionada = (int)dgvDentro.Rows[e.RowIndex].Cells[colId.Index].Value;
            txtPlaca.Text = dgvDentro.Rows[e.RowIndex].Cells[colPlaca.Index].Value?.ToString();
            txtPropietario.Text = dgvDentro.Rows[e.RowIndex].Cells[colNombrePropietario.Index].Value?.ToString();
            txtPlaza.Text = dgvDentro.Rows[e.RowIndex].Cells[colPlaza.Index].Value?.ToString();
            txtRuta.Text = RutaDe(txtPlaza.Text);
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            if (_estancias == null || _parqueaderos == null || _idEstanciaSeleccionada == null)
            {
                Mensajes.Aviso("Seleccione un vehículo en la tabla", "Portería");
                return;
            }

            Estancia? estancia = _estancias.GetById(_idEstanciaSeleccionada.Value);
            if (estancia == null) return;

            if (estancia.FechaSalida != null)
            {
                Mensajes.Aviso("Este vehiculo ya salio", "Portería");
                return;
            }

            string? idDueño = _vehiculos?.GetById(estancia.VehiculoPlaca)?.PersonaDocumento;
            Registro? visitaActiva = _registro?.GetActivas().FirstOrDefault(r => r.PersonaVisitante == idDueño);

            string mensaje = visitaActiva != null
                ? $"El vehículo {estancia.VehiculoPlaca} es de un visitante con visita activa. ¿Registrar la salida del vehículo y de la visita?"
                : $"¿Registrar la salida de {estancia.VehiculoPlaca}?";

            if (!Mensajes.Confirmar(mensaje, "Portería")) return;

            try
            {
                estancia.FechaSalida = DateTime.Now;
                _estancias.Update(estancia);
                _estancias.Commit();

                Parqueadero? plaza = _parqueaderos.GetById(estancia.IdParqueadero);
                if (plaza != null)
                {
                    plaza.VehiculoPlaca = "";
                    _parqueaderos.Update(plaza);
                    _parqueaderos.Commit();
                }

                if (visitaActiva != null && _registro != null)
                {
                    visitaActiva.FechaSalida = DateTime.Now;
                    _registro.Update(visitaActiva);
                    _registro.Commit();
                }

                CargarVehiculos();
                CargarContadores();
                Limpiar();
            }
            catch (MySqlException ex)
            {
                Mensajes.Error("No se pudo registrar la salida:", ex, "Portería");
            }
        }

        private void cmbOrdenar_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarVehiculos();
        }

        private void FrPorteria_Activated(object sender, EventArgs e)
        {
            CargarArbol();
            CargarContadores();
            CargarVehiculos();
        }

        private void CargarArbol()
        {
            if (_vehiculos == null) return;

            _arbol = new ArbolPlacas();
            foreach (Vehiculo v in _vehiculos.GetAll().OrderBy(x => Guid.NewGuid()))
            {
                _arbol.Insertar(v);
            }
        }
    }
}
