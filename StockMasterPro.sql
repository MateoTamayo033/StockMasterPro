-- Crear la base de datos
CREATE DATABASE StockMasterDB;
GO

USE StockMasterDB;
GO

-- Tabla de Categorías
CREATE TABLE Categorias (
    id_categoria INT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(100) NOT NULL,
    descripcion NVARCHAR(255) NULL,
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE(),
    fecha_actualizacion DATETIME DEFAULT GETDATE()
);
GO

-- Tabla de Proveedores
CREATE TABLE Proveedores (
    id_proveedor INT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(100) NOT NULL,
    contacto NVARCHAR(100) NULL,
    telefono NVARCHAR(20) NULL,
    email NVARCHAR(100) NULL,
    direccion NVARCHAR(255) NULL,
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE(),
    fecha_actualizacion DATETIME DEFAULT GETDATE()
);
GO

-- Tabla de Productos
CREATE TABLE Productos (
    id_producto INT IDENTITY(1,1) PRIMARY KEY,
    nombre NVARCHAR(100) NOT NULL,
    descripcion NVARCHAR(255) NULL,
    id_categoria INT NOT NULL,
    id_proveedor INT NOT NULL,
    precio DECIMAL(10,2) NOT NULL,
    costo DECIMAL(10,2) NULL,
    stock_actual INT DEFAULT 0,
    stock_minimo INT DEFAULT 5,
    codigo_barras NVARCHAR(50) NULL,
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE(),
    fecha_actualizacion DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (id_categoria) REFERENCES Categorias(id_categoria),
    FOREIGN KEY (id_proveedor) REFERENCES Proveedores(id_proveedor)
);
GO

-- Tabla de Movimientos de Inventario
CREATE TABLE Movimientos (
    id_movimiento INT IDENTITY(1,1) PRIMARY KEY,
    id_producto INT NOT NULL,
    tipo NVARCHAR(1) NOT NULL CHECK (tipo IN ('E', 'S', 'A')), -- E=Entrada, S=Salida, A=Ajuste
    cantidad INT NOT NULL,
    fecha DATETIME DEFAULT GETDATE(),
    usuario NVARCHAR(50) NOT NULL,
    justificacion NVARCHAR(255) NULL,
    referencia NVARCHAR(100) NULL, -- Número de factura, orden de compra, etc.
    FOREIGN KEY (id_producto) REFERENCES Productos(id_producto)
);
GO

-- Tabla de Usuarios del Sistema
CREATE TABLE Usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    username NVARCHAR(50) NOT NULL UNIQUE,
    password NVARCHAR(255) NOT NULL,
    nombre NVARCHAR(100) NOT NULL,
    email NVARCHAR(100) NULL,
    nivel_permisos INT DEFAULT 1, -- 1=Usuario, 2=Supervisor, 3=Administrador
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE(),
    fecha_actualizacion DATETIME DEFAULT GETDATE(),
    ultimo_login DATETIME NULL
);
GO

-- Tabla de Configuración del Sistema
CREATE TABLE Configuracion (
    id_config INT IDENTITY(1,1) PRIMARY KEY,
    clave NVARCHAR(50) NOT NULL UNIQUE,
    valor NVARCHAR(255) NOT NULL,
    descripcion NVARCHAR(255) NULL,
    fecha_actualizacion DATETIME DEFAULT GETDATE()
);
GO

-- Insertar datos iniciales de categorías
INSERT INTO Categorias (nombre, descripcion) VALUES
('Electrónicos', 'Dispositivos electrónicos y accesorios'),
('Ropa', 'Prendas de vestir para hombre, mujer y niño'),
('Alimentos', 'Productos alimenticios y bebidas'),
('Hogar', 'Artículos para el hogar y decoración'),
('Deportes', 'Artículos deportivos y equipamiento'),
('Libros', 'Libros y material educativo'),
('Juguetes', 'Juguetes y juegos para todas las edades'),
('Salud y Belleza', 'Productos de cuidado personal y belleza');
GO

-- Insertar datos iniciales de proveedores
INSERT INTO Proveedores (nombre, contacto, telefono, email, direccion) VALUES
('TecnoSuministros S.A.', 'Juan Pérez', '+123456789', 'juan@tecnosuministros.com', 'Av. Tecnología 123, Ciudad'),
('ModaTotal Ltda.', 'María García', '+987654321', 'maria@modatotal.com', 'Calle Moda 456, Ciudad'),
('Distribuciones Alimenticias', 'Carlos Rodríguez', '+1122334455', 'carlos@distralimentos.com', 'Av. Alimentos 789, Ciudad'),
('HogarMundo', 'Laura Martínez', '+5566778899', 'laura@hogarmundo.com', 'Calle Hogar 101, Ciudad'),
('DeportesMax', 'Pedro López', '+9988776655', 'pedro@deportesmax.com', 'Av. Deportes 202, Ciudad');
GO

