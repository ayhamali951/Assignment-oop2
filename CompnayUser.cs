namespace TaskApp_oop
{
    public class CompnayUser :User
    {
        public string UnifiedNumber { get; set; }
        public DateTime ExpirDate { get; set; } = DateTime.Now;
        public bool IsExpired
        { 
            get 
            {
                return DateTime.Now > ExpirDate;
            }
        }
        public CompnayUser(string unifiedNumber, DateTime expirDate)
        {
            this.UnifiedNumber = unifiedNumber;
            this.ExpirDate = expirDate;
        }

        public CompnayUser()
        {
        }
    }
}
