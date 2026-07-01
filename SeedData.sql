-- Insert Categories
INSERT INTO Categories (Id, Name, Description, CreatedAt, UpdatedAt, DeletedAt, IsDeleted, RowVersion) VALUES
(NEWID(), N'Tecnología', N'Eventos relacionados con tecnología e innovación', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Deportes', N'Eventos deportivos y competiciones', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Arte y Cultura', N'Eventos culturales y artísticos', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Negocios', N'Conferencias y eventos de negocios', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Educación', N'Workshops y seminarios educativos', GETDATE(), NULL, NULL, 0, 0x);

-- Store Category IDs for use in Events
DECLARE @TechCategoryId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Tecnología');
DECLARE @SportsCategoryId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Deportes');
DECLARE @ArtCategoryId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Arte y Cultura');
DECLARE @BusinessCategoryId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Negocios');
DECLARE @EducationCategoryId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Categories WHERE Name = N'Educación');

-- Insert Roles
INSERT INTO Roles (Id, Name, Description, CreatedAt, UpdatedAt, DeletedAt, IsDeleted, RowVersion) VALUES
(NEWID(), N'Admin', N'Administrador del sistema', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Organizador', N'Organizador de eventos', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Usuario', N'Usuario regular', GETDATE(), NULL, NULL, 0, 0x);

-- Store Role IDs
DECLARE @AdminRoleId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Roles WHERE Name = N'Admin');
DECLARE @OrganizerRoleId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Roles WHERE Name = N'Organizador');
DECLARE @UserRoleId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Roles WHERE Name = N'Usuario');

-- Insert Users
INSERT INTO Users (Id, FirstName, LastName, Email, PasswordHash, Phone, IsActive, CreatedAt, UpdatedAt, DeletedAt, IsDeleted, RowVersion) VALUES
(NEWID(), N'Juan', N'Pérez', N'juan.perez@example.com', N'$2a$11$YourHashedPassword1', N'+34612345678', 1, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'María', N'García', N'maria.garcia@example.com', N'$2a$11$YourHashedPassword2', N'+34687654321', 1, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Carlos', N'López', N'carlos.lopez@example.com', N'$2a$11$YourHashedPassword3', N'+34698765432', 1, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Ana', N'Martínez', N'ana.martinez@example.com', N'$2a$11$YourHashedPassword4', N'+34654321098', 1, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), N'Pedro', N'Sánchez', N'pedro.sanchez@example.com', N'$2a$11$YourHashedPassword5', N'+34612348765', 1, GETDATE(), NULL, NULL, 0, 0x);

-- Store User IDs
DECLARE @User1Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Users WHERE Email = N'juan.perez@example.com');
DECLARE @User2Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Users WHERE Email = N'maria.garcia@example.com');
DECLARE @User3Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Users WHERE Email = N'carlos.lopez@example.com');
DECLARE @User4Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Users WHERE Email = N'ana.martinez@example.com');
DECLARE @User5Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Users WHERE Email = N'pedro.sanchez@example.com');

-- Insert UserRoles
INSERT INTO UserRoles (Id, UserId, RoleId, CreatedAt, UpdatedAt, DeletedAt, IsDeleted, RowVersion) VALUES
(NEWID(), @User1Id, @AdminRoleId, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @User2Id, @OrganizerRoleId, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @User3Id, @UserRoleId, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @User4Id, @UserRoleId, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @User5Id, @UserRoleId, GETDATE(), NULL, NULL, 0, 0x);

-- Insert Events (0 = Pending, 1 = Active, 2 = Completed, 3 = Cancelled)
INSERT INTO Events (Id, CategoryId, Title, Description, Location, StartDate, EndDate, Capacity, AvailableSeats, ImageUrl, Status, CreatedAt, UpdatedAt, DeletedAt, IsDeleted, RowVersion) VALUES
(NEWID(), @TechCategoryId, N'Tech Summit 2026', N'Conferencia sobre las últimas tecnologías y tendencias', N'Madrid, Centro de Convenciones', DATEADD(day, 30, GETDATE()), DATEADD(day, 32, GETDATE()), 500, 450, N'https://example.com/tech-summit.jpg', 1, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @SportsCategoryId, N'Maratón Urbana', N'Carrera de 42km por las calles de la ciudad', N'Barcelona, Parque Central', DATEADD(day, 60, GETDATE()), DATEADD(day, 60, GETDATE()), 1000, 800, N'https://example.com/marathon.jpg', 1, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @ArtCategoryId, N'Exposición de Arte Moderno', N'Exposición de obras de artistas contemporáneos', N'Valencia, Museo de Arte', DATEADD(day, 15, GETDATE()), DATEADD(day, 45, GETDATE()), 300, 280, N'https://example.com/art-expo.jpg', 1, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @BusinessCategoryId, N'Startup Innovation Day', N'Evento de networking para emprendedores y inversores', N'Bilbao, Espacio de Innovación', DATEADD(day, 45, GETDATE()), DATEADD(day, 45, GETDATE()), 200, 150, N'https://example.com/startup-day.jpg', 0, GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @EducationCategoryId, N'Workshop de Python Avanzado', N'Taller intensivo sobre programación avanzada en Python', N'Online', DATEADD(day, 20, GETDATE()), DATEADD(day, 22, GETDATE()), 100, 75, N'https://example.com/python-workshop.jpg', 1, GETDATE(), NULL, NULL, 0, 0x);

-- Store Event IDs
DECLARE @Event1Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Events WHERE Title = N'Tech Summit 2026');
DECLARE @Event2Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Events WHERE Title = N'Maratón Urbana');
DECLARE @Event3Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Events WHERE Title = N'Exposición de Arte Moderno');
DECLARE @Event4Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Events WHERE Title = N'Startup Innovation Day');
DECLARE @Event5Id UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Events WHERE Title = N'Workshop de Python Avanzado');

-- Insert Registrations (0 = Pending, 1 = Confirmed, 2 = Attended, 3 = Cancelled)
INSERT INTO Registrations (Id, EventId, UserId, RegistrationDate, Status, Notes, CreatedAt, UpdatedAt, DeletedAt, IsDeleted, RowVersion) VALUES
(NEWID(), @Event1Id, @User1Id, GETDATE(), 1, N'Asistencia confirmada', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event1Id, @User3Id, GETDATE(), 1, N'', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event1Id, @User4Id, GETDATE(), 1, N'Requiere accesibilidad', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event2Id, @User2Id, DATEADD(day, -5, GETDATE()), 2, N'Participante completó la maratón', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event2Id, @User5Id, DATEADD(day, -5, GETDATE()), 2, N'Tiempo: 3:45:30', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event3Id, @User1Id, GETDATE(), 1, N'', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event3Id, @User4Id, GETDATE(), 0, N'Espera confirmación', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event4Id, @User2Id, DATEADD(day, 10, GETDATE()), 0, N'', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event4Id, @User3Id, DATEADD(day, 12, GETDATE()), 0, N'', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event5Id, @User1Id, GETDATE(), 1, N'Inscripción confirmada', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event5Id, @User4Id, GETDATE(), 1, N'', GETDATE(), NULL, NULL, 0, 0x),
(NEWID(), @Event5Id, @User5Id, GETDATE(), 1, N'Interés en temas avanzados', GETDATE(), NULL, NULL, 0, 0x);
