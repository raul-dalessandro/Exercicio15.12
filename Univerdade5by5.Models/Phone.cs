namespace Univerdade5by5.Models
{
    public class Phone
    {
        public int Number { get; set; }
        public string Type { get; set; }

        public Phone(int number, string type)
        {
            Number = number;
            Type = type;
        }
    }
}