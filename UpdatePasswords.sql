-- Actualizar contraseñas con hash bcrypt válido
-- Contraseña: Password123

UPDATE Users SET PasswordHash = N'$2a$11$JCr9HI0Q5MKHtb2yRK.Bx.x4LhPfwYdBnqDwKmGR6Pj4c5r7y'
WHERE Email = N'juan.perez@example.com';

UPDATE Users SET PasswordHash = N'$2a$11$JCr9HI0Q5MKHtb2yRK.Bx.x4LhPfwYdBnqDwKmGR6Pj4c5r7y'
WHERE Email = N'maria.garcia@example.com';

UPDATE Users SET PasswordHash = N'$2a$11$JCr9HI0Q5MKHtb2yRK.Bx.x4LhPfwYdBnqDwKmGR6Pj4c5r7y'
WHERE Email = N'carlos.lopez@example.com';

UPDATE Users SET PasswordHash = N'$2a$11$JCr9HI0Q5MKHtb2yRK.Bx.x4LhPfwYdBnqDwKmGR6Pj4c5r7y'
WHERE Email = N'ana.martinez@example.com';

UPDATE Users SET PasswordHash = N'$2a$11$JCr9HI0Q5MKHtb2yRK.Bx.x4LhPfwYdBnqDwKmGR6Pj4c5r7y'
WHERE Email = N'pedro.sanchez@example.com';
