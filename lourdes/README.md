notas:
-se agrego la opcion de eliminar productos de una venta y recalcular deuda.
-si la deuda esta cancelada, no dar la opcion de eliminar producto (puede quedar saldo negativo, no se ve el boton)
-si devolvemos un proucto y el monto de abono es mayor al total de la deuda, se cancela la deuda automaticamente. 

ALTER PROCEDURE [dbo].[sp_obtener_detalle_deuda]
@id_deuda INT
AS
BEGIN

SELECT 
    deu.id_deuda_producto,
    deu.cantidad,
    deu.kilos,    
    deu.monto_producto, 
    pd.nombre_producto,
    deu.fecha_compra,
    NULL AS fecha_pago,
    NULL AS monto_pagado,
    NULL AS id_parciales,
    NULL AS observaciones
FROM detalle_deuda_productos deu
INNER JOIN productos pd 
    ON deu.id_producto = pd.id_producto 
WHERE deu.id_deuda = @id_deuda

UNION ALL

SELECT 
    NULL AS id_deuda_producto,
    NULL AS cantidad,
    NULL AS kilos,
    NULL AS monto_producto,
    NULL AS nombre_producto,
    NULL AS fecha_compra,
    pg.fecha_pago,
    pg.monto_pagado,
    pg.id_parciales,
    pg.observaciones
FROM pagos pg
WHERE pg.id_deuda = @id_deuda

END

USE [Carniceria]
GO

