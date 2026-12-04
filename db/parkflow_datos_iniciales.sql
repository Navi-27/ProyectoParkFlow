-- ParkFlow: datos iniciales SIN plazas (correr después del esquema)
-- Sirve para mostrar la configuración inicial: al entrar como admin, ParkFlow abre el asistente
-- y genera las plazas y el grafo de rutas a partir de las medidas del terreno.
USE `proyecto_integrador`;

-- 1. Personas
INSERT INTO persona (documento, tipo_documento, nombre, apellido, telefono, correo, tipo_persona, movilidad_reducida) VALUES
('1001','CC','ANA','PÉREZ','3001112222','ana@mail.com','RESIDENTE',0),
('1002','CC','LUIS','GÓMEZ','3003334444','luis@mail.com','RESIDENTE',1),
('1003','CC','CARLA','MENDOZA','3015556666','carla@mail.com','RESIDENTE',0),
('1004','CE','PEDRO','RAMÍREZ','3027778888',NULL,'RESIDENTE',0),
('1005','CC','SOFÍA','TORRES','3039990000','sofia@mail.com','RESIDENTE',0),
('2001','CC','MARTA','RUIZ','3041112222','marta@mail.com','VISITANTE',0),
('2002','TI','JORGE','CASTRO','3053334444',NULL,'VISITANTE',0),
('2003','CC','ELENA','DÍAZ','3065556666','elena@mail.com','VISITANTE',0),
('3001','CC','ANDRÉS','MORALES','3071112222','admin@parkflow.com','EMPLEADO',0),
('3002','CC','DIANA','ROJAS','3073334444',NULL,'EMPLEADO',0);

-- 2. Usuarios
INSERT INTO usuario (persona_documento, usuario, password, rol) VALUES
('3001', 'admin',   UPPER(SHA2('admin123', 256)),   'ADMIN'),
('3002', 'portero', UPPER(SHA2('portero123', 256)), 'PORTERO');

-- 3. Viviendas
INSERT INTO vivienda (persona_documento, torre, piso, apartamento) VALUES
('1001','A1',3,301),
('1001','A1',5,502),
('1002','A2',1,102),
('1003','A2',4,403),
('1004','B1',2,201),
('1005','B1',6,601);

-- 4. Vehículos
INSERT INTO vehiculo (placa, tipo_vehiculo, persona_documento, modelo, marca) VALUES
('ABC123','CARRO','1001','2020','Mazda'),
('DEF456','MOTO', '1001','2019','Yamaha'),
('XYZ987','CARRO','1002','2018','Renault'),
('GHI789','CARRO','1003','2022','Chevrolet'),
('JKL321','CARRO','1004','2017','Kia'),
('MNO654','CARRO','1005','2021','Toyota'),
('VIS001','CARRO','2001','2016','Nissan'),
('VIS002','MOTO', '2002','2015','Honda');

-- 5. Visitas entre personas
INSERT INTO registro (persona_visitante, persona_visitada, vivienda_id_vivienda, fecha_ingreso, fecha_salida) VALUES
('2001','1001', 1, '2026-10-11 14:00:00', NULL),
('2002','1003', 4, '2026-10-10 09:30:00', '2026-10-10 11:45:00'),
('2003','1002', 3, '2026-10-09 16:00:00', '2026-10-09 18:20:00');
