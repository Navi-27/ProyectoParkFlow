using MySqlConnector;
using ParkFlow.Logica;
using ParkFlow.models;

namespace ParkFlow.Persistence
{
    internal class ConfiguracionSqlStore : SqlDataStore<ConfiguracionParqueadero, int>
    {
        public const string NombreZona = "Parqueadero";

        protected override string SelectSql
        {
            get
            {
                return @"SELECT id_configuracion, ancho_terreno, largo_terreno, ancho_plaza, largo_plaza, ancho_pasillo,
                    porcentaje_visitantes, plazas_por_movilidad, orientacion, total_plazas, fecha, vigente
                    FROM configuracion_parqueadero";
            }
        }

        protected override string UpsertSql
        {
            get
            {
                return @"INSERT INTO configuracion_parqueadero
                    (id_configuracion, ancho_terreno, largo_terreno, ancho_plaza, largo_plaza, ancho_pasillo,
                     porcentaje_visitantes, plazas_por_movilidad, orientacion, total_plazas, fecha, vigente)
                    VALUES
                    (@id, @ancho, @largo, @anchoPlaza, @largoPlaza, @pasillo,
                     @visitantes, @movilidad, @orientacion, @total, @fecha, @vigente)
                    ON DUPLICATE KEY UPDATE
                    ancho_terreno = @ancho, largo_terreno = @largo, ancho_plaza = @anchoPlaza,
                    largo_plaza = @largoPlaza, ancho_pasillo = @pasillo, porcentaje_visitantes = @visitantes,
                    plazas_por_movilidad = @movilidad, orientacion = @orientacion, total_plazas = @total,
                    fecha = @fecha, vigente = @vigente;";
            }
        }

        protected override string DeleteSql
        {
            get
            {
                return "DELETE FROM configuracion_parqueadero WHERE id_configuracion = @id;";
            }
        }

        public override IEnumerable<ConfiguracionParqueadero> LoadAll()
        {
            try
            {
                return base.LoadAll();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.NoSuchTable)
            {
                return new List<ConfiguracionParqueadero>();
            }
        }

        protected override ConfiguracionParqueadero Map(MySqlDataReader reader)
        {
            ConfiguracionParqueadero c = ConfiguracionParqueadero.Create();

            c.Id = reader.GetInt32(reader.GetOrdinal("id_configuracion"));
            c.AnchoTerreno = reader.GetDouble(reader.GetOrdinal("ancho_terreno"));
            c.LargoTerreno = reader.GetDouble(reader.GetOrdinal("largo_terreno"));
            c.AnchoPlaza = reader.GetDouble(reader.GetOrdinal("ancho_plaza"));
            c.LargoPlaza = reader.GetDouble(reader.GetOrdinal("largo_plaza"));
            c.AnchoPasillo = reader.GetDouble(reader.GetOrdinal("ancho_pasillo"));
            c.PorcentajeVisitantes = reader.GetDouble(reader.GetOrdinal("porcentaje_visitantes"));
            c.PlazasPorMovilidad = reader.GetInt32(reader.GetOrdinal("plazas_por_movilidad"));
            c.Orientacion = reader.GetString(reader.GetOrdinal("orientacion"));
            c.TotalPlazas = reader.GetInt32(reader.GetOrdinal("total_plazas"));
            c.Fecha = reader.GetDateTime(reader.GetOrdinal("fecha"));
            c.Vigente = reader.GetBoolean(reader.GetOrdinal("vigente"));

            return c;
        }

        protected override void SetParameters(MySqlCommand cmd, ConfiguracionParqueadero c)
        {
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.Parameters.AddWithValue("@ancho", c.AnchoTerreno);
            cmd.Parameters.AddWithValue("@largo", c.LargoTerreno);
            cmd.Parameters.AddWithValue("@anchoPlaza", c.AnchoPlaza);
            cmd.Parameters.AddWithValue("@largoPlaza", c.LargoPlaza);
            cmd.Parameters.AddWithValue("@pasillo", c.AnchoPasillo);
            cmd.Parameters.AddWithValue("@visitantes", c.PorcentajeVisitantes);
            cmd.Parameters.AddWithValue("@movilidad", c.PlazasPorMovilidad);
            cmd.Parameters.AddWithValue("@orientacion", c.Orientacion);
            cmd.Parameters.AddWithValue("@total", c.TotalPlazas);
            cmd.Parameters.AddWithValue("@fecha", c.Fecha);
            cmd.Parameters.AddWithValue("@vigente", c.Vigente);
        }

