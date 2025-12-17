namespace ECOMATRIX
{
    public class ComboItem
    {
        public string Name { get; set; }
        public int Id { get; set; }

        public ComboItem(string name, int id)
        {
            Name = name;
            Id = id;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
