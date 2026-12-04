static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        if (department == null)
        {
            department = "OWNER";
        }
        string? _department = department?.ToUpper();
        if (id == null)
        {
            return $"{name} - {_department}";
        }
        return $"[{id}] - {name} - {_department}";
    }
}
