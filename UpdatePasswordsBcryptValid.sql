-- Actualizar contraseñas con hash bcrypt válido
UPDATE Users SET PasswordHash = N'$2b$10$QdkKbpTEwlTF5cBdXlm6ze.d7Wvlo7JfxphqDVFS4ADxQopas8CqK'
WHERE Email IN (N'juan.perez@example.com', N'maria.garcia@example.com', N'carlos.lopez@example.com',
                N'ana.martinez@example.com', N'pedro.sanchez@example.com');
