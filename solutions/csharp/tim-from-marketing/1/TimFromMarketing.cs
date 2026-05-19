static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        if(name==null) return "UNKNOWN";

        string departmentCheck=(department ?? "OWNER").ToUpper();
        if(id==null){ 
            return $"{name} - {departmentCheck}";
        }else{
            return $"[{id}] - {name} - {departmentCheck}";
        }

        return $"[{id}] - {name} - {department.ToUpper()}";
    }
}
