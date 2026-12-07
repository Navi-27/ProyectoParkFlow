using ParkFlow.Contracts;
using ParkFlow.DynamicStructure;
using ParkFlow.Logica;
using ParkFlow.models;
using ParkFlow.Persistence;

namespace ParkFlow.Infraestructure
{
    internal class RepositoryConfiguracion : IRepository<ConfiguracionParqueadero, int>, IUnitOfWork
    {
        #region Singleton
        private static RepositoryConfiguracion? _instance;
        public static RepositoryConfiguracion GetInstance(ConfiguracionSqlStore store)
        {
            if (_instance == null)
            {
                _instance = new RepositoryConfiguracion(store);
            }
            return _instance;
        }
        #endregion

        private readonly ConfiguracionSqlStore _store;
        private Repository<ConfiguracionParqueadero, int> _repository;

        private RepositoryConfiguracion(ConfiguracionSqlStore store)
        {
            _store = store;
            _repository = new Repository<ConfiguracionParqueadero, int>(store);
        }

        public void Add(ConfiguracionParqueadero c)
        {
            _repository.Add(c);
        }

        public void Update(ConfiguracionParqueadero c)
        {
            _repository.Update(c);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        public bool Exist(int id)
        {
            return _repository.Exist(id);
        }

        public IEnumerable<ConfiguracionParqueadero> GetAll()
        {
            return _repository.GetAll();
        }

        public ConfiguracionParqueadero? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public ConfiguracionParqueadero? GetVigente()
        {
            return _repository.GetAll().LastOrDefault(c => c.Vigente);
        }

        public Lista<string> Aplicar(ConfiguracionParqueadero config, Distribucion distribucion)
        {
            Lista<string> sinPlaza = new Lista<string>( _store.Aplicar(config, distribucion));
            _repository.Recargar();
            return sinPlaza;
        }

        public void Commit()
        {
            _repository.Commit();
        }
    }
}
