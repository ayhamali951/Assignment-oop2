namespace TaskApp_oop
{
    public class Permissions 
    {
        public string Name { get; set; }
        public bool IsHold { get; private set; } = false;
        public void Hold()
        {
            IsHold = true;


        }
        public void UnHold()
        {
            IsHold = false;
        }
        public Permissions( string name)
        {
            Name = name;
        }


    }

     
    

}
