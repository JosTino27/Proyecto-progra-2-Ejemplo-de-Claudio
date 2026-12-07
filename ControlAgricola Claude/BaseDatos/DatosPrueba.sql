--Datos de prueba para el sistema Control Agricola
--Ejecutar DESPUES de ControlAgricola.sql (que ya crea roles, tipos, unidades y el usuario admin)
--El Calendario no se inserta: se genera desde la ventana de Calendarizacion

Use AgricolaLos3Patitos
GO

--Usuarios (id, identificacion, nombreCompleto, nomUsuario, clave, idRol, estado)
insert into Usuarios values (2, '222222', 'Maria Rojas', 'mrojas', 'digi123', 2, 1)	--Digitador activo
insert into Usuarios values (3, '333333', 'Carlos Mora', 'cmora', 'digi123', 2, 0)	--Inactivo: no debe poder entrar

--Cultivos (id, nombre, nombreCientifico, estado)
insert into Cultivos values (1, 'Pina', 'Ananas comosus', 1)
insert into Cultivos values (2, 'Banano', 'Musa paradisiaca', 1)
insert into Cultivos values (3, 'Cafe', 'Coffea arabica', 0)	--Inactivo: no debe salir en los combos

--Lotes (id, nombre, idCultivo, hectareaje, fechaSiembra, estado)
insert into Lotes values (1, 'Lote 1', 1, 1.00, '2026-08-20', 1)
insert into Lotes values (2, 'Lote 2', 1, 2.50, '2026-09-15', 1)
insert into Lotes values (3, 'Lote 3', 2, 3.00, '2026-07-01', 1)
insert into Lotes values (4, 'Lote 4', 1, 1.50, '2026-06-10', 0)	--Inactivo: no se calendariza

--Agroquimicos (id, nombreComercial, reactivo, idTipo, dosisHectarea, idUnidad, estado)
--Tipos: 1 Herbicida, 2 Fungicida, 3 Insecticida, 4 Bactericida, 5 Fertilizante Foliar
--Unidades: 1 Litros, 2 Kilogramos
insert into Agroquimicos values (1, 'Ametrina', 'Ametrina', 1, 4.00, 1, 1)
insert into Agroquimicos values (2, 'Diuron', 'Diuron', 1, 2.00, 1, 1)
insert into Agroquimicos values (3, 'Fosetil-Al', 'Fosetil aluminio', 2, 4.00, 2, 1)
insert into Agroquimicos values (4, 'Ridomil', 'Metalaxil', 2, 3.00, 2, 1)
insert into Agroquimicos values (5, 'Diazinon', 'Diazinon', 3, 3.00, 1, 1)
insert into Agroquimicos values (6, 'Kilol', 'Extracto de semilla de toronja', 4, 4.00, 1, 1)
insert into Agroquimicos values (7, 'Zinc', 'Sulfato de zinc', 5, 2.00, 1, 1)
insert into Agroquimicos values (8, 'Boro', 'Acido borico', 5, 2.00, 1, 1)
insert into Agroquimicos values (9, 'Benomil', 'Benomil', 2, 3.00, 2, 0)	--Inactivo

--Aplicaciones (id, nombre, motivo, estado)
insert into Aplicaciones values (1, 'Herbicida inicial', 'Control de malezas despues de la siembra', 1)
insert into Aplicaciones values (2, 'Fungicida preventivo', 'Prevencion de hongos en raiz y hoja', 1)
insert into Aplicaciones values (3, 'Insecticida', 'Control de plagas del suelo', 1)
insert into Aplicaciones values (4, 'Bactericida', 'Control de bacterias', 1)
insert into Aplicaciones values (5, 'Foliar Zinc-Boro', 'Nutricion foliar', 1)

--AplicacionDetalle (idAplicacion, idAgroquimico, dosisHectarea)
insert into AplicacionDetalle values (1, 1, 4.00)
insert into AplicacionDetalle values (1, 2, 2.00)
insert into AplicacionDetalle values (2, 3, 4.00)
insert into AplicacionDetalle values (2, 4, 3.00)
insert into AplicacionDetalle values (3, 5, 3.00)
insert into AplicacionDetalle values (4, 6, 4.00)
insert into AplicacionDetalle values (5, 7, 2.00)
insert into AplicacionDetalle values (5, 8, 2.00)

--Paquetes (id, nombre, idCultivo, estado)
insert into Paquetes values (1, 'Fitosanitario Pina', 1, 1)
insert into Paquetes values (2, 'Foliar Pina', 1, 1)
insert into Paquetes values (3, 'Fitosanitario Banano', 2, 1)
insert into Paquetes values (4, 'Paquete viejo Pina', 1, 0)	--Inactivo: no se calendariza

--PaqueteDetalle (idPaquete, idAplicacion, diasDespuesSiembra)
insert into PaqueteDetalle values (1, 1, 5)
insert into PaqueteDetalle values (1, 2, 10)
insert into PaqueteDetalle values (1, 3, 15)
insert into PaqueteDetalle values (1, 4, 40)
insert into PaqueteDetalle values (1, 1, 65)
insert into PaqueteDetalle values (1, 2, 70)

insert into PaqueteDetalle values (2, 5, 15)
insert into PaqueteDetalle values (2, 5, 30)
insert into PaqueteDetalle values (2, 5, 45)
insert into PaqueteDetalle values (2, 5, 60)

insert into PaqueteDetalle values (3, 2, 10)
insert into PaqueteDetalle values (3, 4, 30)

insert into PaqueteDetalle values (4, 3, 100)
GO
