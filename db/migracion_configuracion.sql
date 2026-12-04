-- ParkFlow: configuración del parqueadero (solo para bases ya existentes)
-- Agrega la columna activa a las plazas y la tabla de configuraciones. No borra datos.
USE `proyecto_integrador`;

-- 1. Plazas activas / desactivadas
ALTER TABLE parqueo ADD COLUMN `activa` TINYINT(1) NOT NULL DEFAULT 1 AFTER `tipo`;

-- 2. Configuraciones del parqueadero
CREATE TABLE IF NOT EXISTS `configuracion_parqueadero` (
  `id_configuracion` INT NOT NULL AUTO_INCREMENT,
  `ancho_terreno` DOUBLE NOT NULL,
  `largo_terreno` DOUBLE NOT NULL,
  `ancho_plaza` DOUBLE NOT NULL DEFAULT 2.5,
  `largo_plaza` DOUBLE NOT NULL DEFAULT 5,
  `ancho_pasillo` DOUBLE NOT NULL DEFAULT 6,
  `porcentaje_visitantes` DOUBLE NOT NULL DEFAULT 20,
  `plazas_por_movilidad` INT NOT NULL DEFAULT 25,
  `orientacion` ENUM('HORIZONTAL', 'VERTICAL') NOT NULL DEFAULT 'HORIZONTAL',
  `total_plazas` INT NOT NULL DEFAULT 0,
  `fecha` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `vigente` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`id_configuracion`)
) ENGINE = InnoDB;
