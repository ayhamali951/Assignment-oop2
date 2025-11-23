namespace TaskApp_oop
{
    public abstract class User
    {
        public static int _counter=1000;
        public int Id 
        {
            get
            {
                return _counter++;
            }
            private set
            {
                Id = value;
            }


        }
        public string _name;
        public string Name 
        {
            get
            {
                return _name;

            }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _name = value;
                }
                else
                {
                    Console.WriteLine("invalid empty.");
                }

            }
        }
        public string _phoneNumber;
        public string PhoneNumber 
        {
            get
            {
                return _phoneNumber;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length==10)
                {
                    _phoneNumber = value;
                }
                else
                {
                    Console.WriteLine("invalid phone number.");


                }
            }
        }
        public string _email;
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Contains ("@") && value.Contains("."))
                {
                    _email = value;
                }
                else
                {
                    Console.WriteLine("invalid email.");


                }
            }
        }

        public List<Task> Tasks { get; set; } = new List<Task>();

    }
}