-- Insertar datos iniciales de productos
INSERT INTO Productos (nombre, descripcion, id_categoria, id_proveedor, precio, costo, stock_actual, stock_minimo, codigo_barras) VALUES
('Smartphone XYZ', 'Teléfono inteligente de última generación', 1, 1, 899.99, 600.00, 25, 5, '1234567890123'),
('Laptop ABC', 'Laptop profesional 15 pulgadas', 1, 1, 1299.99, 900.00, 15, 3, '2345678901234'),
('Camiseta Casual', 'Camiseta de algodón 100%', 2, 2, 29.99, 15.00, 100, 20, '3456789012345'),
('Pantalón Jeans', 'Pantalón de mezclilla de alta calidad', 2, 2, 59.99, 30.00, 75, 15, '4567890123456'),
('Arroz Premium', 'Arroz de grano largo 5kg', 3, 3, 8.99, 5.00, 200, 50, '5678901234567'),
('Aceite de Oliva', 'Aceite de oliva extra virgen 1L', 3, 3, 12.99, 8.00, 150, 30, '6789012345678'),
('Juego de Sábanas', 'Juego de sábanas de algodón egipcio', 4, 4, 49.99, 25.00, 50, 10, '7890123456789'),
('Lámpara Moderna', 'Lámpara de mesa LED moderna', 4, 4, 39.99, 20.00, 30, 5, '8901234567890'),
('Balón de Fútbol', 'Balón oficial tamaño 5', 5, 5, 29.99, 15.00, 60, 12, '9012345678901'),
('Raqueta de Tenis', 'Raqueta profesional de tenis', 5, 5, 89.99, 50.00, 20, 4, '0123456789012');
GO

-- Insertar datos iniciales de usuarios
INSERT INTO Usuarios (username, password, nombre, email, nivel_permisos) VALUES
('admin', 'admin123', 'Administrador del Sistema', 'admin@stockmaster.com', 3),
('supervisor', 'super123', 'Supervisor de Inventario', 'supervisor@stockmaster.com', 2),
('usuario', 'user123', 'Usuario General', 'usuario@stockmaster.com', 1),
('juan.almacen', 'juan123', 'Juan Pérez', 'juan@stockmaster.com', 1),
('maria.compras', 'maria123', 'María García', 'maria@stockmaster.com', 2);
GO

-- Insertar movimientos iniciales de inventario
INSERT INTO Movimientos (id_producto, tipo, cantidad, usuario, justificacion, referencia) VALUES
(1, 'E', 30, 'admin', 'Compra inicial de inventario', 'OC-001'),
(2, 'E', 20, 'admin', 'Compra inicial de inventario', 'OC-001'),
(3, 'E', 120, 'admin', 'Compra inicial de inventario', 'OC-002'),
(4, 'E', 90, 'admin', 'Compra inicial de inventario', 'OC-002'),
(5, 'E', 250, 'admin', 'Compra inicial de inventario', 'OC-003'),
(6, 'E', 180, 'admin', 'Compra inicial de inventario', 'OC-003'),
(7, 'E', 60, 'admin', 'Compra inicial de inventario', 'OC-004'),
(8, 'E', 40, 'admin', 'Compra inicial de inventario', 'OC-004'),
(9, 'E', 80, 'admin', 'Compra inicial de inventario', 'OC-005'),
(10, 'E', 30, 'admin', 'Compra inicial de inventario', 'OC-005'),
(1, 'S', 5, 'usuario', 'Venta a cliente', 'FAC-1001'),
(3, 'S', 20, 'usuario', 'Venta a cliente', 'FAC-1002'),
(5, 'S', 50, 'usuario', 'Venta a cliente', 'FAC-1003');
GO

