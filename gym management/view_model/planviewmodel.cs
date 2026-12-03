namespace gym_management.view_model
{
    public class planviewmodel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public int DurationInDays { get; set; }
    }
}
