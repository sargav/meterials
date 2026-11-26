namespace API.Common
{
    public class ErrorResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
  
        public object? Errors { get; set; }

        /*זה מזהה ייחודי של הבקשה.

כל Request שנכנס לשרת מקבל מזהה כזה.
        כך אפשר:
        למצוא את השגיאה בלוגים
        לעקוב אחרי הבקשה הספציפית
        לדבג מהר יותר בעיות בשרת*/
        public string TraceId { get; set; }
    }
}
//Errors זה פירוט פנימי של השגיאות, בעיקר כשיש כמה שדות שלא עברו Validation.
/*{
"status": 400,
"message": "Validation failed",
"errors": {
"Name": [
"Name is required"
],
"Email": [
"Email is invalid"
]
}
}*/