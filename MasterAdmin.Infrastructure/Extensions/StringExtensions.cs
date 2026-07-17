namespace MasterAdmin.Infrastructure.Extensions
{
    public static class StringExtensions
    {
        public static string ToSnakeCase(this string str)
        {
            if (string.IsNullOrEmpty(str)) 
                return str;

            return string.Concat(
                str.Select((c, i) =>
                    i > 0 && char.IsUpper(c)
                    ? "_" + c.ToString()
                    : c.ToString()
                )
            ).ToLower();
        }
    }
}