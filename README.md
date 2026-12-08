# ParkFlow

**Sistema de gestión de parqueaderos para conjuntos residenciales**

Aplicación de escritorio desarrollada en C# con Windows Forms y MySQL como proyecto integrador de la asignatura Programación de Computadores III, Ingeniería de Sistemas, Universidad Popular del Cesar, seccional Aguachica.

📄 **Documentación técnica completa (PDF):** [ParkFlow - Documentación Técnica de Programación](https://github.com/Navi-27/ProyectoParkFlow/blob/main/docs/ParkFlow%20-%20Documentaci%C3%B3n%20T%C3%A9cnica%20de%20Programaci%C3%B3n.pdf)

---

## Contenido

1. [Descripción](#descripción)
2. [Tecnologías](#tecnologías)
3. [Arquitectura](#arquitectura)
4. [Estructura del proyecto](#estructura-del-proyecto)
5. [Base de datos](#base-de-datos)
6. [Instalación y ejecución](#instalación-y-ejecución)
7. [Usuarios de prueba](#usuarios-de-prueba)
8. [Pruebas](#pruebas)
9. [Autores](#autores)

---

## Descripción

ParkFlow administra el parqueadero de un conjunto residencial. Permite:

- Registrar residentes y sus vehículos (carros y motos).
- Controlar en portería la entrada y salida de vehículos.
- Registrar las visitas, a pie o en vehículo.
- Consultar un mapa de las plazas libres y ocupadas.
- Configurar la distribución del parqueadero a partir de las medidas del terreno.
- Generar reportes de ocupación, vehículos, movimientos de portería, visitas y residentes.

Cuando un vehículo ingresa, el sistema le asigna una plaza en este orden de prioridad: la plaza fija del dueño, una plaza de movilidad reducida si la persona la necesita y, por último, la plaza libre más cercana a la entrada según su tipo (residente o visitante). La cercanía se calcula sobre un grafo de rutas con el **algoritmo de Dijkstra**, y la aplicación le muestra al portero la ruta desde la entrada hasta la plaza.

La aplicación maneja dos roles:

| Rol | Acceso |
|---|---|
| **Administrador** | Todos los módulos: residentes, portería, visitas, mapa, configuración del parqueadero y reportes |
| **Portero** | Portería, visitas y mapa de plazas |

![Portería después de registrar un ingreso](docs/img/porteria.png)

## Tecnologías

| Tecnología | Versión | Uso |
|---|---|---|
| C# | .NET 10 (`net10.0-windows`) | Lenguaje y plataforma |
| Windows Forms | Incluido en .NET | Interfaz gráfica (MDI) |
| Visual Studio | Community, versión 18 | Entorno de desarrollo |
| MySQL Server | 8.0 | Base de datos |
| MySqlConnector | 2.6.2 (NuGet) | Acceso a datos con ADO.NET |
| Git y GitHub | — | Control de versiones |

No se usan bibliotecas de terceros para la interfaz ni para los algoritmos: la lista enlazada, el árbol binario de búsqueda, el montículo mínimo, el grafo y el dibujo del mapa se programaron dentro del proyecto.

## Arquitectura

El proyecto sigue una arquitectura por capas. Cada capa solo se comunica con la que está debajo.

![Arquitectura por capas](docs/img/arquitectura.png)

- **Presentación** (`Presentacion/`): formularios que reciben las acciones del usuario y validan los datos.
- **Lógica de negocio** (`Logica/`): asignación de plazas, Dijkstra, generación de la distribución, geometría y ordenamiento.
- **Infraestructura** (`Infraestructure/`): repositorios con una caché en memoria de cada tabla.
- **Persistencia** (`Persistence/`): sentencias SQL parametrizadas y transacciones contra MySQL.

Patrones implementados:

- **Repositorio y Unidad de trabajo**: `Repository<T, E>` guarda los cambios en memoria y los escribe en la base con `Commit()`. Si falla, recarga la caché.
- **Singleton**: cada repositorio se obtiene con `GetInstance()`, así todos los formularios comparten la misma caché.
- **Método plantilla**: `SqlDataStore<T, E>` define la carga y el guardado; cada tabla solo aporta su SQL y su mapeo.
- **Método de fábrica**: las entidades se crean con `Create()`.
- **Herencia y polimorfismo**: `Persona` → `Residente`, `Visitante`, `Empleado`; `Vehiculo` → `Carro`, `Moto`.

Estructuras de datos y algoritmos propios:

| Clase | Descripción |
|---|---|
| `Lista<T>` | Lista doblemente enlazada; es la caché de los repositorios. Incluye ordenamiento por burbuja, O(n²) |
| `ArbolPlacas` | Árbol binario de búsqueda para encontrar un vehículo por su placa en portería |
| `MinHeap<T>` | Montículo binario mínimo usado como cola de prioridad |
| `Grafo` y `Dijkstra` | Rutas desde la entrada a cada plaza, O((V + E) log V) |
| `GeneradorDistribucion` | Acomoda las plazas en filas A (residentes) y B (visitantes) y reserva las más cercanas a la entrada para movilidad reducida |

## Estructura del proyecto

```
ProyectoParkFlow/
├── ParkFlow.slnx                 Solución de Visual Studio
├── ParkFlow/
│   ├── Contracts/                Interfaces (IEntity, IRepository, IUnitOfWork, IDataStore)
│   ├── models/                   Entidades del dominio
│   ├── DynamicStructure/         Lista<T>, ArbolPlacas
│   ├── Infraestructure/          Repository<T,E> y 11 repositorios
│   ├── Persistence/              Conexión y acceso a MySQL
│   ├── Logica/                   Grafo, MinHeap, Dijkstra, asignación y distribución
│   ├── Tools/                    Configuración, sesión, validación, mensajes, seguridad y estilos
│   ├── Presentacion/             Formularios
│   └── Program.cs                Punto de entrada
├── db/                           Scripts de la base de datos
└── docs/                         Documentación técnica e imágenes
```

## Base de datos

La base `proyecto_integrador` tiene 11 tablas con motor InnoDB.

![Modelo entidad-relación](docs/img/modelo_er.png)

| Script | Uso |
|---|---|
| `db/parkflow_schema.sql` | Crea la base y las 11 tablas (borra la base si ya existe) |
| `db/parkflow_datos_prueba.sql` | Datos de prueba con zonas, plazas y rutas |
| `db/parkflow_datos_iniciales.sql` | Datos sin plazas, para configurar el parqueadero desde la aplicación |
| `db/migracion_*.sql` | Actualizan una base existente sin borrar sus datos |

## Instalación y ejecución

### Requisitos

- Windows 10 u 11.
- Visual Studio con la carga de trabajo **Desarrollo de escritorio de .NET** y el SDK de .NET 10.
- MySQL Server 8.0 (opcionalmente MySQL Workbench).

### 1. Clonar el repositorio

```bash
git clone https://github.com/Navi-27/ProyectoParkFlow.git
```

### 2. Crear la base de datos

Ejecute en MySQL, en este orden:

1. `db/parkflow_schema.sql`
2. `db/parkflow_datos_prueba.sql` (con plazas) **o** `db/parkflow_datos_iniciales.sql` (sin plazas)

Desde la línea de comandos:

```bash
mysql -u root -p < db/parkflow_schema.sql
mysql -u root -p < db/parkflow_datos_prueba.sql
```

### 3. Configurar la contraseña de MySQL

La aplicación se conecta a `localhost:3306` con el usuario `root` y lee la contraseña de la variable de entorno `PARKFLOW_DB_PWD`. En PowerShell:

```powershell
[Environment]::SetEnvironmentVariable("PARKFLOW_DB_PWD", "<contraseña de MySQL>", "User")
```

Después cierre y vuelva a abrir Visual Studio para que tome la variable.

### 4. Ejecutar

Abra `ParkFlow.slnx` en Visual Studio y presione **F5**. También se puede ejecutar desde la línea de comandos:

```bash
dotnet run --project ParkFlow/ParkFlow.csproj
```

### 5. Generar el ejecutable

```bash
dotnet publish ParkFlow/ParkFlow.csproj -c Release -r win-x64 --self-contained false -o publicacion
```

El ejecutable queda en `publicacion/ParkFlow.exe`. El equipo donde se ejecute necesita el runtime de escritorio de .NET 10, MySQL con la base creada y la variable `PARKFLOW_DB_PWD`.

## Usuarios de prueba

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `admin123` | Administrador |
| `portero` | `portero123` | Portero |

Si se usan los datos iniciales (sin plazas), al entrar como administrador la aplicación abre el asistente para configurar el parqueadero.

![Mapa de plazas](docs/img/mapa.png)

## Pruebas

Se ejecutaron 48 casos sobre la aplicación y todos tuvieron el resultado esperado:

- **16 de componentes**: lista enlazada, montículo, Dijkstra, árbol de placas, validaciones, SHA-256, generador de la distribución, repositorio y ordenamiento.
- **32 funcionales**: inicio de sesión y roles, residentes, vehículos, portería, reconfiguración del parqueadero, visitas y los cinco reportes.

El detalle de cada caso está en el capítulo 10 de la [documentación técnica](https://github.com/Navi-27/ProyectoParkFlow/blob/main/docs/ParkFlow%20-%20Documentaci%C3%B3n%20T%C3%A9cnica%20de%20Programaci%C3%B3n.pdf).

## Autores

- Fabian Navarro Sánchez
- Edwin Andrés López Manotas
- Jhan Lucas Lozano Córdoba

Docente: Yohn Timy López Gómez

Universidad Popular del Cesar, seccional Aguachica · Ingeniería de Sistemas · 2026
