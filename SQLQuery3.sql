SELECT
    UserId,
    Username,
    DATALENGTH(Salt) AS SaltBytes,
    DATALENGTH(Hash) AS HashBytes
FROM dbo.Users;