-- Insertar configuración del sistema
INSERT INTO Configuracion (clave, valor, descripcion) VALUES
('EMPRESA_NOMBRE', 'StockMaster Pro', 'Nombre de la empresa'),
('EMPRESA_DIRECCION', 'Av. Principal 123, Ciudad', 'Dirección de la empresa'),
('EMPRESA_TELEFONO', '+1 234 567 8900', 'Teléfono de la empresa'),
('EMPRESA_EMAIL', 'info@stockmaster.com', 'Email de la empresa'),
('MONEDA', 'USD', 'Moneda utilizada en el sistema'),
('IMPUESTO', '0.12', 'Porcentaje de impuesto aplicable'),
('ALERTA_STOCK_BAJO', '1', 'Activar alertas de stock bajo (1=Sí, 0=No)'),
('DIAS_ALERTA_STOCK', '7', 'Días de anticipación para alertas de stock');
GO

-- Crear índices para mejorar el rendimiento
CREATE INDEX IX_Productos_Categoria ON Productos(id_categoria);
CREATE INDEX IX_Productos_Proveedor ON Productos(id_proveedor);
CREATE INDEX IX_Productos_Activo ON Productos(activo);
CREATE INDEX IX_Movimientos_Producto ON Movimientos(id_producto);
CREATE INDEX IX_Movimientos_Fecha ON Movimientos(fecha);
CREATE INDEX IX_Movimientos_Tipo ON Movimientos(tipo);
CREATE INDEX IX_Usuarios_Username ON Usuarios(username);
CREATE INDEX IX_Usuarios_Activo ON Usuarios(activo);
GO

-- Crear vistas útiles

-- Vista para stock actual con información completa
CREATE VIEW vwStockActual AS
SELECT 
    p.id_producto,
    p.nombre,
    p.descripcion,
    c.nombre as categoria,
    prov.nombre as proveedor,
    p.precio,
    p.costo,
    (p.precio - p.costo) as margen,
    p.stock_actual,
    p.stock_minimo,
    CASE 
        WHEN p.stock_actual <= 0 THEN 'SIN STOCK'
        WHEN p.stock_actual <= p.stock_minimo THEN 'CRÍTICO'
        WHEN p.stock_actual <= p.stock_minimo * 2 THEN 'BAJO'
        ELSE 'NORMAL'
    END as estado_stock,
    p.codigo_barras,
    p.activo,
    p.fecha_creacion,
    p.fecha_actualizacion
FROM Productos p
INNER JOIN Categorias c ON p.id_categoria = c.id_categoria
INNER JOIN Proveedores prov ON p.id_proveedor = prov.id_proveedor;
GO

-- Vista para movimientos con información completa
CREATE VIEW vwMovimientos AS
SELECT 
    m.id_movimiento,
    m.fecha,
    p.nombre as producto,
    c.nombre as categoria,
    CASE m.tipo 
        WHEN 'E' THEN 'Entrada' 
        WHEN 'S' THEN 'Salida' 
        WHEN 'A' THEN 'Ajuste' 
    END as tipo,
    m.cantidad,
    m.usuario,
    m.justificacion,
    m.referencia
FROM Movimientos m
INNER JOIN Productos p ON m.id_producto = p.id_producto
INNER JOIN Categorias c ON p.id_categoria = c.id_categoria;
GO

-- Vista para productos con stock crítico (corregida)
CREATE VIEW vwStockCritico AS
SELECT TOP 100 PERCENT *
FROM vwStockActual
WHERE estado_stock IN ('SIN STOCK', 'CRÍTICO')
ORDER BY stock_actual ASC;
GO

-- Crear procedimientos almacenados útiles

-- Procedimiento para registrar movimiento y actualizar stock
CREATE PROCEDURE sp_RegistrarMovimiento
    @id_producto INT,
    @tipo NVARCHAR(1),
    @cantidad INT,
    @usuario NVARCHAR(50),
    @justificacion NVARCHAR(255) = NULL,
    @referencia NVARCHAR(100) = NULL
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Insertar el movimiento
        INSERT INTO Movimientos (id_producto, tipo, cantidad, usuario, justificacion, referencia)
        VALUES (@id_producto, @tipo, @cantidad, @usuario, @justificacion, @referencia);
        
        -- Actualizar el stock del producto
        IF @tipo = 'E' -- Entrada
            UPDATE Productos SET stock_actual = stock_actual + @cantidad WHERE id_producto = @id_producto;
        ELSE IF @tipo = 'S' -- Salida
            UPDATE Productos SET stock_actual = stock_actual - @cantidad WHERE id_producto = @id_producto;
        ELSE IF @tipo = 'A' -- Ajuste
            UPDATE Productos SET stock_actual = @cantidad WHERE id_producto = @id_producto;
        
        -- Actualizar fecha de actualización
        UPDATE Productos SET fecha_actualizacion = GETDATE() WHERE id_producto = @id_producto;
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Procedimiento para obtener reporte de movimientos por rango de fechas
CREATE PROCEDURE sp_ReporteMovimientos
    @fecha_inicio DATETIME,
    @fecha_fin DATETIME,
    @id_producto INT = NULL