/****** Object:  StoredProcedure [dbo].[sp_devolver_item_deuda]    Script Date: 14/3/2026 21:48:57 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_devolver_item_deuda]
(
    @id_deuda_producto INT
)
AS
BEGIN

DECLARE 
@id_deuda INT,
@id_producto INT,
@cantidad INT,
@kilos DECIMAL(10,2),
@monto_producto DECIMAL(10,2),
@tipo VARCHAR(1),
@precio_unitario DECIMAL(10,2),
@pagado DECIMAL(10,2),
@nuevo_total DECIMAL(10,2)

SELECT 
@id_deuda = d.id_deuda,
@id_producto = d.id_producto,
@cantidad = d.cantidad,
@kilos = d.kilos,
@monto_producto = d.monto_producto,
@tipo = p.tipo
FROM detalle_deuda_productos d
JOIN productos p ON p.id_producto = d.id_producto
WHERE id_deuda_producto = @id_deuda_producto


-- SI ES CARNE
IF @tipo = 'C'
BEGIN

    DELETE FROM detalle_deuda_productos
    WHERE id_deuda_producto = @id_deuda_producto

END


-- SI ES PRODUCTO
IF @tipo = 'P'
BEGIN

    SET @precio_unitario = @monto_producto / @cantidad

    IF @cantidad > 1
    BEGIN
        UPDATE detalle_deuda_productos
        SET 
        cantidad = cantidad - 1,
        monto_producto = monto_producto - @precio_unitario
        WHERE id_deuda_producto = @id_deuda_producto
    END
    ELSE
    BEGIN
        DELETE FROM detalle_deuda_productos
        WHERE id_deuda_producto = @id_deuda_producto
    END

    -- devolver stock
    UPDATE stock_productos
    SET cantidad = cantidad + 1,
        fecha_actualizacion = GETDATE()
    WHERE id_producto = @id_producto

END


-- recalcular deuda
SELECT 
@nuevo_total = ISNULL(SUM(monto_producto),0)
FROM detalle_deuda_productos
WHERE id_deuda = @id_deuda


UPDATE deudas_registradas
SET total = @nuevo_total
WHERE id_deuda = @id_deuda


-- calcular pagos
SELECT 
@pagado = ISNULL(SUM(monto_pagado),0)
FROM pagos
WHERE id_deuda = @id_deuda


-- actualizar estado deuda
IF @pagado >= @nuevo_total
BEGIN
    UPDATE deudas_registradas
    SET saldada = 1
    WHERE id_deuda = @id_deuda
END
ELSE
BEGIN
    UPDATE deudas_registradas
    SET saldada = 0
    WHERE id_deuda = @id_deuda
END

END
GO

--------------------------------
fix no actualiza precio si es menor al precio actual mod producto sp 
 
 
notas:
-si la deuda esta cancelada, no dar la opcion de eliminar producto (puede quedar saldo negativo)
-si devolvemos un proucto y el monto de abono es mayor al total de la deuda, se cancela la deuda automaticamente. 
-si la deuda esta activa vas a ver el boton 

ALTER PROCEDURE [dbo].[sp_obtener_detalle_deuda]
@id_deuda INT
AS
BEGIN

SELECT 
    deu.id_deuda_producto,
    deu.cantidad,
    deu.kilos,    
    deu.monto_producto, 
    pd.nombre_producto,
    deu.fecha_compra,
    NULL AS fecha_pago,
    NULL AS monto_pagado,
    NULL AS id_parciales,
    NULL AS observaciones
FROM detalle_deuda_productos deu
INNER JOIN productos pd 
    ON deu.id_producto = pd.id_producto 
WHERE deu.id_deuda = @id_deuda

UNION ALL

SELECT 
    NULL AS id_deuda_producto,
    NULL AS cantidad,
    NULL AS kilos,
    NULL AS monto_producto,
    NULL AS nombre_producto,
    NULL AS fecha_compra,
    pg.fecha_pago,
    pg.monto_pagado,
    pg.id_parciales,
    pg.observaciones
FROM pagos pg
WHERE pg.id_deuda = @id_deuda

END

USE [Carniceria]
GO

/****** Object:  StoredProcedure [dbo].[sp_devolver_item_deuda]    Script Date: 14/3/2026 21:48:57 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_devolver_item_deuda]
(
    @id_deuda_producto INT
)
AS
BEGIN

DECLARE 
@id_deuda INT,
@id_producto INT,
@cantidad INT,
@kilos DECIMAL(10,2),
@monto_producto DECIMAL(10,2),
@tipo VARCHAR(1),
@precio_unitario DECIMAL(10,2),
@pagado DECIMAL(10,2),
@nuevo_total DECIMAL(10,2)

SELECT 
@id_deuda = d.id_deuda,
@id_producto = d.id_producto,
@cantidad = d.cantidad,
@kilos = d.kilos,
@monto_producto = d.monto_producto,
@tipo = p.tipo
FROM detalle_deuda_productos d
JOIN productos p ON p.id_producto = d.id_producto
WHERE id_deuda_producto = @id_deuda_producto


-- SI ES CARNE
IF @tipo = 'C'
BEGIN

    DELETE FROM detalle_deuda_productos
    WHERE id_deuda_producto = @id_deuda_producto

END


-- SI ES PRODUCTO
IF @tipo = 'P'
BEGIN

    SET @precio_unitario = @monto_producto / @cantidad

    IF @cantidad > 1
    BEGIN
        UPDATE detalle_deuda_productos
        SET 
        cantidad = cantidad - 1,
        monto_producto = monto_producto - @precio_unitario
        WHERE id_deuda_producto = @id_deuda_producto
    END
    ELSE
    BEGIN
        DELETE FROM detalle_deuda_productos
        WHERE id_deuda_producto = @id_deuda_producto
    END

    -- devolver stock
    UPDATE stock_productos
    SET cantidad = cantidad + 1,
        fecha_actualizacion = GETDATE()
    WHERE id_producto = @id_producto

END


-- recalcular deuda
SELECT 
@nuevo_total = ISNULL(SUM(monto_producto),0)
FROM detalle_deuda_productos
WHERE id_deuda = @id_deuda


UPDATE deudas_registradas
SET total = @nuevo_total
WHERE id_deuda = @id_deuda


-- calcular pagos
SELECT 
@pagado = ISNULL(SUM(monto_pagado),0)
FROM pagos
WHERE id_deuda = @id_deuda


-- actualizar estado deuda
IF @pagado >= @nuevo_total
BEGIN
    UPDATE deudas_registradas
    SET saldada = 1
    WHERE id_deuda = @id_deuda
END
ELSE
BEGIN
    UPDATE deudas_registradas
    SET saldada = 0
    WHERE id_deuda = @id_deuda
END

END
GO


 
 
