namespace Stoxx.Web;

public static class RequestValidation
{
    public static string NormalizeUserName(string value) => value.Trim().ToUpperInvariant();

    public static string? ValidateCredentials(string name, string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
            return "Ingresa un nombre de hasta 100 caracteres.";
        if (string.IsNullOrWhiteSpace(userName) || userName.Trim().Length < 3 || userName.Trim().Length > 40)
            return "El usuario debe tener entre 3 y 40 caracteres.";
        if (string.IsNullOrEmpty(password) || password.Length < 10 || password.Length > 200)
            return "La contraseña debe tener entre 10 y 200 caracteres.";
        return null;
    }

    public static string? ValidateProduct(Contracts.ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || request.Code.Trim().Length > 50)
            return "El código es obligatorio y debe tener como máximo 50 caracteres.";
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 160)
            return "El nombre es obligatorio y debe tener como máximo 160 caracteres.";
        if ((request.Category ?? "").Trim().Length > 100)
            return "La categoría debe tener como máximo 100 caracteres.";
        if (request.CostPrice < 0 || request.UnitPrice <= 0 || request.Stock < 0 || request.MinimumStock < 0)
            return "El costo y el stock no pueden ser negativos; el precio de venta debe ser mayor que cero.";
        if (!MoneyLimits.IsValid(request.CostPrice) || !MoneyLimits.IsValid(request.UnitPrice))
            return "Los precios deben tener como máximo dos decimales y no superar Bs 9.999.999.999,99.";
        return null;
    }
}
