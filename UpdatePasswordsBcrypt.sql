-- Actualizar contraseñas con hash bcrypt válido para "Password123"
-- Hash generado con bcrypt workFactor 11
UPDATE Users SET PasswordHash = N'$2b$11$4TdLl5vbj8pCTZEwVQJYm.8w0u3E1RqNr6PpJ3p0qEJV0Fqc2K9Zy'
WHERE Email = N'juan.perez@example.com';

UPDATE Users SET PasswordHash = N'$2b$11$4TdLl5vbj8pCTZEwVQJYm.8w0u3E1RqNr6PpJ3p0qEJV0Fqc2K9Zy'
WHERE Email = N'maria.garcia@example.com';

UPDATE Users SET PasswordHash = N'$2b$11$4TdLl5vbj8pCTZEwVQJYm.8w0u3E1RqNr6PpJ3p0qEJV0Fqc2K9Zy'
WHERE Email = N'carlos.lopez@example.com';

UPDATE Users SET PasswordHash = N'$2b$11$4TdLl5vbj8pCTZEwVQJYm.8w0u3E1RqNr6PpJ3p0qEJV0Fqc2K9Zy'
WHERE Email = N'ana.martinez@example.com';

UPDATE Users SET PasswordHash = N'$2b$11$4TdLl5vbj8pCTZEwVQJYm.8w0u3E1RqNr6PpJ3p0qEJV0Fqc2K9Zy'
WHERE Email = N'pedro.sanchez@example.com';
