use bdShadd

/*
-- Tabla de Usuarios
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL
);
GO

-- Tabla de Tareas
CREATE TABLE Tasks (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    IsCompleted BIT NOT NULL DEFAULT 0,
    UserId INT NOT NULL,
    CONSTRAINT FK_Tasks_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
        ON DELETE CASCADE
);
GO


INSERT INTO Users (Username, PasswordHash)
VALUES 
('admin', 'admin123'),
('jean', '123456'),
('maria', 'password');

-- Insertar tareas de prueba

INSERT INTO Tasks (Title, Description, IsCompleted, UserId)
VALUES
('Configurar API', 'Levantar el proyecto en local y habilitar Swagger', 1, 1),
('Crear frontend', 'Generar proyecto Angular y configurar rutas', 0, 1),
('Registrar usuario', 'Implementar pantalla de registro en Angular', 0, 2),
('Revisar tareas', 'Verificar listado de tareas pendientes', 0, 2),
('Completar documentación', 'Escribir README del proyecto', 1, 3);
*/


select * from users
select * from tasks
