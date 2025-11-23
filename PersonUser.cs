namespace TaskApp_oop
{
    public enum Status
    {
        Married,
        Single
    }
    public class PersonUser : User
    {
        public List<Permissions> permissions { get; set; } = new List<Permissions>();
        public Status status { get; set; } 
        public DateTime DateOfBirth { get; set; }
        public int Age 
        { 
            get 
            {
                DateTime Now = DateTime.Now;
                int age = Now.Year - DateOfBirth.Year;
                return age;

            }
        }


        public PersonUser(Status status, DateTime dateOfBirth)
        {
            this.status = status;
            this.DateOfBirth = dateOfBirth;
        }
        public void AddPermission(Permissions permission)
        {
            permissions.Add(permission);
        }
        public void RemovePermission(Permissions permission)
        {
            permissions.Remove(permission);
        }
        public void HoldPermission(Permissions permission)
        {
            permission.Hold();
        }

        public void UnHoldPermission(Permissions permission)
        {
            permission.UnHold();
        }



        public void ShowInfo ()
        {
            Console.WriteLine($"Status: {status}, Date of Birth: {DateOfBirth}, Age: {Age}");
            foreach (var permission in permissions)
            {
                Console.WriteLine($"- IsHold: {permission.IsHold}");
            }
        }
        
        public List<Permissions> Search(string name, bool? isHold)
        {
            var result = permissions.Where(p => (string.IsNullOrEmpty(name) || p.Name.Trim() .ToLower() .Contains(name)) &&
                                               (!isHold.HasValue || p.IsHold == isHold.Value)).ToList();
            return result;

        }






    }

    


}