        public List<string> Aplicar(ConfiguracionParqueadero config, Distribucion distribucion)
        {
            List<string> sinPlaza = new List<string>();

            using MySqlConnection con = Database.CreateConnection();
            con.Open();
            using MySqlTransaction tran = con.BeginTransaction();

            MySqlCommand Comando(string sql)
            {
                return new MySqlCommand(sql, con, tran);
            }

            try
            {
                using (MySqlCommand cmd = Comando("UPDATE configuracion_parqueadero SET vigente = 0 WHERE vigente = 1;"))
                {
                    cmd.ExecuteNonQuery();
                }

                config.Id = 0;
                config.Vigente = true;
                config.Fecha = DateTime.Now;
                using (MySqlCommand cmd = Comando(UpsertSql))
                {
                    SetParameters(cmd, config);
                    cmd.ExecuteNonQuery();
                    config.Id = Convert.ToInt32(cmd.LastInsertedId);
                }

                int idZona = GuardarZona(Comando, config);
                BorrarGrafo(Comando);
                Dictionary<int, int> idsPlazas = GuardarPlazas(Comando, distribucion, idZona, sinPlaza);
                GuardarGrafo(Comando, distribucion, idsPlazas);

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                config.Id = 0;
                throw;
            }

            return sinPlaza;
        }

        private static int GuardarZona(Func<string, MySqlCommand> comando, ConfiguracionParqueadero config)
        {
            object? id;
            using (MySqlCommand cmd = comando("SELECT id_zona FROM zona WHERE nombre = @nombre;"))
            {
                cmd.Parameters.AddWithValue("@nombre", NombreZona);
                id = cmd.ExecuteScalar();
            }

            int idZona;
            if (id == null || id == DBNull.Value)
            {
                using MySqlCommand cmd = comando("INSERT INTO zona (nombre, ancho, largo) VALUES (@nombre, @ancho, @largo);");
                cmd.Parameters.AddWithValue("@nombre", NombreZona);
                cmd.Parameters.AddWithValue("@ancho", config.AnchoTerreno);
                cmd.Parameters.AddWithValue("@largo", config.LargoTerreno);
                cmd.ExecuteNonQuery();
                idZona = Convert.ToInt32(cmd.LastInsertedId);
            }
            else
            {
                idZona = Convert.ToInt32(id);
                using MySqlCommand cmd = comando("UPDATE zona SET ancho = @ancho, largo = @largo WHERE id_zona = @id;");
                cmd.Parameters.AddWithValue("@ancho", config.AnchoTerreno);
                cmd.Parameters.AddWithValue("@largo", config.LargoTerreno);
                cmd.Parameters.AddWithValue("@id", idZona);
                cmd.ExecuteNonQuery();
            }

            try
            {
                using MySqlCommand cmd = comando("DELETE FROM zona_vertice WHERE id_zona = @id;");
                cmd.Parameters.AddWithValue("@id", idZona);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.NoSuchTable)
            {
            }

            return idZona;
        }

        private static void BorrarGrafo(Func<string, MySqlCommand> comando)
        {
            using (MySqlCommand cmd = comando("DELETE FROM arista_ruta WHERE id_arista > 0;"))
            {
                cmd.ExecuteNonQuery();
            }
            using (MySqlCommand cmd = comando("DELETE FROM nodo_ruta WHERE id_nodo > 0;"))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static Dictionary<int, int> GuardarPlazas(Func<string, MySqlCommand> comando, Distribucion distribucion,
            int idZona, List<string> sinPlaza)
        {
            Dictionary<string, (int Id, string? Dueno)> existentes = new Dictionary<string, (int, string?)>();
            using (MySqlCommand cmd = comando("SELECT id_parqueo, codigo, persona_documento FROM parqueo;"))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    int posDueno = reader.GetOrdinal("persona_documento");
                    existentes[reader.GetString(reader.GetOrdinal("codigo"))] = (
                        reader.GetInt32(reader.GetOrdinal("id_parqueo")),
                        reader.IsDBNull(posDueno) ? null : reader.GetString(posDueno));
                }
            }

            Dictionary<int, int> ids = new Dictionary<int, int>();
            HashSet<string> codigosNuevos = new HashSet<string>();