AS
BEGIN
    SELECT 
        m.fecha,
        p.nombre as producto,
        c.nombre as categoria,
        CASE m.tipo 
            WHEN 'E' THEN 'Entrada' 
            WHEN 'S' THEN 'Salida' 
            WHEN 'A' THEN 'Ajuste' 
        END as tipo,
        m.cantidad,
        m.usuario,
        m.justificacion,
        m.referencia
    FROM Movimientos m
    INNER JOIN Productos p ON m.id_producto = p.id_producto
    INNER JOIN Categorias c ON p.id_categoria = c.id_categoria
    WHERE m.fecha BETWEEN @fecha_inicio AND @fecha_fin
    AND (@id_producto IS NULL OR p.id_producto = @id_producto)
    ORDER BY m.fecha DESC;
END;
GO

-- Procedimiento para obtener reporte de stock valorizado
CREATE PROCEDURE sp_ReporteStockValorizado
AS
BEGIN
    SELECT 
        p.id_producto,
        p.nombre,
        c.nombre as categoria,
        p.stock_actual,
        p.precio,
        p.costo,
        (p.stock_actual * p.precio) as valor_total_venta,
        (p.stock_actual * p.costo) as valor_total_costo,
        (p.stock_actual * (p.precio - p.costo)) as valor_total_margen
    FROM Productos p
    INNER JOIN Categorias c ON p.id_categoria = c.id_categoria
    WHERE p.activo = 1
    ORDER BY valor_total_venta DESC;
END;
GO

-- Crear triggers para auditoría

-- Trigger para actualizar fecha_actualizacion en Productos
CREATE TRIGGER trg_Productos_Actualizacion
ON Productos
AFTER UPDATE
AS
BEGIN
    UPDATE p
    SET p.fecha_actualizacion = GETDATE()
    FROM Productos p
    INNER JOIN inserted i ON p.id_producto = i.id_producto;
END;
GO

-- Trigger para actualizar fecha_actualizacion en Categorias
CREATE TRIGGER trg_Categorias_Actualizacion
ON Categorias
AFTER UPDATE
AS
BEGIN
    UPDATE c
    SET c.fecha_actualizacion = GETDATE()
    FROM Categorias c
    INNER JOIN inserted i ON c.id_categoria = i.id_categoria;
END;
GO

-- Trigger para actualizar fecha_actualizacion en Proveedores
CREATE TRIGGER trg_Proveedores_Actualizacion
ON Proveedores
AFTER UPDATE
AS
BEGIN
    UPDATE prov
    SET prov.fecha_actualizacion = GETDATE()
    FROM Proveedores prov
    INNER JOIN inserted i ON prov.id_proveedor = i.id_proveedor;
END;
GO

-- Trigger para actualizar fecha_actualizacion en Usuarios
CREATE TRIGGER trg_Usuarios_Actualizacion
ON Usuarios
AFTER UPDATE
AS
BEGIN
    UPDATE u
    SET u.fecha_actualizacion = GETDATE()
    FROM Usuarios u
    INNER JOIN inserted i ON u.id_usuario = i.id_usuario;
END;
GO

-- Crear funciones útiles

-- Función para calcular el valor total del inventario
CREATE FUNCTION fn_ValorTotalInventario()
RETURNS DECIMAL(15,2)
AS
BEGIN
    DECLARE @valor_total DECIMAL(15,2);
    
    SELECT @valor_total = SUM(stock_actual * precio)
    FROM Productos
    WHERE activo = 1;
    
    RETURN ISNULL(@valor_total, 0);
END;
GO

-- Función para obtener productos por categoría
CREATE FUNCTION fn_ProductosPorCategoria(@id_categoria INT)
RETURNS TABLE
AS
RETURN
    SELECT 
        id_producto,
        nombre,
        descripcion,
        precio,
        stock_actual,
        stock_minimo
    FROM Productos
    WHERE id_categoria = @id_categoria AND activo = 1;
GO

-- Crear roles y permisos (opcional para seguridad avanzada)
CREATE ROLE Administrador;
CREATE ROLE Supervisor;
CREATE ROLE Usuario;

-- Mensaje de finalización
PRINT 'Base de datos StockMasterDB creada exitosamente!';
PRINT 'Datos iniciales insertados.';
PRINT 'Índices, vistas, procedimientos y funciones creados.';
GO