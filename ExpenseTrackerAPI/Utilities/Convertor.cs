namespace ExpenseTrackerAPI
{
    public class Convertor
    {
        public static DateOnly ConvertStringToDateOnly(string dateString)
        {
            if (DateOnly.TryParse(dateString, out var date))
            {
                return date;
            }

            throw new ArgumentException($"Invalid date format: {dateString}. Expected format is 'yyyy-MM-dd'.");
        }
        public static string ConvertDateOnlyToString(DateOnly date)
        {
            return date.ToString("yyyy-MM-dd");
        }
    }
}
