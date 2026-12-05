USE `proyecto_integrador`;

ALTER TABLE parqueo DROP COLUMN coord_z;

ALTER TABLE nodo_ruta DROP COLUMN coord_z;

UPDATE arista_ruta r
JOIN nodo_ruta a ON a.id_nodo = r.nodo_origen
JOIN nodo_ruta b ON b.id_nodo = r.nodo_destino
SET r.distancia = ROUND(SQRT(POW(a.coord_x - b.coord_x, 2)
                           + POW(a.coord_y - b.coord_y, 2)), 2)
WHERE r.id_arista > 0;