            foreach (PlazaGenerada plaza in distribucion.Plazas)
            {
                codigosNuevos.Add(plaza.Codigo);
                Punto centro = plaza.Centro;

                if (existentes.TryGetValue(plaza.Codigo, out (int Id, string? Dueno) actual))
                {
                    bool conservaDueno = actual.Dueno != null && plaza.Tipo == "RESIDENTE";
                    if (actual.Dueno != null && !conservaDueno) sinPlaza.Add(actual.Dueno);

                    using MySqlCommand cmd = comando(@"UPDATE parqueo SET id_zona = @zona, nivel = 1, coord_x = @x,
                        coord_y = @y, tipo = @tipo, activa = 1, persona_documento = @dueno WHERE id_parqueo = @id;");
                    cmd.Parameters.AddWithValue("@zona", idZona);
                    cmd.Parameters.AddWithValue("@x", centro.X);
                    cmd.Parameters.AddWithValue("@y", centro.Y);
                    cmd.Parameters.AddWithValue("@tipo", plaza.Tipo);
                    cmd.Parameters.AddWithValue("@dueno", conservaDueno ? actual.Dueno : DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", actual.Id);
                    cmd.ExecuteNonQuery();
                    ids[plaza.IdTemporal] = actual.Id;
                }
                else
                {
                    using MySqlCommand cmd = comando(@"INSERT INTO parqueo (id_zona, codigo, nivel, coord_x, coord_y, tipo, activa)
                        VALUES (@zona, @codigo, 1, @x, @y, @tipo, 1);");
                    cmd.Parameters.AddWithValue("@zona", idZona);
                    cmd.Parameters.AddWithValue("@codigo", plaza.Codigo);
                    cmd.Parameters.AddWithValue("@x", centro.X);
                    cmd.Parameters.AddWithValue("@y", centro.Y);
                    cmd.Parameters.AddWithValue("@tipo", plaza.Tipo);
                    cmd.ExecuteNonQuery();
                    ids[plaza.IdTemporal] = Convert.ToInt32(cmd.LastInsertedId);
                }
            }

            foreach (KeyValuePair<string, (int Id, string? Dueno)> vieja in existentes.Where(e => !codigosNuevos.Contains(e.Key)))
            {
                if (vieja.Value.Dueno != null) sinPlaza.Add(vieja.Value.Dueno);

                using MySqlCommand cmd = comando("UPDATE parqueo SET activa = 0, persona_documento = NULL WHERE id_parqueo = @id;");
                cmd.Parameters.AddWithValue("@id", vieja.Value.Id);
                cmd.ExecuteNonQuery();
            }

            return ids;
        }

        private static void GuardarGrafo(Func<string, MySqlCommand> comando, Distribucion distribucion, Dictionary<int, int> idsPlazas)
        {
            Dictionary<int, int> idsNodos = new Dictionary<int, int>();

            foreach (NodoRuta nodo in distribucion.Nodos)
            {
                using MySqlCommand cmd = comando(@"INSERT INTO nodo_ruta (nombre, tipo, nivel, coord_x, coord_y, id_parqueo)
                    VALUES (@nombre, @tipo, 1, @x, @y, @parqueo);");
                cmd.Parameters.AddWithValue("@nombre", nodo.Nombre);
                cmd.Parameters.AddWithValue("@tipo", nodo.Tipo);
                cmd.Parameters.AddWithValue("@x", nodo.CoordX);
                cmd.Parameters.AddWithValue("@y", nodo.CoordY);
                cmd.Parameters.AddWithValue("@parqueo",
                    nodo.IdParqueo.HasValue ? idsPlazas[nodo.IdParqueo.Value] : DBNull.Value);
                cmd.ExecuteNonQuery();
                idsNodos[nodo.Id] = Convert.ToInt32(cmd.LastInsertedId);
            }

            foreach (AristaRuta arista in distribucion.Aristas)
            {
                using MySqlCommand cmd = comando(@"INSERT INTO arista_ruta (nodo_origen, nodo_destino, distancia, bidireccional)
                    VALUES (@origen, @destino, @distancia, @bidireccional);");
                cmd.Parameters.AddWithValue("@origen", idsNodos[arista.NodoOrigen]);
                cmd.Parameters.AddWithValue("@destino", idsNodos[arista.NodoDestino]);
                cmd.Parameters.AddWithValue("@distancia", arista.Distancia);
                cmd.Parameters.AddWithValue("@bidireccional", arista.Bidireccional);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
