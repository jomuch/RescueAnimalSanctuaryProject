CREATE PROCEDURE dbo.get_top_5_heaviest_animals
AS
BEGIN
SET NOCOUNT ON;
SELECT TOP 5 Id, Name, Species, Breed, Age, Weight, Description, ImageUrl, DietId
FROM Animals
ORDER BY Weight DESC;
END
GO
