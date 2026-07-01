-- Actualizar contraseñas a texto plano para pruebas
UPDATE Users SET PasswordHash = N'Password123'
WHERE Email IN (N'juan.perez@example.com', N'maria.garcia@example.com', N'carlos.lopez@example.com',
                N'ana.martinez@example.com', N'pedro.sanchez@example.com');
