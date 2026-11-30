namespace NorthwindWeb.Models;

// Territorio como casilla en el Edit de Employees (employee_territories)
public record TerritoryOption(string TerritoryId, string Description, string Region, bool Assigned);
